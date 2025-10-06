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

    public void AddItem(Item i)
    {
        int index = 0;
        while (index < _items.Count) 
        {
            
            
            if(_items[index].Id == i.Id) {
                throw new ArgumentException("El item ya fue agregado a la lista");
            }
            index++;
        }
        _items.Insert(index, i);
    }
    
    
    public ItemList()
    {
        this.Items = new List<Item>();
    }
}
