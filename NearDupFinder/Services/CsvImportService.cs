using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Domain;
using Repository.Interfaces;

namespace Services;

public class CsvImportService
{
    private readonly ICatalogueRepository _catalogueRepository;

    public CsvImportService(ICatalogueRepository catalogueRepository)
    {
        _catalogueRepository = catalogueRepository;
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

        foreach (var row in records)
        {
            ValidateRow(row);

            var catalogue = _catalogueRepository.SearchCatalogue(row.Catalogue.Trim());

            if (catalogue == null)
            {
                catalogue = new Catalogue
                {
                    Title = row.Catalogue.Trim(),
                    Description = ""
                };

                _catalogueRepository.AddCatalogue(catalogue);
            }

            // ef se encarga de asignar id del item
            var item = new Item
            {
                Title = row.Title.Trim(),
                Brand = row.Brand?.Trim(),
                Model = row.Model?.Trim(),
                Description = row.Description.Trim(),
                Category = row.Category?.Trim(),
                Catalogue = catalogue
            };

            catalogue.Items.Add(item);
            _catalogueRepository.UpdateCatalogue(catalogue);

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
