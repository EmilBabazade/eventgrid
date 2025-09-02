using Azure.Messaging.EventGrid;

// replace these to make it work
// get them with az eventgrid topic show 
// --name $topicName -g $resourceGroup --query "endpoint" --output tsv
// az eventgrid topic key list --name $topicName -g $resourceGroup --query "key1" --output tsv
var topicEndpoint = "secret";
var topicKey = "secret";

var client = new EventGridPublisherClient(new Uri(topicEndpoint), new Azure.AzureKeyCredential(topicKey));

for (int i = 0; i < 10; i++)
{
    var eventGridEvent = new EventGridEvent(
        subject: "Hello",
        eventType: "MyeventType",
        dataVersion: "1.0",
        data: new { Message = $"Hei, Hvordan gor det ? {i}" }
    );

    client.SendEventAsync(eventGridEvent).GetAwaiter().GetResult();
    Console.WriteLine("Event sent successfully.");
}