using Domain;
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
            List<PairInfoDto> pairInfos =  new List<PairInfoDto>();
            var catalogue = _repository.SearchCatalogue(dto.Title);

            if (catalogue == null)
                throw new NullReferenceException("El catálogo no existe");
            
            foreach (var pi in catalogue.Pairs)
            {
                var pairInfoDto = PairInfoDto.ToDto(pi);
                pairInfos.Add(pairInfoDto);
            }
            
            return pairInfos;
    }
    

    public void ConfirmDuplicate(Catalogue catalogue, Item itemA, Item itemB)
    {
        Cluster clusterItemA = FindCluster(catalogue, itemA);
        Cluster clusterItemB = FindCluster(catalogue, itemB);

        if (clusterItemA == null && clusterItemB == null)
        {
            Cluster newCluster = new Cluster(itemA, itemB);
            catalogue.AddCluster(newCluster);
        }

        else if (clusterItemA != null && clusterItemB == null)
        {
            clusterItemA.AddMember(itemB);
        }

        else if (clusterItemA == null && clusterItemB != null)
        {
            clusterItemB.AddMember(itemA);
        }
        else if (clusterItemA != clusterItemB)
        {
            MergeCluster(catalogue, clusterItemA, clusterItemB);
            catalogue.Clusters.Remove(clusterItemB);
        }
        else
        {
            return;
        }

    }


    private void MergeCluster(Catalogue catalogue, Cluster cluster1, Cluster cluster2)
    {
        catalogue.MergeCluster(cluster1, cluster2);
    }

    private Cluster FindCluster(Catalogue catalogue, Item item)
    {
  
        return catalogue.FindCluster(item);
    }


    public void RemoveItemFromCluster(Catalogue catalogue, Item item)
    {
        catalogue.RemoveItemFromCluster(item);
    }
    
}
