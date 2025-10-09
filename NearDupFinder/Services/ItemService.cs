namespace Services;
using Repository.Interfaces; 
using Domain;

public class ItemService
{
    private readonly ICatalogueList _catalogueRepository;

    public ItemService(ICatalogueList catalogueRepository)
    {
        if (catalogueRepository == null)
        {
            throw new ArgumentException("El repositorio no puede ser nulo");
        }
        _catalogueRepository = catalogueRepository;
    }

    
    
}