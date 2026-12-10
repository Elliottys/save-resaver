using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using System;
using System.IO;
using System.Threading.Tasks;

BlobServiceClient blobServiceClient = new BlobServiceClient("DefaultEndpointsProtocol=https;AccountName=saveresaver;AccountKey=ViSKSKzSLM6iwDdD7FHfOfUJrKnVkRIPEyTqcPvJit4KqYVaq+1WEU5drh5lgrZd9KoBlkfIyN+R+AStVbEi1w==;EndpointSuffix=core.windows.net");

BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient("saves");

BlobClient blobClient = containerClient.GetBlobClient("test.txt");

using FileStream uploadFileStream = File.OpenRead("test.txt");

await blobClient.UploadAsync(uploadFileStream, true);
uploadFileStream.Close();