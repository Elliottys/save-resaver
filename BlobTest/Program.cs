using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.Windows.Forms;
using System.IO;

/*
* SET UP EVERYTHING
*/

// Gets our credentials through the environment variable and create a BlobServiceClient with it
string connectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING");
var blobServiceClient = new BlobServiceClient(connectionString);

// Create directories for use with application
var uploadDirectory = Directory.CreateDirectory("Files to Upload");
var downloadDirectory = Directory.CreateDirectory("Files Downloaded");

/*
* APPLICATION
*/

Console.Write("Please choose an operation.\n" +
    "1. Download files\n" +
    "2. Upload files\n" +
    "3. Exit\n" +
    "\nEnter a number: ");

string Key = Console.ReadLine();

if (Key == "1")
{
    Console.WriteLine("Downloading files from network...");
}
else if (Key == "2")
{
    Console.WriteLine("Uploading files to network...");
}
else if (Key == "3")
{
    Console.WriteLine("Thank you for using Save Resaver");
    Application.Exit();
}
else
{
    Console.Clear();
    Console.WriteLine("Please choose a valid option.\n");
    Application.Restart();
}

/*
    * UPLOAD
*/

/*

//Create a unique name for the container
string containerName = "quickstartblobs" + Guid.NewGuid().ToString();

// Create the container and return a container client object
BlobContainerClient containerClient = await blobServiceClient.CreateBlobContainerAsync(containerName);

// Create a local file in the ./data/ directory for uploading and downloading
string localPath = "data";
Directory.CreateDirectory(localPath);
string fileName = "quickstart" + Guid.NewGuid().ToString() + ".txt";
string localFilePath = Path.Combine(localPath, fileName);

// Write text to the file
await File.WriteAllTextAsync(localFilePath, "Hello, World!");

// Get a reference to a blob
BlobClient blobClient = containerClient.GetBlobClient(fileName);

Console.WriteLine("Uploading to Blob storage as blob:\n\t {0}\n", blobClient.Uri);

// Upload data from the local file
await blobClient.UploadAsync(localFilePath, true);

Console.WriteLine("Listing blobs...");

// List all blobs in the container
await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
{
    Console.WriteLine("\t" + blobItem.Name);
}

// Download the blob to a local file
// Append the string "DOWNLOADED" before the .txt extension 
// so you can compare the files in the data directory
string downloadFilePath = localFilePath.Replace(".txt", "DOWNLOADED.txt");

Console.WriteLine("\nDownloading blob to\n\t{0}\n", downloadFilePath);

// Download the blob's contents and save it to a file
await blobClient.DownloadToAsync(downloadFilePath);

// Clean up
Console.Write("Press any key to begin clean up");
Console.ReadLine();

Console.WriteLine("Deleting blob container...");
await containerClient.DeleteAsync();

Console.WriteLine("Deleting the local source and downloaded files...");
File.Delete(localFilePath);
File.Delete(downloadFilePath);

Console.WriteLine("Done");
*/