namespace LiveTvApp;

public partial class App : Application
{
    private const string StreamUrl = "https://tvsen7.aynaott.com/tsports-hd/index.m3u8?e=1779283784&u=78be6644-0a65-48ec-81a4-089ac65a2619&token=3b4c5a2cfa872fa7f91ffbfb4aa0f658";

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var headers = new Dictionary<string, string>
        {
            ["User-Agent"] = "Mozilla/5.0 (Android 10; Mobile; rv:120.0) Gecko/120.0 Firefox/120.0",
            ["Referer"] = "https://aynaott.com/"
        };

        return new Window(new PlayerPage(StreamUrl, headers));
    }
}
