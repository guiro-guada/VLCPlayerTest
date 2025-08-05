using LibVLCSharp.Shared;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VLCPlayerTest;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    public MainViewModel()
    {
#if !WINDOWS
        Initialize();
#endif
    }

    private LibVLC LibVLC { get; set; }

    private LibVLCSharp.Shared.MediaPlayer _mediaPlayer;
    public LibVLCSharp.Shared.MediaPlayer MediaPlayer
    {
        get => _mediaPlayer;
        private set => Set(nameof(MediaPlayer), ref _mediaPlayer, value);
    }

    private bool IsLoaded { get; set; }
    private bool IsVideoViewInitialized { get; set; }

    private void Set<T>(string propertyName, ref T field, T value)
    {
        if (field == null && value != null || field != null && !field.Equals(value))
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    internal void Initialize(string[] swapchainOptions = null)
    {
        System.Diagnostics.Debug.WriteLine("MainViewModel Initialize called with swapchainOptions");

        // Prevent double initialization
        if (LibVLC != null)
        {
            System.Diagnostics.Debug.WriteLine("LibVLC already initialized, skipping");
            return;
        }

        try
        {
            // Set the LibVLC library path to the correct location
            var appDirectory = AppContext.BaseDirectory;
            var libvlcPath = Path.Combine(appDirectory, "libvlc", "win-x64");
            System.Diagnostics.Debug.WriteLine($"LibVLC path: {libvlcPath}");

            // Initialize LibVLC core with the correct path
            Core.Initialize(libvlcPath);

            // Add options for proper embedded playback - prevent external windows
            var options = new List<string>();
            //var options = new List<string>
            //{
            //    "--verbose=2",
            //    "--intf=dummy",
            //    "--no-video-title-show",
            //    "--no-osd",
            //    "--disable-screensaver",
            //    "--no-video-deco",
            //    "--no-embedded-video"
            //};

            if (swapchainOptions != null)
            {
                options.AddRange(swapchainOptions);
            }

            LibVLC = new LibVLC(enableDebugLogs: true, options.ToArray());
            MediaPlayer = new LibVLCSharp.Shared.MediaPlayer(LibVLC);
            System.Diagnostics.Debug.WriteLine("MediaPlayer created and assigned");

            var media = new Media(LibVLC, new Uri("http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4"));
            MediaPlayer.Media = media;
            System.Diagnostics.Debug.WriteLine("Media assigned to MediaPlayer");

            System.Diagnostics.Debug.WriteLine("MainViewModel Initialize completed successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing LibVLC: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    public void OnAppearing()
    {
        System.Diagnostics.Debug.WriteLine("MainViewModel OnAppearing called");

        if (LibVLC == null)
        {
            System.Diagnostics.Debug.WriteLine("LibVLC is null, initializing...");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("LibVLC already exists, setting up media...");
        }

        if (LibVLC == null)
        {
            try
            {
                // Set the LibVLC library path to the correct location
                var appDirectory = AppContext.BaseDirectory;
                var libvlcPath = Path.Combine(appDirectory, "libvlc", "win-x64");
                System.Diagnostics.Debug.WriteLine($"LibVLC path: {libvlcPath}");

                // Initialize LibVLC core with the correct path
                Core.Initialize(libvlcPath);

                // Add options for proper embedded playback - prevent external windows
                var options = new List<string>
                {
                    "--verbose=2",
                    "--intf=dummy",
                    "--no-video-title-show",
                    "--no-osd",
                    "--disable-screensaver",
                    "--no-video-deco",
                    "--no-embedded-video"
                };

                LibVLC = new LibVLC(enableDebugLogs: true, options.ToArray());
                MediaPlayer = new LibVLCSharp.Shared.MediaPlayer(LibVLC);

                var media = new Media(LibVLC, new Uri("http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4"));
                MediaPlayer.Media = media;

                System.Diagnostics.Debug.WriteLine("LibVLC initialized successfully in OnAppearing");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing LibVLC in OnAppearing: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        IsLoaded = true;
        Play();
    }

    internal void OnDisappearing()
    {
        MediaPlayer.Dispose();
        LibVLC.Dispose();
    }

    public void OnVideoViewInitialized()
    {
        System.Diagnostics.Debug.WriteLine("MainViewModel OnVideoViewInitialized called");
        IsVideoViewInitialized = true;
        Play();
    }

    private void Play()
    {
        System.Diagnostics.Debug.WriteLine($"MainViewModel Play called - IsLoaded: {IsLoaded}, IsVideoViewInitialized: {IsVideoViewInitialized}");
        System.Diagnostics.Debug.WriteLine($"MediaPlayer: {MediaPlayer}");

        if (IsLoaded && IsVideoViewInitialized && MediaPlayer != null)
        {
            System.Diagnostics.Debug.WriteLine("Starting MediaPlayer.Play() with delay to ensure VideoView is ready");

            // Add delay to ensure VideoView surface is ready and force UI thread
            Task.Delay(1500).ContinueWith(_ =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine("Playing video after VideoView ready delay on UI thread");

                        // Ensure MediaPlayer is still valid
                        if (MediaPlayer != null && MediaPlayer.Media != null)
                        {
                            System.Diagnostics.Debug.WriteLine("MediaPlayer and Media are valid, starting playback");
                            MediaPlayer.Play();
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("MediaPlayer or Media is null, cannot play");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error playing video: {ex.Message}");
                    }
                });
            });
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Cannot play - conditions not met");
        }
    }
}
