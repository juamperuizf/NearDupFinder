namespace Repository;
using Domain;
public class ItemList
{
    private List<Item> _items;
    public List<Item> Items 
    { 
        get => _items; 
        private set => _items = value; 
    }
    public ItemList()
    {
        this.Items = new List<Item>();
    }
}