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

    //const string mediaUrl = "https://assets.walterebert.com/playground/videos/sintel-trailer/sintel_trailer.mpd";
    //const string mediaUrl = "http://localhost/dash/segments/5/manifest.mpd";
    const string mediaUrl = "http://isfstation.intranet:9996/get?duration=114.112&path=Test%2FMest&start=2025-08-05T15%3A03%3A42.878127%2B03%3A00";
    //const string mediaUrl = "https://dash.akamaized.net/dash264/TestCasesIOP33/adapatationSetSwitching/5/manifest.mpd";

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

    internal async Task Initialize(string[] swapchainOptions = null)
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
            //var appDirectory = AppContext.BaseDirectory;
            //var libvlcPath = Path.Combine(appDirectory, "libvlc", "win-x64");
            //System.Diagnostics.Debug.WriteLine($"LibVLC path: {libvlcPath}");

            //// Initialize LibVLC core with the correct path
            //Core.Initialize(libvlcPath);

            // Add options for proper embedded playback - prevent external windows
            var options = new List<string>();

            //options.Add("--vout=direct3d11");
            //options.Add("--direct3d11-swapchain-mode=discard");
            //options.Add("--direct3d11-force-sw-blit");
            //options.Add("--network-caching=5000");
            //options.Add("--hardware-decoding=1");
            //options.Add("--video-track=1");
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
            MediaPlayer.EnableHardwareDecoding = true;
            System.Diagnostics.Debug.WriteLine("MediaPlayer created and assigned");

            //var media = new Media(LibVLC, new Uri("http://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4"));
            var media = new Media(LibVLC, new Uri(mediaUrl));
            

            media.AddOption(":no-audio"); // Disable audio for room cam
            media.AddOption(":video-track=1"); // Set video track to 1 (default)
            //media.Tracks[0] = media.Tracks[1];
            await media.Parse(MediaParseOptions.ParseNetwork);
            //media.Tracks[0] = media.Tracks[1];

            

            LibVLC.Log += (sender, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"LibVLC Log: {e.Level} - {e.Message}");
            };



            MediaPlayer.Media = media;
            _mediaPlayer.SetVideoTrack(1);
            System.Diagnostics.Debug.WriteLine("Media assigned to MediaPlayer");

            System.Diagnostics.Debug.WriteLine("MainViewModel Initialize completed successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing LibVLC: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    public async void OnAppearing()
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
                //var appDirectory = AppContext.BaseDirectory;
                //var libvlcPath = Path.Combine(appDirectory, "libvlc", "win-x64");
                //System.Diagnostics.Debug.WriteLine($"LibVLC path: {libvlcPath}");

                //// Initialize LibVLC core with the correct path
                //Core.Initialize(libvlcPath);

                // Add options for proper embedded playback - prevent external windows
                var options = new List<string>();
                //{
                //    "--verbose=2",
                //    "--intf=dummy",
                //    "--no-video-title-show",
                //    "--no-osd",
                //    "--disable-screensaver",
                //    "--no-video-deco",
                //    "--no-embedded-video"
                //};

                LibVLC = new LibVLC(enableDebugLogs: true, options.ToArray());
                MediaPlayer = new LibVLCSharp.Shared.MediaPlayer(LibVLC);
                MediaPlayer.EnableHardwareDecoding = true;
                var media = new Media(LibVLC, new Uri(mediaUrl));
                
                media.AddOption(":no-audio"); // Disable audio for room cam
                media.AddOption(":video-track=1"); // Set video track to 1 (default)
                await media.Parse(MediaParseOptions.ParseNetwork);

                LibVLC.Log += (sender, e) =>
                {
                    System.Diagnostics.Debug.WriteLine($"LibVLC Log: {e.Level} - {e.Message}");
                };

                MediaPlayer.Media = media;
                _mediaPlayer.SetVideoTrack(1);

                System.Diagnostics.Debug.WriteLine("LibVLC initialized successfully in OnAppearing");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing LibVLC in OnAppearing: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        IsLoaded = true;
        await Play();
    }

    internal void OnDisappearing()
    {
        try
        {
            MediaPlayer?.Dispose();
            LibVLC?.Dispose();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error disposing LibVLC: {ex.Message}");
        }
        finally
        {
            MediaPlayer = null;
            LibVLC = null;
        }
    }

    public async Task OnVideoViewInitialized()
    {
        System.Diagnostics.Debug.WriteLine("MainViewModel OnVideoViewInitialized called");
        IsVideoViewInitialized = true;
        await Play();
    }

    private async Task Play()
    {
        System.Diagnostics.Debug.WriteLine($"MainViewModel Play called - IsLoaded: {IsLoaded}, IsVideoViewInitialized: {IsVideoViewInitialized}");
        System.Diagnostics.Debug.WriteLine($"MediaPlayer: {MediaPlayer}");

        if (IsLoaded && IsVideoViewInitialized && MediaPlayer != null)
        {
            System.Diagnostics.Debug.WriteLine("Starting MediaPlayer.Play() with delay to ensure VideoView is ready");

            // Add delay to ensure VideoView surface is ready and force UI thread
            await Task.Delay(2000);

            MainThread.BeginInvokeOnMainThread( () =>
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
            
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Cannot play - conditions not met");
        }
    }
}
