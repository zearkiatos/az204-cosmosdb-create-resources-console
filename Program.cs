using Microsoft.Azure.Cosmos;
using Configuration;
using Product.Domain;

string databaseName = AppConfiguration.DatabaseName;
string containerName = AppConfiguration.ContainerName;

AppConfiguration.ValidateConfiguration();
string cosmosDbAccountUrl = AppConfiguration.DocumentEndpoint;
string accountKey = AppConfiguration.AccountKey;

if (string.IsNullOrEmpty(cosmosDbAccountUrl) || string.IsNullOrEmpty(accountKey))
{
    Console.WriteLine("Please set the DOCUMENT_ENDPOINT and ACCOUNT_KEY environment variables.");
    return;
}

CosmosClient client = new(
    accountEndpoint: cosmosDbAccountUrl,
    authKeyOrResourceToken: accountKey
);


try
{
    Database database = await client.CreateDatabaseIfNotExistsAsync(databaseName);
    Console.WriteLine($"Created or retrieved database: {database.Id}");


    Container container = await database.CreateContainerIfNotExistsAsync(
    id: containerName,
    partitionKeyPath: "/id"
    );
    Console.WriteLine($"Created or retrieved container: {container.Id}");


    ProductModel newItem = new ProductModel
    {
        id = Guid.NewGuid().ToString(),
        name = "Sample Item",
        description = "This is a sample item in my Azure Cosmos DB exercise."
    };

    ItemResponse<ProductModel> createResponse = await container.CreateItemAsync(
    item: newItem,
    partitionKey: new PartitionKey(newItem.id)
);

    Console.WriteLine($"Created item with ID: {createResponse.Resource.id}");
    Console.WriteLine($"Request charge: {createResponse.RequestCharge} RUs");


}
catch (CosmosException ex)
{
    Console.WriteLine($"Cosmos DB Error: {ex.StatusCode} - {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}