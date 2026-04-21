using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiteDB;

namespace Receipt_Tracker
{
   public class LocalDbService
   {
      private readonly string _dbPath;

      public LocalDbService()
      {
         // This sets the path to the phone's internal storage
         _dbPath = Path.Combine(FileSystem.AppDataDirectory, "receipts.db");
      }

      public void SaveReceipt(ReceiptModel receipt)
      {
         using var db = new LiteDatabase(_dbPath);
         var collection = db.GetCollection<ReceiptModel>("receipts");

         // Upsert will update the record if the S3Key already exists, or insert if it's new
         collection.Upsert(receipt);
      }

      public List<ReceiptModel> GetAllReceipts()
      {
         using var db = new LiteDatabase(_dbPath);
         var collection = db.GetCollection<ReceiptModel>("receipts");

         // Fetch everything and turn it into a list for our UI
         return collection.FindAll().OrderByDescending(x => x.PurchaseDate).ToList();
      }

      public void DeleteReceipt(string s3Key)
      {
         using var db = new LiteDatabase(_dbPath);
         var collection = db.GetCollection<ReceiptModel>("receipts");
         collection.Delete(s3Key);
      }

      public void ClearAll()
      {
         // Handy for testing or starting over
         if (File.Exists(_dbPath))
         {
            File.Delete(_dbPath);
         }
      }
   }
}
