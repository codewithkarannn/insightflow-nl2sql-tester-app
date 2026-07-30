using InsightFlow.Nl2Sql;
using InsightFlow.Nl2Sql.Abstractions;
using InsightFlow.Nl2Sql.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Nl2SqlPackageTester;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("==================================================");
        Console.WriteLine(" InsightFlow.Nl2Sql Interactive Console Tester ");
        Console.WriteLine("==================================================\n");

        // 1. Setup SQLite Database File
        const string dbPath = "sample_store.db";
        DatabaseSeeder.SeedDatabase(dbPath);
        var connectionString = $"Data Source={dbPath}";

        // 2. Setup Dependency Injection
        var services = new ServiceCollection();

        string apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY")
                        ?? throw new InvalidOperationException("OPENROUTER_API_KEY environment variable is missing.");

        services.AddNl2SqlEngine(options =>
        {
            options.ApiKey = apiKey;
            options.ModelName = "openai/gpt-oss-20b:free";
            options.MaxRowLimit = 50;
            options.BaseUrl = "https://openrouter.ai/api/v1";
            options.QueryTimeoutSeconds = 55;
        });

        using var provider = services.BuildServiceProvider();
        var engine = provider.GetRequiredService<INl2SqlEngine>();

        // 3. Define Security Context with Column Masking
        var securityContext = new UserSecurityContext(
            UserId: "usr_karan",
            Role: "Analyst",
            RestrictedColumns: new HashSet<string> { "Customers.PasswordHash", "Customers.CreditCardNumber" }
        );

        Console.WriteLine("Security Rule Active: 'Customers.PasswordHash' and 'Customers.CreditCardNumber' are masked.");
        Console.WriteLine("Type your question in plain English, or type 'exit' to quit.\n");

        // 4. Interactive Loop
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Ask a question: ");
            Console.ResetColor();

            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            if (input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nExiting tester. Goodbye!");
                break;
            }

            Console.WriteLine("Processing prompt with InsightFlow.Nl2Sql...");

            var result = await engine.ExecuteQueryAsync(input, connectionString, securityContext);

            Console.WriteLine("--------------------------------------------------");
            if (result.IsSuccess)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"⚡ Generated SQL: {result.GeneratedSql}");
                Console.ResetColor();

                Console.WriteLine($"Rows Returned ({result.Data?.Count ?? 0}):");

                if (result.Data != null && result.Data.Count > 0)
                {
                    foreach (var row in result.Data)
                    {
                        var rowStr = string.Join(" | ", row.Select(kv => $"{kv.Key}: {kv.Value}"));
                        Console.WriteLine($"  {rowStr}");
                    }
                }
                else
                {
                    Console.WriteLine("(No matching records found)");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" Error / Guardrail Triggered: {result.ErrorMessage}");
                Console.ResetColor();
            }

            Console.WriteLine("--------------------------------------------------\n");
        }
    }
}