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
        
        int index = 0;
        while (index < catalogue.Items.Count)
        {
            if (catalogue.Items[index].Id == id)
            {
                return catalogue.Items[index];
            }
            index++;
        }

        return null; 
    }
    
    
}