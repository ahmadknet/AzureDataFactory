// Example configurations and helper functions for Azure Data Factory operations
using System;

namespace AdfLearning
{
    /// <summary>
    /// Configuration for Azure Data Factory connection
    /// </summary>
    public class AdfConfig
    {
        public string SubscriptionId { get; set; }
        public string ResourceGroupName { get; set; }
        public string FactoryName { get; set; }
        public string Location { get; set; } = "East US";
    }

    /// <summary>
    /// Represents a linked service configuration for Azure Storage
    /// </summary>
    public class StorageLinkedServiceConfig
    {
        public string Name { get; set; }
        public string AccountName { get; set; }
        public string AccountKey { get; set; }
        public string ConnectionString { get; set; }
    }

    /// <summary>
    /// Represents a dataset configuration for Azure Blob Storage
    /// </summary>
    public class BlobDatasetConfig
    {
        public string Name { get; set; }
        public string LinkedServiceName { get; set; }
        public string Container { get; set; }
        public string FolderPath { get; set; }
        public string FileName { get; set; }
    }

    /// <summary>
    /// Represents a copy activity configuration
    /// </summary>
    public class CopyActivityConfig
    {
        public string Name { get; set; }
        public string SourceDataset { get; set; }
        public string SinkDataset { get; set; }
        public bool EnableStaging { get; set; } = false;
        public string StagingLinkedService { get; set; }
    }

    /// <summary>
    /// Represents a trigger configuration
    /// </summary>
    public class TriggerConfig
    {
        public string Name { get; set; }
        public string PipelineName { get; set; }
        public DateTime StartTime { get; set; }
        public string Frequency { get; set; } // Daily, Hourly, Monthly, etc.
        public int Interval { get; set; } = 1;
    }

    /// <summary>
    /// Helper class for common operations
    /// </summary>
    public static class AdfHelpers
    {
        /// <summary>
        /// Get resource ID for Azure resources
        /// </summary>
        public static string GetResourceId(string subscriptionId, string resourceGroup, 
            string resourceType, string resourceName)
        {
            return $"/subscriptions/{subscriptionId}/resourceGroups/{resourceGroup}/providers/{resourceType}/{resourceName}";
        }

        /// <summary>
        /// Convert activity frequency to TimeSpan
        /// </summary>
        public static TimeSpan GetFrequencyInterval(string frequency, int interval)
        {
            return frequency.ToLower() switch
            {
                "hourly" => TimeSpan.FromHours(interval),
                "daily" => TimeSpan.FromDays(interval),
                "weekly" => TimeSpan.FromDays(interval * 7),
                "monthly" => TimeSpan.FromDays(interval * 30),
                _ => TimeSpan.FromHours(1)
            };
        }
    }
}
