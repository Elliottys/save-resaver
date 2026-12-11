using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.IO;

/*
* SET UP EVERYTHING
*/

// Gets our credentials through the environment variable and create a BlobServiceClient with it
string connectionString = Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING") ?? "";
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
    "\nEnter a choice: ");

string choice = Console.ReadLine() ?? "0";

if (choice == "1")
{
    Console.WriteLine("Downloading files from network...");

    // Get all containers
    foreach (var container in blobServiceClient.GetBlobContainers())
    {
        var filePath = downloadDirectory.FullName;

        BlobContainerClient client = blobServiceClient.GetBlobContainerClient(container.Name);

        await foreach (BlobItem blobItem in client.GetBlobsAsync())
        {
            Console.WriteLine("\t" + blobItem.Name);
            BlobClient blobClient = client.GetBlobClient(blobItem.Name);

            var directory = Directory.CreateDirectory(downloadDirectory + "\\" + container.Name);

            await blobClient.DownloadToAsync(directory + "\\" + blobItem.Name);
        }
    }

    // Download files to downloadDirectory

}
else if (choice == "2") // Upload
{
    Console.WriteLine("Uploading files to network...");

    // Create the container and return a container client object
    BlobContainerClient containerClient = await blobServiceClient.CreateBlobContainerAsync(DateTime.Now.Ticks.ToString());


    // Read all files from uploadDirectory
    var files = uploadDirectory.EnumerateFiles();

    foreach (var file in files)
    {
        var filePath = file.DirectoryName + "\\" + file.Name;

        // Get a reference to a blob
        BlobClient blobClient = containerClient.GetBlobClient(file.Name);

        // Upload file to container with file path
        Console.WriteLine(filePath);
        await blobClient.UploadAsync(filePath);
    }
}
else if (choice == "3") // Exit app
{
    Console.WriteLine("Thank you for using Save Resaver");
    Application.Exit();
}
else // Invalid choice
{
    Console.Clear();
    Console.WriteLine("Please choose a valid option.\n");
    Application.Restart();
}

/*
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