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
    public void AddItem(Item i)
    {
        if (i == null)
        {
            throw new ArgumentException("El item no puede ser nulo");
        }

        var existingItems = _itemList.GetAll();
        int index = 0;
        while(index < existingItems.Count)
        {
            if(existingItems[index].Id == i.Id)
                throw new ArgumentException("El item ya fue agregado a la lista");
            index++;
        }
        _itemList.AddItem(i);
    }
    
    public Item SearchItem(int id)
    {
        return _itemList.SearchItem(id);
    }
    
    public void DeleteItem(int id)
    {
        _itemList.DeleteItem(id);
    }
    
}