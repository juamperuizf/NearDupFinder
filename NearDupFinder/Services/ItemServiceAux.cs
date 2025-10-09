namespace Services;
using Repository.Interfaces; 
using Domain;

public class ItemServiceAux
{
    private readonly IItemList _itemList;

    public ItemServiceAux(IItemList itemList)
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


    private void ValidateItemExists(int id)
    {
        Item item = SearchItem(id);
        if (item != null)
        {
            throw new ArgumentException("El item ya fue agregado a la lista");
        }
    }
    
    private Item ValidateReturnItemExists(int id)
    {
        Item item = SearchItem(id);
        if (item == null)
        {
            throw new ArgumentException("No existe un item con el ID especificado");
        }

        return item;
    }
    
    public void AddItem(Item item)
    {
        ValidateNullItem(item);
        ValidateItemExists(item.Id);
        _itemList.AddItem(item);
    }
    
    public Item SearchItem(int id)
    {
        return _itemList.SearchItem(id);
    }
    
    public void DeleteItem(int id)
    {
        Item item = ValidateReturnItemExists(id);
        _itemList.DeleteItem(item);
    }
    
    public List<Item> GetAll()
    {
        return _itemList.GetAll();
    }
    
}