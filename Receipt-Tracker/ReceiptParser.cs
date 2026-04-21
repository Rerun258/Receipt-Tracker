using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Maui.Controls;


namespace Receipt_Tracker
{
   // This class handles the core logic of parsing receipt images using the Gemini API
   public class ReceiptParser
   {
      public async Task<string> Receiptreading(List<byte[]> Images)
      {
         // 1. Initialize the client using your ReciptScannerAPI key
         var client = new Client(apiKey: Secrets.GeminiApiKey);

         // 2. Prepare the prompt
         var parts = new List<Part>
{
    new Part { Text = @"Extract receipt data from these image segments. 

                     INSTRUCTIONS:
                     1. Identify all individual item prices and the tax amount.
                     2. Perform a verification step: Sum (Items + Tax). 
                     3. If your calculated sum does not match the 'Total' printed on the receipt, 
                        re-examine the digits of the printed Total. Look specifically for digits 
                        that could be misidentified (e.g., a 6 appearing as a 5).
                     4. The 'TotalAmount' in the JSON must equal the sum of the items and tax.

                     JSON Schema:
                     {
                       ""StoreName"": ""string"",
                       ""Date"": ""MM/DD/YYYY"",
                       ""tax"": 0.00,
                       ""TotalAmount"": 0.00,
                       ""Items"": [{ ""item"": ""string"", ""price"": 0.00 }]
                     }

                     Return ONLY raw JSON. If a value is unknown, use the defaults: StoreName: 'Unknown', Date: (todays date), tax: 0.00." }
};


         // 3. Add images as raw byte arrays
         foreach (var img in Images)
         {
            parts.Add(new Part
            {
               InlineData = new Blob
               {
                  MimeType = "image/jpeg",
                  Data = img
               }
            });
         }

         // 4. Generate content using the FULL model path
         // This fixes the "models/gemini-1.5-flash is not found" error
         var response = await client.Models.GenerateContentAsync(
             model: "models/gemini-2.5-flash-image",
             contents: new List<Content> { new Content { Parts = parts } }
         );

         return response.Text ?? "{}";
      }
   }
}