namespace Services;
using Repository.Interfaces; 
using Domain;

public class ItemService
{
    private readonly ICatalogueList _catalogueRepository;

    public ItemService(ICatalogueList catalogueRepository)
    {
        _catalogueRepository = catalogueRepository;
    }

    
    
}