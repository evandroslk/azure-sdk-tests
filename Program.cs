using System;
using System.Threading.Tasks;
using Azure;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Storage;
using Azure.ResourceManager.Storage.Models;

class Program
{
    static async Task Main(string[] args)
    {
        string subscriptionId = "024d7615-8d2e-4e3a-bbeb-9a9f02db9fa0";
        string resourceGroupName = "rg-storage-sdk-demo";
        string location = "brazilsouth";
        string storageAccountName = "storagesdkdemoevandro"; // precisa ser único globalmente

        var credential = new DefaultAzureCredential();
        var armClient = new ArmClient(credential, subscriptionId);

        // ================================
        // Criar Resource Group
        // ================================
        Console.WriteLine("Criando Resource Group...");

        SubscriptionResource subscription = await armClient.GetDefaultSubscriptionAsync();
        var rgData = new ResourceGroupData(location);

        var rgLro = await subscription.GetResourceGroups()
                                      .CreateOrUpdateAsync(
                                          WaitUntil.Completed,
                                          resourceGroupName,
                                          rgData);

        Console.WriteLine("Resource Group criado!");

        // ================================
        // Criar Storage Account
        // ================================
        Console.WriteLine("Criando Storage Account...");

        var storageSku = new StorageSku(StorageSkuName.StandardLrs);

        var storageData = new StorageAccountCreateOrUpdateContent(
            storageSku,
            StorageKind.StorageV2,
            location);

        var storageLro = await rgLro.Value
                                    .GetStorageAccounts()
                                    .CreateOrUpdateAsync(
                                        WaitUntil.Completed,
                                        storageAccountName,
                                        storageData);

        Console.WriteLine("Storage Account criada com sucesso!");
        Console.WriteLine($"ID: {storageLro.Value.Data.Id}");
    }
}
