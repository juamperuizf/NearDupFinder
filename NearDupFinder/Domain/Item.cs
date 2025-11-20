namespace Domain;

public class Item
{
    private static int _domainNextId = 1;

    private readonly List<IItemValidator> _validators;

    public Item(List<IItemValidator> validators)
    {
        _validators = validators;
    }
    
    private string _title = string.Empty;
    private string _description = string.Empty;
    private Catalogue _catalogue;
    private double _price;
    private int _stock;
    private string? _brand;
    private string? _model;
    private string? _category;
    private int _catalogueId;
    private string? _imageBase64;
    private int? _stockUmbral;
    
    public int CatalogueId 
    {
        get => _catalogueId;
        set => _catalogueId = value;
    }
    
    public int DomainId { get; set; }
    
    public int Id { get; set; }
    
    public User? CreatedBy { get; set; } 
    
    public string Title 
    {
        get => _title;
        set
        {
            ValidateRequired(value, "Title cant be empty.");
            ValidateMaxLength(value, 120, "Title cant have more than 120 characters.");
            _title = value;
        }
    }
    
    public string Description
    {
        get => _description;
        set
        {
            ValidateRequired(value, "Description cant be empty.");
            ValidateMaxLength(value, 400, "Description cant have more than 400 characters.");
            _description = value;
        }
    }
    
    public string? Brand
    {
        get => _brand;
        set
        {
            ValidateOptionalLength(value, 60, "Brand cant have more than 60 characters.");
            _brand = value;
        }
    }
    
    public string? Model
    {
        get => _model;
        set{
        
            ValidateOptionalLength(value, 60, "Model cant have more than 60 characters.");
            _model = value;
        }
    }
    
    public string? Category {
        get => _category;
        set
        {
            ValidateOptionalLength(value, 40, "Category cant have more than 40 characters.");
            _category = value;
        }
    }
    
    public Catalogue Catalogue { 
        get => _catalogue;
        set => _catalogue = value ?? throw new ArgumentException("Item must belong to a catalogue.");
    }
    
    public double Price {
        get => _price;
        set
        {
            ValidatePrice(value, 1, "Price cant be lower than 1.");
            _price = value;
        }
    }
    
    public int Stock {
        get => _stock;
        set
        {
            ValidateStock(value, 0, "Stock cant be lower than 0.");
            _stock = value;
        }
    }
    
    public string? ImageBase64 { get; set; }
    
    public int? StockUmbral {
        get => _stockUmbral;
        set
        {
            ValidateStockUmbral(value, 0, "Stock umbral cant be lower than 0.");
            _stockUmbral = value;
        }
    }
    
    public List<ClusterItem> ClusterItems { get; set; } = new();
    
    public Item() { }

    public Item(string title, string description, Catalogue catalogue, double price, int stock,
        string? brand = null, string? model = null, string? category = null, string? imageBase64 = null, int? stockUmbral = null)
    {
        AssignNextId();
        
        Title = title;
        Description = description;
        Catalogue = catalogue;
        Price = price;
        Stock = stock;
        Brand = brand;
        Model = model;
        Category = category;
        ImageBase64 = imageBase64;
        StockUmbral = stockUmbral;

    }

    private int AssignNextId()
    {
        return DomainId = _domainNextId++;
    }

    private static void ValidateRequired(string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(message);
    }

    private static void ValidateMaxLength(string value, int maxLength, string message)
    {
        if (value.Length > maxLength)
            throw new ArgumentException(message);
    }

    private static void ValidateOptionalLength(string? value, int maxLength, string message)
    {
        if (!string.IsNullOrEmpty(value) && value.Length > maxLength)
            throw new ArgumentException(message);
    }
    
    private static void ValidatePrice(double value, double minPrice, string message)
    {
        if (value < minPrice)
            throw new ArgumentException(message);
    }
    
    private static void ValidateStock(int value, int minStock, string message)
    {
        if (value < minStock)
            throw new ArgumentException(message);
    }
    private static void ValidateStockUmbral(int? value, int minStock, string message)
    {
        if (value < minStock)
            throw new ArgumentException(message);
    }
    
    public void Validate()
    {
        foreach (var validator in _validators)
            validator.Validate(this);
    }

    public int ReserveItem(int remainingQuantity)
    {
        if (remainingQuantity <= 0)
        {
        }

        if (Stock >= remainingQuantity)
        {
            Stock -= remainingQuantity;
            remainingQuantity = 0;
        }
        else
        {
            remainingQuantity -= Stock;
            Stock = 0;
        }
        return remainingQuantity;
    }
    
}