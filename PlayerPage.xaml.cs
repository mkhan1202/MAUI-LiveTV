using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;

namespace LiveTvApp;

public partial class PlayerPage : ContentPage
{
    public PlayerPage(string streamUrl, Dictionary<string, string>? headers = null)
    {
        InitializeComponent();

        var source = new UriMediaSource
        {
            Uri = new Uri(streamUrl)
        };

        if (headers is not null)
        {
            foreach (var header in headers)
            {
                source.HttpHeaders.Add(header.Key, header.Value);
            }
        }

        VideoPlayer.Source = source;
        VideoPlayer.MediaOpened += OnMediaOpened;
        VideoPlayer.MediaFailed += OnMediaFailed;
    }

    private void OnMediaOpened(object? sender, EventArgs e)
    {
        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
    }

    private async void OnMediaFailed(object? sender, MediaFailedEventArgs e)
    {
        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
        await DisplayAlertAsync("Stream Error", e.ErrorMessage, "OK");
    }

    protected override bool OnBackButtonPressed()
    {
        VideoPlayer.Stop();
        return base.OnBackButtonPressed();
    }
}
