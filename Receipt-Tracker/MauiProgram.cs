using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Camera;

namespace Receipt_Tracker;

public static class MauiProgram
{
   public static MauiApp CreateMauiApp()
   {
      var builder = MauiApp.CreateBuilder();
      builder
          .UseMauiApp<App>()
          // These two lines initialize the camera tools you installed
          .UseMauiCommunityToolkit()
          .UseMauiCommunityToolkitCamera()
          .ConfigureFonts(fonts =>
          {
             fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
             fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
          });

      return builder.Build();
   }
}