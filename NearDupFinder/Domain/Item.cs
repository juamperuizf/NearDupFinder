namespace Domain;

public class Item
{
    
    private string _title;
    public string Title 
    {
        get => _title;
        set
        {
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