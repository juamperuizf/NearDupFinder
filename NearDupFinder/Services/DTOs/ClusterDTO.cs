using Domain;
 
 namespace Services.DTOs;
 
 public class ClusterDto
 {
     public ItemDto Canonical { get; set; } = null!;
     public List<ItemDto> Items { get; set; } = new();
 
     public static ClusterDto ToDto(Cluster cluster)
     {
         return new ClusterDto
         {
             Canonical = ItemDto.ToDto(cluster.Canonical),
             Items = cluster.Members.Select(ItemDto.ToDto).ToList()
         };
     }
 }