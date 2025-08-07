using LibVLCSharp.Shared;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace VLCPlayerTest;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
        System.Diagnostics.Debug.WriteLine("MainPage constructor called");
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        //if (count == 1)
        //    CounterBtn.Text = $"Clicked {count} time";
        //else
        //    CounterBtn.Text = $"Clicked {count} times";

        //SemanticScreenReader.Announce(CounterBtn.Text);
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        System.Diagnostics.Debug.WriteLine("MainPage OnAppearing called");
        System.Diagnostics.Debug.WriteLine($"VideoView Handler: {VideoView?.Handler}");

#if !WINDOWS
        ((MainViewModel)BindingContext).OnAppearing();
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ((MainViewModel)BindingContext).OnDisappearing();
    }

    private async void VideoView_MediaPlayerChanged(object sender, MediaPlayerChangedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("VideoView_MediaPlayerChanged called");
        System.Diagnostics.Debug.WriteLine($"New MediaPlayer: {e.NewMediaPlayer}");
        System.Diagnostics.Debug.WriteLine($"Old MediaPlayer: {e.OldMediaPlayer}");
        await ((MainViewModel)BindingContext).OnVideoViewInitialized();
    }

    private void VideoView_HandlerChanged(object sender, EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("VideoView_HandlerChanged called!");
        System.Diagnostics.Debug.WriteLine($"Handler: {VideoView?.Handler}");
        System.Diagnostics.Debug.WriteLine($"PlatformView: {VideoView?.Handler?.PlatformView}");

        if (VideoView?.Handler?.PlatformView != null)
        {
            try
            {
                var windowsView = ((LibVLCSharp.Platforms.Windows.VideoView)VideoView.Handler.PlatformView);
                System.Diagnostics.Debug.WriteLine("Windows VideoView cast successful");

                windowsView.Initialized += (s, e) =>
{
    System.Diagnostics.Debug.WriteLine("Windows VideoView Initialized event fired!");
    ((MainViewModel)BindingContext).Initialize(e.SwapChainOptions);
    ((MainViewModel)BindingContext).OnAppearing();
};

                // Add fallback initialization with delay since Initialized event might not fire
                System.Diagnostics.Debug.WriteLine("Waiting for VideoView to initialize...");

                Task.Delay(1000).ContinueWith(_ =>
                {
                    System.Diagnostics.Debug.WriteLine("Fallback initialization after delay");

                    // Initialize on UI thread to ensure proper binding
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        try
                        {
                            ((MainViewModel)BindingContext).Initialize();
                            ((MainViewModel)BindingContext).OnAppearing();

                            // Force VideoView to use the MediaPlayer
                            System.Diagnostics.Debug.WriteLine("Forcing VideoView MediaPlayer assignment on UI thread");
                            VideoView.MediaPlayer = ((MainViewModel)BindingContext).MediaPlayer;

                            // Force a refresh of the VideoView
                            if (VideoView.Handler != null)
                            {
                                VideoView.Handler.UpdateValue(nameof(VideoView.MediaPlayer));
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error in UI thread initialization: {ex.Message}");
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in VideoView_HandlerChanged: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("Handler or PlatformView is null!");
        }
    }

    private async void ChangeTrack_Clicked(object sender, EventArgs e)
    {
        // Example assuming 'Application.Current.Dispatcher' is available
        if (Application.Current.Dispatcher.IsDispatchRequired)
        {
            Application.Current.Dispatcher.Dispatch(() =>
            {
                // Ensure MediaPlayer is valid and assigned to VideoView
                if (VideoView.MediaPlayer != null)
                {
                    VideoView.MediaPlayer.ChapterChanged += MediaPlayer_ChapterChanged;
                    VideoView.MediaPlayer.MediaChanged += MediaPlayer_ChangedMedia;
                    VideoView.MediaPlayer.Stop();
                    
                    VideoView.MediaPlayer = null;
                    ((MainViewModel)BindingContext).MediaPlayer.SetVideoTrack(1); // Set the video track to 1
                    VideoView.MediaPlayer = ((MainViewModel)BindingContext).MediaPlayer;
                    
                    VideoView.MediaPlayer.Play();
                }
            });
        }
        else
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Ensure MediaPlayer is valid and assigned to VideoView
                if (VideoView.MediaPlayer != null)
                {
                    VideoView.MediaPlayer.ChapterChanged += MediaPlayer_ChapterChanged;
                    VideoView.MediaPlayer.MediaChanged += MediaPlayer_ChangedMedia;
                    //VideoView.MediaPlayer.Stop();

                    VideoView.MediaPlayer = null;
                    await ((MainViewModel)BindingContext).MediaPlayer.Media.Parse(MediaParseOptions.ParseNetwork);
                    var result =  ((MainViewModel)BindingContext).MediaPlayer.SetVideoTrack(1); // Set the video track to 1
                    VideoView.MediaPlayer = ((MainViewModel)BindingContext).MediaPlayer;

                    VideoView.MediaPlayer.Play();

                    
                    
                    var vtrack = VideoView.MediaPlayer.VideoTrack ; // Set the video track to 1

                    await DisplayAlert("TRACK SETTING RESULT","" + result + "Track: " + vtrack,"OK");

                    //VideoView.MediaPlayer = ((MainViewModel)BindingContext).MediaPlayer;

                    //// Force a refresh of the VideoView
                    //if (VideoView.Handler != null)
                    //{
                    //    VideoView.Handler.UpdateValue(nameof(VideoView.MediaPlayer));
                    //}

                    //VideoView.MediaPlayer.Play();
                }
            });
        }
    }

    private void MediaPlayer_ChangedMedia(object? sender, MediaPlayerMediaChangedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("MediaPlayer_ChangedMedia called");
        VideoView.MediaPlayer.Play();
    }

    private void MediaPlayer_ChapterChanged(object? sender, MediaPlayerChapterChangedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"MediaPlayer_ChapterChanged called: New Chapter = {e.Chapter}");
        VideoView.MediaPlayer.Play();
    }

    private void StopBtn_Clicked(object sender, EventArgs e)
    {
        VideoView.MediaPlayer.Stop();
    }

    private void PlayBtn_Clicked(object sender, EventArgs e)
    {
        VideoView.MediaPlayer.Play();
    }
}
