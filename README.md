# Receipt Tracker (MAUI)

An intelligent mobile application built with **.NET MAUI** that simplifies expense tracking. The app captures receipt images, processes them via **Google Gemini AI**, and utilizes a hybrid storage approach with **AWS S3** and **LiteDB**.

## 🚀 Key Features

* **Intelligent Scanning:** Captures and resizes camera frames to ensure high-quality AI text recognition while minimizing data usage.
* **AI-Powered Extraction:** Uses Gemini 2.5 Flash to pull structured JSON data (Store, Date, Tax, Total, and Line Items) from raw images.
* **Data Verification:** Includes custom prompt logic that forces the AI to cross-verify line-item sums against the printed total for accuracy.
* **Hybrid Storage Model:**
    * **Local:** Instant offline access via **LiteDB** (Fully Functional).
    * **Cloud (In Progress):** Automatic backup to **Amazon S3** for long-term records. *Note: S3 integration is currently in development and not yet active.*
* **Navigation:** Uses .NET MAUI Shell for organized routing between the scanner and history views.

## 🛠️ Technical Stack

* **Framework:** .NET MAUI (.NET 8.0+)
* **AI Engine:** Google Gemini API
* **Cloud Infrastructure:** AWS SDK for .NET (S3) - *Work in Progress*
* **Local Database:** LiteDB
* **UI Components:** CommunityToolkit.Maui & CameraView
* **Data Handling:** Newtonsoft.Json

## 📁 Project Structure

* `ReceiptScanner.cs`: Manages camera hardware, frame capture, and image optimization.
* `ReceiptParser.cs`: Handles API communication with Google GenAI and prompt engineering.
* `S3Service.cs`: **[Under Development]** Contains logic for remote uploads and cloud-to-local synchronization.
* `LocalDbService.cs`: Handles all local CRUD operations for the on-device database.

## 🔑 Security & Setup

This project uses a "Secrets" pattern to keep API credentials out of source control.

### 1. Configure Your Secrets
Create a file named `Secrets.cs` in the root of your project. **Note: This file is excluded from Git.**

```csharp
namespace Receipt_Tracker
{
   internal class Secrets
   {
      public const string AwsAccessKey = "YOUR_AWS_ACCESS_KEY";
      public const string AwsSecretKey = "YOUR_AWS_SECRET_KEY";
      public const string S3BucketName = "YOUR_S3_BUCKET_NAME";
      public const string GeminiApiKey = "YOUR_GEMINI_API_KEY";
   }
}
