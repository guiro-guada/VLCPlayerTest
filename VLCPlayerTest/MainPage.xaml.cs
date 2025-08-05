using LibVLCSharp.Shared;
using Microsoft.Extensions.Logging;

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

    private void VideoView_MediaPlayerChanged(object sender, MediaPlayerChangedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("VideoView_MediaPlayerChanged called");
        System.Diagnostics.Debug.WriteLine($"New MediaPlayer: {e.NewMediaPlayer}");
        System.Diagnostics.Debug.WriteLine($"Old MediaPlayer: {e.OldMediaPlayer}");
        ((MainViewModel)BindingContext).OnVideoViewInitialized();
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
}
