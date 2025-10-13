namespace Services;
using Repository.Interfaces; 
using Services.DTOs;
using Domain;

public class ItemService
{
    public ItemService()
    {
    }
    
    public void DeleteItem(Catalogue catalogue, int id)
    {
       
        catalogue.DeleteItem(id);
    }
    
    public Item CreateItem(ItemDto dto, Catalogue catalogue)
    {
        Item item = dto.ToDomain(catalogue);
        return catalogue.CreateItem(item.Title, item.Description, catalogue, item.Brand, item.Model, item.Category);
         
    }
    public Item EditItem(ItemDto dto, Catalogue catalogue)
    {
        Item item = dto.ToDomain(catalogue);
        return catalogue.EditItem(item.Id, item.Title, item.Description, catalogue, item.Brand, item.Model, item.Category);
    }

    public List<Item> GetAllItems(Catalogue catalogue)
    {
        return catalogue.Items;
    }
}