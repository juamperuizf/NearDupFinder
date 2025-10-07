namespace Services;
using Repository.Interfaces; 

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
    
}