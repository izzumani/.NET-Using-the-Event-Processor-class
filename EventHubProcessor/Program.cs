

using System.Text;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Processor;
using Azure.Storage.Blobs;

string eventHubConnectionString="Endpoint=sb://<your-event-hub-namespace>.servicebus.windows.net/;SharedAccessKeyName=<your-shared-access-key-name>;SharedAccessKey=<your-shared-access-key>;EntityPath=<your-event-hub-name>";
string blobConnectionString="DefaultEndpointsProtocol=https;AccountName=<your-account-name>;AccountKey=<your-account-key>;EndpointSuffix=core.windows.net";
string consumerGroup="$Default";
string containerName="checkpoint";

BlobContainerClient blobContainerClient = new BlobContainerClient(blobConnectionString,containerName);

EventProcessorClient eventProcessorClient= new EventProcessorClient
(blobContainerClient,consumerGroup,eventHubConnectionString);

eventProcessorClient.ProcessEventAsync+=processEventHandler;
eventProcessorClient.ProcessErrorAsync+=processErrorHandler;

await eventProcessorClient.StartProcessingAsync();
Console.ReadKey();
await eventProcessorClient.StopProcessingAsync();

async Task processEventHandler(ProcessEventArgs eventArgs)
{
    Console.WriteLine("\tReceived event: {0}", Encoding.UTF8.GetString(eventArgs.Data.Body.ToArray()));
}

async Task processErrorHandler(ProcessErrorEventArgs eventArgs)
{
    Console.WriteLine(eventArgs.Exception.Message);

}