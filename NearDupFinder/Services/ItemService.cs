namespace Services;
using Repository.Interfaces; 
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
    
    public void CreateItem(string title,  string description, Catalogue catalogue, string brand = null, string model = null, string  category = null)
    {
        catalogue.CreateItem(title, description, catalogue, brand, model, category);
    }
    public void EditItem(int id, string title,  string description, Catalogue catalogue, string brand = null, string model = null, string  category = null)
    {
        
        catalogue.EditItem(id, title, description, catalogue, brand, model, category);
        
    }

    public List<Item> GetAllItems(Catalogue catalogue)
    {
        return catalogue.Items;
    }
}