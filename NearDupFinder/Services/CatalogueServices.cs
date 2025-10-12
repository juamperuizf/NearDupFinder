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
        if (dto == null)
            throw new NullReferenceException("El catálogo no puede ser nulo");
        
        var catalogue = dto.ToDomain();
        _repository.AddCatalogue(catalogue);
    }
    
    public void EditCatalogue(CatalogueDto dto)
    {
        if (dto == null)
            throw new NullReferenceException("El catálogo no puede ser nulo");

        var existing = _repository.SearchCatalogue(dto.Title);

        if (existing == null)
            throw new ArgumentException("No existe un catálogo con el título especificado");
        
        existing.Description = dto.Description;
    }

    public void DeleteCatalogue(CatalogueDto dto)
    {
        if (dto == null)
            throw new NullReferenceException("El catálogo a eliminar no puede ser nulo");
        _repository.DeleteCatalogue(dto.Title);
    }

    public List<CatalogueDto> GetAllCatalogues()
    {
        List<CatalogueDto> cataloguesDtos = new List<CatalogueDto>();
        foreach (var cat in (_repository.Catalogues))
        {
            var catDto = CatalogueDto.ToDto(cat);
            cataloguesDtos.Add(catDto);
        }
        
        return cataloguesDtos;
    }

    public List<PairInfoDto> GetAllPairInfos(CatalogueDto dto)
    {
            return new List<PairInfoDto>();
    }


}
