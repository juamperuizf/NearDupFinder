namespace Domain;

public class Item
{
    
    private string _title;
    private string _brand;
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
    public string? Brand
    {
        get;
        set;
    }

    public Item(string title, string brand = null)
    {
        this.Title = title;
        this.Brand = brand;
    }
    internal Item() { }
}