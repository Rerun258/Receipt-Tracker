using Newtonsoft.Json;
using LiteDB;

namespace Receipt_Tracker
{
   public class ReceiptModel
   {
      [BsonId]
      public string S3Key { get; set; } = Guid.NewGuid().ToString();

      [JsonProperty("StoreName")]
      public string StoreName { get; set; }

      [JsonProperty("Date")]
      public DateTime PurchaseDate { get; set; }

      [JsonProperty("TotalAmount")]
      public decimal TotalAmount { get; set; }

      [JsonProperty("tax")]
      public decimal Tax { get; set; }

      [JsonProperty("Items")]
      public List<ReceiptItem> Items { get; set; } = new List<ReceiptItem>();

      // ⭐ NEW FIELD — who uploaded the receipt
      public string UploadedBy { get; set; }
   }

   public class ReceiptItem
   {
      [JsonProperty("item")]
      public string Description { get; set; }

      [JsonProperty("price")]
      public decimal Price { get; set; }
   }
}