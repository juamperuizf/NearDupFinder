namespace Repository;
using Domain;
using Repository.Interfaces;

public class ItemList : IItemList
{
    private List<Item> _items;
    public List<Item> Items 
    { 
        get => _items; 
        private set => _items = value; 
    }

    public void AddItem(Item item)
    {
        _items.Add(item);
    }

    public Item SearchItem(int id)
    {
        int index = 0;
        while (index < _items.Count)
        {
            if (_items[index].Id == id)
            {
                return _items[index];
            }
            index++;
        }

        return null; 
    }

    public void DeleteItem(Item item)
    {
        _items.Remove(item);
    }
    
    public List<Item> GetAll()
    {
        return new List<Item>(_items);
    }

    public ItemList()
    {
        

        this.Items = new List<Item>();
        
        
        
    }
    }

