using System;
using System.Collections.Generic;
using System.IO; // Required for MemoryStream
using System.Threading.Tasks;
using CommunityToolkit.Maui.Views; // Required for CameraView
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Platform;

namespace Receipt_Tracker
{
   // Changed to 'public' so your MainPage can see it
   public class ReceiptScanner
   {
      private readonly CameraView _cameraView;
      private bool _isScanning;
      public List<byte[]> CapturedFrames { get; } = new();

      public ReceiptScanner(CameraView cameraView)
      {
         _cameraView = cameraView;
      }

      // NEW METHOD: This catches the "shout" from the camera
      public void AddFrame(Stream imageStream)
      {
         var ms = new MemoryStream();
         imageStream.CopyTo(ms);
         ms.Position = 0;

         // Resize immediately
         byte[] resized = ResizeImage(ms);

         CapturedFrames.Add(resized);

         System.Diagnostics.Debug.WriteLine($"Captured frame #{CapturedFrames.Count}");
      }

      public byte[] ResizeImage(MemoryStream incomingStream)
      {
         // Use the full namespace to avoid the "ambiguous" error
         Microsoft.Maui.Graphics.IImage image = PlatformImage.FromStream(incomingStream);

         // Resize to a width of 800px (plenty for AI to read text)
         Microsoft.Maui.Graphics.IImage resized = image.Downsize(800, true);

         // Return as a smaller byte array
         return resized.AsBytes(ImageFormat.Jpeg, 0.75f);
      }

      public async Task StartScanning(int intervalMs = 1000)
      {
         _isScanning = true;
         while (_isScanning)
         {
            // Just trigger the hardware
            await _cameraView.CaptureImage(CancellationToken.None);
            System.Diagnostics.Debug.WriteLine("Triggered camera capture");
            await Task.Delay(intervalMs);
         }
      }

      public void StopScanning() => _isScanning = false;
   }
}