using Domain;

namespace Services;

public class ClusterServices
{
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

    }
           private Cluster FindCluster(Catalogue catalogue, Item item)
           {
               for (int clusterIndex = 0; clusterIndex < catalogue.Clusters.Count; clusterIndex++)
               {
                   Cluster currCluster = catalogue.Clusters[clusterIndex];
                   for (int itemIndex = 0; itemIndex < currCluster.Members.Count; itemIndex++)
                   {
                       Item currItem = currCluster.Members[itemIndex];

                       if (currItem.Id == item.Id)
                       {
                           return currCluster;
                       }
                   }
               }
               
               return null;
           }
}
