# Azure Data Factory Learning App

A .NET Core console application to learn and practice Azure Data Factory (ADF) concepts.

## Features

- **List Data Factories** - Retrieve all ADF instances in your subscription
- **Create Data Factory** - Provision a new ADF resource
- **Create Linked Services** - Configure connections to data sources (Azure Storage, SQL, etc.)
- **Create Datasets** - Define data structure and location
- **Create Pipelines** - Build data workflows with activities
- **Trigger Pipeline Runs** - Execute pipelines and monitor execution

## Prerequisites

- **.NET 8.0 SDK** or later
- **Azure Subscription**
- **Azure CLI** (for authentication)
  ```bash
  az login
  ```
- **Necessary permissions** in your Azure subscription

## Setup

1. **Clone or create the project**
   ```bash
   cd c:\Demo\AzureDataFactory
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure settings**
   Edit `appsettings.json` with your Azure details:
   ```json
   {
     "AzureDataFactory": {
       "SubscriptionId": "your-subscription-id",
       "ResourceGroupName": "your-resource-group",
       "FactoryName": "your-adf-name",
       "Location": "East US"
     }
   }
   ```

4. **Authenticate with Azure**
   ```bash
   az login
   az account set --subscription "your-subscription-id"
   ```

## Usage

### Build the project
```bash
dotnet build
```

### Run the application
```bash
dotnet run
```

### Examples

Uncomment the desired operation in `Program.cs` and run:

```csharp
// Example 1: Create a Data Factory
await CreateDataFactory(credential, subscriptionId, resourceGroup, factoryName);

// Example 2: Create a Linked Service
await CreateLinkedService(credential, subscriptionId, resourceGroup, factoryName, 
    "MyStorageLinkedService", storageAccountName, storageAccountKey);

// Example 3: Create a Dataset
await CreateDataset(credential, subscriptionId, resourceGroup, factoryName,
    "MyDataset", "MyStorageLinkedService", "input", "data.csv");

// Example 4: Create a Copy Pipeline
await CreateCopyPipeline(credential, subscriptionId, resourceGroup, factoryName,
    "MyCopyPipeline", "SourceDataset", "SinkDataset");
```

## Azure Data Factory Concepts

### Linked Services
Connection information to external data stores:
- Azure Storage
- SQL Database
- Azure Cosmos DB
- REST API
- And many more...

### Datasets
Structures that reference data in linked services:
- Define the schema
- Point to specific files, tables, or containers
- Can be used as inputs/outputs in activities

### Pipelines
Orchestration workflows containing activities:
- Copy Data activity
- Data transformation (Spark, HDInsight)
- Web activities
- Execute pipeline activity
- Custom activities

### Activities
Individual tasks within a pipeline:
- **Copy Activity** - Move data between sources and sinks
- **Transform Activities** - Process data (Mapping data flows, Hive, Pig, etc.)
- **Control Flow** - If, ForEach, Until loops

### Triggers
Execution schedules:
- **Schedule Trigger** - Time-based execution
- **Tumbling Window** - Time-series processing
- **Event-based Trigger** - React to events

## Key Classes

| Class | Purpose |
|-------|---------|
| `DataFactoryClient` | Main client for ADF operations |
| `LinkedServiceData` | Represents a linked service |
| `DatasetData` | Represents a dataset |
| `PipelineData` | Represents a pipeline |
| `PipelineActivity` | Base class for pipeline activities |
| `CopyActivity` | Copy data activity |

## Common Patterns

### Pattern 1: Copy Data from Blob to Blob
```
Linked Service (Storage A) → Dataset (Input)
                                    ↓
                            Copy Activity
                                    ↓
Linked Service (Storage B) → Dataset (Output)
```

### Pattern 2: Transform Data
```
Input Dataset → Mapping Data Flow → Output Dataset
```

### Pattern 3: Orchestration
```
Check File Exists → If Yes → Copy Data → Send Notification
                        → If No → Log Error
```

## Learning Resources

- [Azure Data Factory Documentation](https://learn.microsoft.com/en-us/azure/data-factory/)
- [.NET SDK for Azure Data Factory](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/datafactory)
- [Azure Data Factory Tutorial](https://learn.microsoft.com/en-us/azure/data-factory/introduction)
- [Hands-on Labs](https://github.com/Microsoft/AzureDataFactoryLabs)

## Troubleshooting

### Authentication Issues
```bash
# Clear cached credentials
az account clear

# Login again
az login

# Set subscription
az account set --subscription "subscription-id"
```

### Network Issues
- Ensure your network allows connections to Azure endpoints
- Check Azure Storage firewall settings if using private endpoints

### Permission Errors
- Ensure your user has `Data Factory Contributor` role
- Check resource group permissions

## Next Steps

1. Create a Data Factory in the Azure Portal
2. Experiment with linked services
3. Create simple datasets
4. Build and run your first pipeline
5. Monitor pipeline executions
6. Explore advanced features (Mapping Data Flows, parameters, etc.)

## License

This is a learning project. Feel free to modify and distribute as needed.
