namespace Services;
using Repository.Interfaces; 
using Domain;

public class ItemService
{
    private readonly ICatalogueList _catalogueRepository;

    public ItemService(ICatalogueList catalogueRepository)
    {
        ValidateRepository(catalogueRepository);
        _catalogueRepository = catalogueRepository;
    }

    private static void ValidateRepository(ICatalogueList repository)
    {
        if (repository == null)
        {
            throw new ArgumentException("El repositorio no puede ser nulo");
        }
    }

    private void ValidateItemNull(Item item)
    {
        if (item == null)
        {
            throw new ArgumentException("El item no puede ser nulo");
        }
    }

    private Item SearchNotNullItem(Catalogue catalogue, int id)
    {
        Item item = SearchItem(catalogue, id);
        if ( item == null)
        {
            throw new ArgumentException("No existe un item con el ID especificado");
        }
        else
        {
            return item;
        }
    }
    
    private void ValidateDuplicateItem(Catalogue catalogue, Item item)
    {
        if (catalogue.Items.Contains(item))
        {
            throw new ArgumentException("El item ya fue agregado a este catalogo");
        }
    }
    
    public void AddItem(Catalogue catalogue, Item item)
    {
        ValidateItemNull(item);
        ValidateDuplicateItem(catalogue, item);
        catalogue.AddItem(item);
    }

    public Item SearchItem(Catalogue catalogue, int id)
    {
        return catalogue.Items.FirstOrDefault(item => item.Id == id);
    }
    
    public void DeleteItem(Catalogue catalogue, int id)
    {
       
        catalogue.DeleteItem(SearchNotNullItem(catalogue, id));
    }

    public List<Item> GetAllItems(Catalogue catalogue)
    {
        return catalogue.Items;
    }
}