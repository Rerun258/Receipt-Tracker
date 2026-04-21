using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Newtonsoft.Json;
using LiteDB;
using Microsoft.Maui.Storage;

namespace Receipt_Tracker
{
   public class S3Service
   {
      private readonly string _bucketName = Secrets.S3BucketName;
      private readonly IAmazonS3 _s3Client;

      // Points to a secure internal folder on the mobile device
      private readonly string _dbPath = Path.Combine(FileSystem.AppDataDirectory, "receipts.db");

      public S3Service()
      {
         // Pulls credentials from your hidden Secrets.cs file
         var credentials = new Amazon.Runtime.BasicAWSCredentials(
             Secrets.AwsAccessKey,
             Secrets.AwsSecretKey
         );

         // Your bucket was created in us-east-1 (N. Virginia)
         _s3Client = new AmazonS3Client(credentials, RegionEndpoint.USEast1);
      }

      /// <summary>
      /// Uploads the raw JSON text from Gemini to S3.
      /// </summary>
      public async Task UploadJsonAsync(string jsonContent, string storeName, string userName)
      {
         // Creates a unique name: e.g., "20260413_130500_HomeDepot.json"
         string datestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
         string fileName = $"{datestamp}_{storeName.Replace(" ", "_")}.json";
         string key = $"{userName}/{DateTime.Now:yyyy-MM}/{fileName}";

         var putRequest = new PutObjectRequest
         {
            BucketName = _bucketName,
            Key = key,
            ContentBody = jsonContent,
            ContentType = "application/json"
         };

         await _s3Client.PutObjectAsync(putRequest);
      }

      /// <summary>
      /// Pulls new JSON files from S3 and saves them to the local LiteDB.
      /// </summary>
      public async Task SyncFromS3()
      {
         var request = new ListObjectsV2Request { BucketName = _bucketName };
         var response = await _s3Client.ListObjectsV2Async(request);

         // Open LiteDB connection
         using var db = new LiteDatabase(_dbPath);
         var collection = db.GetCollection<ReceiptModel>("receipts");

         // Only look for .json files
         foreach (var s3Object in response.S3Objects.Where(o => o.Key.EndsWith(".json")))
         {
            // Check if we already have this specific S3 Key locally to avoid duplicates
            if (!collection.Exists(x => x.S3Key == s3Object.Key))
            {
               var getRequest = new GetObjectRequest { BucketName = _bucketName, Key = s3Object.Key };
               using var getResponse = await _s3Client.GetObjectAsync(getRequest);
               using var reader = new StreamReader(getResponse.ResponseStream);
               string jsonContent = await reader.ReadToEndAsync();

               var receipt = JsonConvert.DeserializeObject<ReceiptModel>(jsonContent);

               if (receipt != null)
               {
                  receipt.S3Key = s3Object.Key;
                  // If the JSON doesn't include the user, we tag it based on the folder path
                  receipt.UploadedBy = s3Object.Key.Split('/')[0];
                  collection.Insert(receipt);
               }
            }
         }
      }

      /// <summary>
      /// Searches local LiteDB for a specific item and sums the price.
      /// </summary>
      public decimal GetTotalSpentOn(string itemName)
      {
         using var db = new LiteDatabase(_dbPath);
         var collection = db.GetCollection<ReceiptModel>("receipts");

         // Search logic: flattens all items from all receipts and filters by description
         var total = collection.FindAll()
             .SelectMany(r => r.Items)
             .Where(i => i.Description.ToLower().Contains(itemName.ToLower()))
             .Sum(i => i.Price);

         return total;
      }
   }
}