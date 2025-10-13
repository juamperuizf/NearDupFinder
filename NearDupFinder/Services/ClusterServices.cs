using Domain;
using Services;
using Services.DTOs;
using Repository.Interfaces;
namespace Services;

public class ClusterServices
{
    private readonly ICatalogueList _repo;

    public void ConfirmDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto)
    {
        var catalogue = _repo.SearchCatalogue(catalogueDto.Title);
        var itemA = catalogue.Items.FirstOrDefault(i => i.Id == pairDto.IdA);
        var itemB = catalogue.Items.FirstOrDefault(i => i.Id == pairDto.IdB);

        if (itemA == null || itemB == null)
            throw new ArgumentException("No se encontraron los ítems dentro del catálogo.");

        ConfirmDuplicateInternal(catalogue, itemA, itemB);
    }

    public void ConfirmDuplicateInternal(Catalogue catalogue, Item itemA, Item itemB)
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

    public void RemoveDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto)
    {
        var catalogue = catalogueDto.ToDomain();
        var itemA = catalogue.Items.FirstOrDefault(i => i.Id == pairDto.IdA);
        var itemB = catalogue.Items.FirstOrDefault(i => i.Id == pairDto.IdB);

        if (itemA == null || itemB == null)
            throw new ArgumentException("No se encontraron los ítems dentro del catálogo.");

        RemoveItemFromCluster(catalogue, itemA);
        RemoveItemFromCluster(catalogue, itemB);
    }

   public void RemoveItemFromCluster(Catalogue catalogue, Item item)
   {
      catalogue.RemoveItemFromCluster(item);
    }
}
