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

    private void ValidateNullItem(Item item)
    {
        if (item == null)
        {
            throw new ArgumentException("El item no puede ser nulo");
        }
    }


    private Item ValidateItemExists(int id)
    {
        Item item = SearchItem(id);
        if (item == null)
        {
            throw new ArgumentException("El item ya fue agregado a la lista");
        }
    }
    
    public void AddItem(Item item)
    {
        ValidateItemExists(item.Id);
        ValidateNullItem(item);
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