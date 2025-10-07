namespace Services;
using Repository.Interfaces; 

public class ItemService
{
    private readonly IItemList _itemList;

    public ItemService(IItemList itemList)
    {
        _itemList = itemList;
    }
    
}