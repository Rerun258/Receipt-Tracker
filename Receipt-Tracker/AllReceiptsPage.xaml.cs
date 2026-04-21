namespace Receipt_Tracker;

public partial class AllReceiptsPage : ContentPage
{
   // These link to the S3 and LiteDB services we set up
   private readonly S3Service _s3Service = new S3Service();
   private readonly LocalDbService _dbService = new LocalDbService();


   public AllReceiptsPage()
	{
		InitializeComponent();
	}

   protected override void OnAppearing()
   {
      base.OnAppearing();
      LoadFromLocalDb();
   }

   private void LoadFromLocalDb()
   {
      // ReceiptsCollection is recognized because of x:Name in XAML
      ReceiptsCollection.ItemsSource = _dbService.GetAllReceipts();
   }

   private async void OnSyncClicked(object sender, EventArgs e)
   {
      // Uses your  key to pull from S3
      await _s3Service.SyncFromS3();
      LoadFromLocalDb();
      await DisplayAlert("Sync", "Cloud data downloaded to phone.", "OK");
   }
   private async void OnReceiptSelected(object sender, SelectionChangedEventArgs e)
   {
      // Ensure you use 'e.CurrentSelection' for CollectionView
      if (e.CurrentSelection.FirstOrDefault() is ReceiptModel selectedReceipt)
      {
         await Navigation.PushAsync(new ReceiptView(selectedReceipt));

         // This prevents the row from staying highlighted
         ((CollectionView)sender).SelectedItem = null;
      }
   }

}