using System;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.ResourceManager;

namespace AdfLearning
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Data Factory Learning App");
            Console.WriteLine("================================\n");

            try
            {
                // Initialize Azure clients (authentication demo)
                var credential = new DefaultAzureCredential();
                var armClient = new ArmClient(credential);

                Console.WriteLine("✓ DefaultAzureCredential created. ");
                Console.WriteLine("You can authenticate with 'az login' or environment credentials.");

                Console.WriteLine("\nThis learning project contains examples and CLI snippets in README.md.");
                Console.WriteLine("To deploy resources, use the Azure CLI (recommended) or enable the Resource Manager SDK examples.");

                Console.WriteLine("\nQuick CLI example to create a resource group and Data Factory:");
                Console.WriteLine("  az group create --name MyResourceGroup --location \"East US\"");
                Console.WriteLine("  az datafactory factory create --resource-group MyResourceGroup --name MyFactory --location \"East US\"");

                Console.WriteLine("\nNext steps:\n- Update appsettings.json with your subscription and resource names\n- Run 'az login' and set your subscription\n- Reopen README.md for example commands");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
