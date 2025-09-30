
using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using Effort.Internal.DbManagement.Schema;
using Microsoft.WindowsAzure.Storage;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace AzureTables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Construct a new "TableServiceClient using a TableSharedKeyCredential.

            var serviceClient = new TableServiceClient(
      new Uri("https://yamikagovenderstorage.table.core.windows.net"),
      new TableSharedKeyCredential(
          "yamikagovenderstorage",
          "ArLawolWYH+FSesageXp4LnbO0JS1myv4tJFwwNYvdBHwx0oxQqJWiVfPcCOYK1FAZIeUOIhY4zQ+AStu6Qkaw==")
  );

            TableItem table = serviceClient.CreateTableIfNotExists("yamika");
            Console.WriteLine($"The created table's name is  {table.Name}.");

            // Use the <see cref="TableServiceClient"> to query the service. Passing in OData filter strings is optional.

            Pageable<TableItem> queryTableResults = serviceClient.Query(filter: $"TableName eq '{"yamika"}'");

            Console.WriteLine("The following are the names of the tables in the query results:");

            // Iterate through the query results and print each table's name.
            foreach (TableItem item in queryTableResults)
            {
                Console.WriteLine(item.Name);
            }

            // Construct a new TableClient using a TableSharedKeyCredential.
            var tableClient = new TableClient(
                new Uri("https://yamikagovenderstorage.table.core.windows.net"),
                "yamika",
                new TableSharedKeyCredential(
                    "yamikagovenderstorage",
                    "ArLawolWYH+FSesageXp4LnbO0JS1myv4tJFwwNYvdBHwx0oxQqJWiVfPcCOYK1FAZIeUOIhY4zQ+AStu6Qkaw==")
            );

            // Create and add an entity
            var tableEntity = new TableEntity("yamika", "1")
{
    { "Product", "Marker Set" },
    { "Price", 5.00 },
    { "Quantity", 21 }
};

            Console.WriteLine($"{tableEntity.RowKey}: {tableEntity["Product"]} costs ${tableEntity.GetDouble("Price")}.");

            // Add the entity to the table
            tableClient.AddEntity(tableEntity);

            // Query the table for all entities with PartitionKey = 'yamika'
            Pageable<TableEntity> queryResultsFilter = tableClient.Query<TableEntity>(
                filter: "PartitionKey eq 'yamika'"
            );

            // Iterate through and display results
            foreach (TableEntity qEntity in queryResultsFilter)
            {
                Console.WriteLine($"{qEntity.GetString("Product")}: ${qEntity.GetDouble("Price")}");
            }

            Console.WriteLine($"The query returned {queryResultsFilter.Count()} entities.");

            // Delete the table after operations
            serviceClient.DeleteTable("yamika");
            Console.WriteLine("Table 'yamika' has been deleted.");
        }
    }
}