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
        int index = 0;
        while ((index < _items.Count)&& (_items[index].Id != id))
        {
            index++;
        }
        if (index == _items.Count)
        {
            throw new ArgumentException("No existe un item con el ID especificado");
        }
        _items.RemoveAt(index);
    }

    public ItemList()
    {
        this.Items = new List<Item>();
    }
}
