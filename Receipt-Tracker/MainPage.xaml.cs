using Newtonsoft.Json;

namespace Receipt_Tracker
{
   public partial class MainPage : ContentPage
   {
      private ReceiptScanner _scanner;
      // 1. Add the Local Database Service
      private readonly LocalDbService _dbService = new LocalDbService();
      private readonly S3Service _s3Service = new S3Service();

      public MainPage()
      {
         InitializeComponent();
         _scanner = new ReceiptScanner(MainCamera);
      }

      private async void OnStartClicked(object sender, EventArgs e)
      {
         StatusLabel.Text = "Scanning...";
         _scanner.CapturedFrames.Clear(); // Clear previous frames before starting a new scan
         await _scanner.StartScanning(800);
      }

      private async void OnStopClicked(object sender, EventArgs e)
      {
         _scanner.StopScanning();
         StatusLabel.Text = "Processing receipt...";

         try
         {
            string result = await Task.Run(async () => {
               var parser = new ReceiptParser();
               return await parser.Receiptreading(_scanner.CapturedFrames);
            });

            // --- NEW CLEANING LOGIC ---
            // 1. Remove Markdown code blocks if they exist (```json and ```)
            string cleanJson = result.Replace("```json", "").Replace("```", "").Trim();

            // 2. Log it so you can see exactly what is failing in the Output window
            System.Diagnostics.Debug.WriteLine("CLEANED JSON: " + cleanJson);

            // 3. Attempt to deserialize the cleaned string
            var receiptData = JsonConvert.DeserializeObject<ReceiptModel>(cleanJson);

            if (receiptData != null)
            {
               _dbService.SaveReceipt(receiptData);
               StatusLabel.Text = $"Saved {receiptData.StoreName}!";
            }
         }
         catch (JsonReaderException jsonEx)
         {
            // This will now catch that "Unexpected character" error specifically
            StatusLabel.Text = "JSON Error: AI returned invalid format.";
            System.Diagnostics.Debug.WriteLine("JSON FAIL: " + jsonEx.Message);
         }
         catch (Exception ex)
         {
            StatusLabel.Text = "Error: " + ex.Message;
         }
      }

      private async void OnViewAllReceiptsClicked(object sender, EventArgs e)
      {
         if (Shell.Current != null)
         {
            await Shell.Current.GoToAsync("//AllReceiptsPage");
         }
         else
         {
            // Fallback if Shell isn't ready
            await Navigation.PushAsync(new AllReceiptsPage());
         }
      }  

      private void OnMediaCaptured(object sender, CommunityToolkit.Maui.Views.MediaCapturedEventArgs e)
      {
         if (e.Media != null)
         {
            _scanner.AddFrame(e.Media);
         }
      }
   }
}