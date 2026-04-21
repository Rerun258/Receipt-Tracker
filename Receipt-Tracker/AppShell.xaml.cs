namespace Receipt_Tracker;

public partial class AppShell : Shell
{
   public AppShell()
   {
      InitializeComponent();

      Routing.RegisterRoute(nameof(ReceiptView), typeof(ReceiptView));


      // Use the Route name defined in your XAML to force the starting tab
      // '//' tells Shell to go to the root of that specific route
      Dispatcher.Dispatch(async () =>
      {
         await Shell.Current.GoToAsync("//MainPage");
      });
   }
}