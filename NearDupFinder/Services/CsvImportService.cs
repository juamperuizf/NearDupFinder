using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Domain;
using Repository;

namespace Services;

public class CsvImportService
{
    private readonly CatalogueList _catalogueRepo;
    private int _nextInternalId;

    public CsvImportService(CatalogueList catalogueRepo)
    {
        _catalogueRepo = catalogueRepo;
        _nextInternalId = _catalogueRepo.GetNextInternalId();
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
        {
            records.Add(record);
        }

        if (records.Count > 15)
            throw new InvalidOperationException("Maximum of 15 items allowed per import.");

        var existingIds = new HashSet<int>(_catalogueRepo.Catalogues.SelectMany(c => c.Items).Select(i => i.Id));

        foreach (var row in records)
        {
            ValidateRow(row);

            int id;
            if (string.IsNullOrWhiteSpace(row.ID))
                id = _nextInternalId++;
            else if (!int.TryParse(row.ID, out id))
                throw new FormatException($"Invalid ID format: {row.ID}");

            if (existingIds.Contains(id))
                throw new InvalidOperationException($"Duplicate ID detected: {id}");

            existingIds.Add(id);

        
            var catalogue = _catalogueRepo.Catalogues
            .FirstOrDefault(c => c.Title.Equals(row.Catalogue, StringComparison.OrdinalIgnoreCase));

            if (catalogue == null)
            {
                catalogue = new Catalogue
                {
                    Title = row.Catalogue.Trim(),
                    Items = new List<Item>()
                };
                //_catalogueRepo.Catalogues.Add(catalogue);
                _catalogueRepo.AddCatalogue(catalogue);
            }

        
            var item = new Item
            {
                Id = id,
                Title = row.Title.Trim(),
                Brand = row.Brand?.Trim(),
                Model = row.Model?.Trim(),
                Description = row.Description.Trim(),
                Category = row.Category?.Trim()
            };

            catalogue.Items.Add(item);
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