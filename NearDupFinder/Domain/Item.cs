using System.ComponentModel;
using System.Xml.Schema;

namespace Domain;

public class Item
{
    private static int _nextId = 1;
    private string _title;
    private string _brand;
    private string _model;
    private string _description;
    private string _category;
    private Catalogue _catalogue;
    
    public int Id { get; private set; }
    public string Title 
    {
        get => _title;
        set
        {

            if (string.IsNullOrWhiteSpace(value)) //validacion para titulo vacio
            {
                throw new ArgumentException("El titulo no puede ser vacio");
            }

            if (value.Length > 120) //validacion largo de titulo
            {
                throw new ArgumentException("El titulo no puede tener mas de 120 caracteres");
            }
            _title = value;
        }
    }
    
    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) //validacion para descripcion vacia
            {
                throw new ArgumentException("La descripcion no puede ser vacia");
            }
            if (value.Length > 400) //validacion largo de descripcion
            {
                throw new ArgumentException("La descripcion no puede tener mas de 400 caracteres");
            }
            _description = value;
        }
    }
    
    
    public Catalogue Catalogue { 
    get => _catalogue;
    set
    {
        if (value == null) //validacion para descripcion vacia
        {
                throw new ArgumentException("El item debe estar asociado a un catalogo");
        }
        _catalogue = value;
    }
    }
    
    
    public string? Brand
    {
        get => _brand;
        set
        {
            if (value != null && value.Length > 60) //validacion largo de marca
            {
                throw new ArgumentException("La marca no puede tener mas de 60 caracteres");
            }
            _brand = value;
        }
    }

    public string? Model
    {
        get => _model;
        set
        {
            if (value != null && value.Length > 60)
            {
                throw new ArgumentException("El modelo no puede tener mas de 60 caracteres");
            }

            _model = value;
        }
    }
    
    public string? Category {
        get => _category;
        set
        {
            if (value != null && value.Length > 40)
            {
                throw new ArgumentException("La categoria no puede tener mas de 40 caracteres");
            }

            _category = value;
        }}

    

    public Item(string title,  string description, Catalogue catalogue, string brand = null, string model = null, string  category = null)
    {
        this.Id = _nextId++; 
        this.Title = title;
        this.Description = description;
        this.Catalogue = catalogue;
        
        //opcionales
        this.Brand = brand;
        this.Model = model;
        this.Category = category;
        
    }
    public Item() { }
}