namespace Domain;

public class Item
{
    private static int _nextId = 1;

    private string _title = string.Empty;
    private string _description = string.Empty;
    private string? _brand;
    private string? _model;
    private string? _category;
    private Catalogue _catalogue;
    
    public int Id { get; set; }
    public string Title 
    {
        get => _title;
        set
        {

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El titulo no puede ser vacio");

            if (value.Length > 120)
                throw new ArgumentException("El titulo no puede tener mas de 120 caracteres");
            
            _title = value;
        }
    }
    
    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La descripcion no puede ser vacia");
            if (value.Length > 400)
                throw new ArgumentException("La descripcion no puede tener mas de 400 caracteres");
            
            _description = value;
        }
    }
    
    
    public string? Brand
    {
        get => _brand;
        set
        {
            if (value != null && value.Length > 60)
                throw new ArgumentException("La marca no puede tener mas de 60 caracteres");
            
            _brand = value;
        }
    }

    public string? Model
    {
        get => _model;
        set
        {
            if (value != null && value.Length > 60)
                throw new ArgumentException("El modelo no puede tener mas de 60 caracteres");
            
            _model = value;
        }
    }

    public string? Category {
        get => _category;
        set
        {
            if (value is { Length: > 40 })
                throw new ArgumentException("La categoria no puede tener mas de 40 caracteres");

            _category = value;
        }
    }
    public Catalogue Catalogue { 
        get => _catalogue;
        set => _catalogue = value ?? throw new ArgumentException("El item debe estar asociado a un catalogo");
    }
    
    public Item() { }

    public Item(string title, string description, Catalogue catalogue,
        string? brand = null, string? model = null, string? category = null)
    {
        Id = _nextId++;
        Title = title;
        Description = description;
        Catalogue = catalogue;
        Brand = brand;
        Model = model;
        Category = category;
    }

}