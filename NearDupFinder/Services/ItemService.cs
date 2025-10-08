namespace Services;
using Repository.Interfaces; 
using Domain;

public class ItemService
{
    private readonly IItemList _itemList;

    public ItemService(IItemList itemList)
    {
        if (itemList == null)
        {
            throw new ArgumentException("El repositorio no puede ser nulo");
        }

        _itemList = itemList;
    }
    public void AddItem(Item item)
    {
        _itemList.AddItem(item);
    }
    
    
    
    public Item SearchItem(int id)
    {
        return _itemList.SearchItem(id);
    }
    
    public void DeleteItem(int id)
    {
        _itemList.DeleteItem(id);
    }
    
    public List<Item> GetAll()
    {
        return _itemList.GetAll();
    }
    
}