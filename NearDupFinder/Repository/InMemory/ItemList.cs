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

    public void AddItem(Item i)
    {
       
        if (i == null)
        {
            throw new ArgumentException("El item no puede ser nulo");
        }

        List<Item> existingItems = GetAll();
        int index = 0;
        while(index < existingItems.Count)
        {
            if(existingItems[index].Id == i.Id)
                throw new ArgumentException("El item ya fue agregado a la lista");
            index++;
        }
        _items.Insert(index, i);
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

    public void DeleteItem(int id)
    {
        Item item = SearchItem(id); 
        if (item == null)
            throw new ArgumentException("No existe un item con el ID especificado");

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
