namespace Receipt_Tracker;

public partial class ReceiptView : ContentPage
{
   private readonly LocalDbService _dbService = new LocalDbService();
   private readonly ReceiptModel _currentReceipt;

   public ReceiptView(ReceiptModel receipt)
   {
      InitializeComponent();
      _currentReceipt = receipt;
      BindingContext = _currentReceipt;
   }

   private async void OnDeleteClicked(object sender, EventArgs e)
   {
      bool confirm = await DisplayAlert("Delete", "Are you sure you want to delete this receipt?", "Yes", "No");

      if (confirm)
      {
         // Use the S3Key (the BsonId) to delete from LiteDB
         _dbService.DeleteReceipt(_currentReceipt.S3Key);

         // Pop back to the AllReceiptsPage
         await Navigation.PopAsync();
      }
   }
}