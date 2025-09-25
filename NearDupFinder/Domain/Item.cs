namespace Domain;

public class Item
{
    
    private string _title;
    public string Title 
    {
        get => _title;
        set
        {

            if (string.IsNullOrWhiteSpace(value)) //validacion para titulo vacio
            {
                throw new ArgumentException("El titulo no puede ser vacio");
            }
            _title = value;
        }
    }

    public Item(string title)
    {
        this.Title = title;
    }
    public Item()
    {
        
    }
}