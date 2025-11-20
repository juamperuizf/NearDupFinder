using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Domain;
using Repository.Interfaces;

namespace Services;

public class CsvImportService
{
    private readonly ICatalogueList _catalogueRepo;

    public CsvImportService(ICatalogueList catalogueRepo)
    {
        _catalogueRepo = catalogueRepo;
    }

    public async Task<List<Item>> ImportAsync(Stream csvStream)
    {
        var results = new List<Item>();

        using var reader = new StreamReader(csvStream);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null
        });

        var records = new List<CsvItemRow>();

        await foreach (var record in csv.GetRecordsAsync<CsvItemRow>())
            records.Add(record);

        if (records.Count > 15)
            throw new InvalidOperationException("Maximum of 15 items allowed per import.");

        // obtener catálogos + items
        var existingIds = _catalogueRepo
            .GetAllCatalogues()
            .SelectMany(c => c.Items)
            .Select(i => i.Id)
            .ToHashSet();

        foreach (var row in records)
        {
            ValidateRow(row);

            // ⚠️ Id del item se IGNORA, EF lo genera
            if (!string.IsNullOrWhiteSpace(row.ID) && !int.TryParse(row.ID, out _))
                throw new FormatException($"Invalid ID format: {row.ID}");

            // buscar catálogo
            var catalogue = _catalogueRepo.SearchCatalogue(row.Catalogue.Trim());

            // si no existe → crearlo
            if (catalogue == null)
            {
                catalogue = new Catalogue
                {
                    Title = row.Catalogue.Trim()
                };

                _catalogueRepo.AddCatalogue(catalogue);
            }

            // crear item sin Id manual: ef se encarga de asignar automaticamente los id's
            var item = new Item
            {
                Title = row.Title.Trim(),
                Brand = row.Brand?.Trim(),
                Model = row.Model?.Trim(),
                Description = row.Description.Trim(),
                Category = row.Category?.Trim(),
                Catalogue = catalogue
            };

            _catalogueRepo.AddItemToCatalogue(catalogue, item);

            results.Add(item);
        }

        return results;
    }

    private static void ValidateRow(CsvItemRow row)
    {
        if (string.IsNullOrWhiteSpace(row.Title))
            throw new InvalidOperationException("Field 'Title' is required.");
        if (string.IsNullOrWhiteSpace(row.Description))
            throw new InvalidOperationException("Field 'Description' is required.");
        if (string.IsNullOrWhiteSpace(row.Catalogue))
            throw new InvalidOperationException("Field 'Catalogue' is required.");
    }

    public class CsvItemRow
    {
        public string ID { get; set; } = "";
        public string Title { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string Catalogue { get; set; } = "";
    }
}
