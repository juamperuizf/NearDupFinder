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
        if (SearchItem(catalogue, id) == null)
        {
            throw new ArgumentException("No existe un item con el ID especificado");
        }
        catalogue.DeleteItem(SearchItem(catalogue, id));
    }
    
}