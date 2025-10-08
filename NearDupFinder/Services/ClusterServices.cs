using Domain;

namespace Services;

public class ClusterServices
{
    public void ConfirmDuplicate(Catalogue catalogue, Item itemA, Item itemB)
    {
        Cluster cluster = new Cluster(itemA, itemB);
        catalogue.AddCluster(cluster);
    }
}