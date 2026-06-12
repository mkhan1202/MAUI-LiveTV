using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace LiveTvApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitMediaElement(false);

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
