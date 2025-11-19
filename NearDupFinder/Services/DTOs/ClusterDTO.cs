using System.ComponentModel.DataAnnotations;
using Domain;
 
 namespace Services.DTOs;
 
 public class ClusterDto
 {
     public ItemDto Canonical { get; set; } = null!;
     public List<ItemDto> Items { get; set; } = new();
     
     public int Stock { get; set; }

     public static ClusterDto ToDto(Cluster cluster)
     {
         return new ClusterDto
         {
             Canonical = ItemDto.ToDto(cluster.Canonical),
             Items = cluster.Members.Select(ItemDto.ToDto).ToList(),
             Stock = cluster.Stock
         };
     }
     public static List<ClusterDto> GetAllClusterDto(List<Cluster> clusters)
     {
         return clusters.Select(c => ToDto(c)).ToList();
     }
     
 }