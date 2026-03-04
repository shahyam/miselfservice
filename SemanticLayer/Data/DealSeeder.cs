using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using SemanticLayer.Models;
using System.Globalization;

namespace SemanticLayer.Data;

public static class DealSeeder
{
    public static async Task SeedAsync(DealsDbContext dbContext, string csvPath, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Deals.AsNoTracking().AnyAsync(cancellationToken))
        {
            return;
        }

        if (!File.Exists(csvPath))
        {
            throw new FileNotFoundException("CSV file not found.", csvPath);
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            PrepareHeaderForMatch = args => args.Header.ToLowerInvariant()
        };

        using var reader = new StreamReader(csvPath);
        using var csv = new CsvReader(reader, config);

        csv.Context.RegisterClassMap<DealCsvMap>();
        var records = csv.GetRecords<Deal>().ToList();

        dbContext.Deals.AddRange(records);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
