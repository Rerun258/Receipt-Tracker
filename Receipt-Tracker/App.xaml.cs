namespace Receipt_Tracker;

public partial class App : Application
{
   public App()
   {
      InitializeComponent();
      // ❌ DELETE this line: MainPage = new NavigationPage(new AllReceiptsPage());
   }

   protected override Window CreateWindow(IActivationState? activationState)
   {
      // ✅ Only do this. It creates the window and sets the page in one go.
      return new Window(new NavigationPage(new MainPage()));
   }
}