using Repository.Interfaces;
using Services.DTOs;

namespace Services;

public class CatalogueServices
{
    private readonly ICatalogueList _repository;

    public CatalogueServices(ICatalogueList repository)
    {
        _repository = repository;
    }

    public void CreateCatalogue(CatalogueDto dto)
    {
        var catalogue = dto.ToDomain();
        _repository.AddCatalogue(catalogue);
    }

}
