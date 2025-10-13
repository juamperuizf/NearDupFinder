namespace Services;
using Repository.Interfaces; 
using Services.DTOs;
using Domain;

public class ItemService
{
    private readonly CatalogueServices _catalogueService;
        
    
    public ItemService(ICatalogueList repository,  CatalogueServices catalogueService)
    {
        _catalogueService = catalogueService;
    }
    
    
}