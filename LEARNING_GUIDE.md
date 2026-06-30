# Azure Data Factory .NET Learning Examples

This folder contains practical examples for learning Azure Data Factory concepts using .NET.

## Quick Start

1. **Restore dependencies**
   ```bash
   dotnet restore
   ```

2. **Build the project**
   ```bash
   dotnet build
   ```

3. **Configure Azure credentials**
   - Update `appsettings.json` with your Azure subscription details
   - Run `az login` to authenticate

4. **Run the app**
   ```bash
   dotnet run
   ```

## File Structure

- **Program.cs** - Main application with example methods
- **AdfConfig.cs** - Configuration classes and helper functions
- **appsettings.json** - Azure subscription settings
- **README.md** - Detailed documentation

## What You'll Learn

✓ Connect to Azure using Azure Identity SDK  
✓ Authenticate with DefaultAzureCredential  
✓ Create Data Factories programmatically  
✓ Configure Linked Services  
✓ Create Datasets  
✓ Build Pipelines with Copy activities  
✓ Work with Azure Resource Manager SDK  

## Key Concepts Covered

| Concept | Description |
|---------|-------------|
| **Linked Services** | Connections to data sources |
| **Datasets** | Data structure and location references |
| **Pipelines** | Orchestration workflows |
| **Activities** | Individual tasks (Copy, Transform, etc.) |
| **Triggers** | Schedule-based or event-based execution |

## Examples Included

1. **List Data Factories** - Query existing ADF instances
2. **Create Data Factory** - Provision new resource
3. **Create Linked Service** - Connect to Azure Storage
4. **Create Dataset** - Define data structure
5. **Create Copy Pipeline** - Move data between locations

## Next Steps

After running the examples:
1. Explore Azure Portal to see created resources
2. Modify examples for your own data sources
3. Add error handling and logging
4. Explore transformation activities
5. Implement parameter-based pipelines

## Useful Commands

```bash
# Build
dotnet build

# Run
dotnet run

# Add NuGet package
dotnet add package <package-name>

# List project dependencies
dotnet list package

# Clean build artifacts
dotnet clean
```

## Troubleshooting

- **Not authenticated?** Run `az login`
- **Permission denied?** Check role assignments in Azure Portal
- **Package errors?** Run `dotnet restore` again
- **Build fails?** Ensure .NET 8.0+ is installed

## Resources

- [ADF Documentation](https://learn.microsoft.com/azure/data-factory/)
- [.NET SDK](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/datafactory)
- [Azure Authentication](https://learn.microsoft.com/dotnet/api/overview/azure/identity-readme)

Happy learning! 🚀
