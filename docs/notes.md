# Create resources in Azure Cosmos DB for NoSQL using .NET

## Step 1: Create resource group
```sh
$ az group create --location westus --name myResourceGroup
```

## Step 2: Declare variables

```sh
resourceGroup=myResourceGroup
accountName=cosmosexercise$RANDOM
```

## Step 3: Create Azure Cosmos DB 🪐 account

```sh
$ az cosmosdb create --name $accountName --resource-group $resourceGroup
```

## Step 4: Show Cosmos DB endpoint

```sh
$ az cosmosdb show --name $accountName \
    --resource-group $resourceGroup \
    --query "documentEndpoint" --output tsv
```

## Step 5: Record primary key

```sh
$ az cosmosdb keys list --name $accountName \
    --resource-group $resourceGroup \
    --query "primaryMasterKey" --output tsv
```