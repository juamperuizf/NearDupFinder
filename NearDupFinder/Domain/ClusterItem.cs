namespace Domain;

public class ClusterItem
{
        public int ClusterId { get; set; }
        public Cluster Cluster { get; set; }
    
        public int ItemId { get; set; }
        public Item Item { get; set; }
    }