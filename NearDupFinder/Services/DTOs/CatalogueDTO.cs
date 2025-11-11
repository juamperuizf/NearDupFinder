using System.ComponentModel.DataAnnotations;
using Domain;

namespace Services.DTOs;

public class CatalogueDto
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = "";
    
    public List<ClusterDto> Clusters { get; set; } = new();
    
    public List<ItemDto> Item { get; set; } = new();
    
    public List<PairInfoDto> Pairs { get; set; } = new();

    public static CatalogueDto ToDto(Catalogue catalogue)
    {
        return new CatalogueDto
        {
            Title = catalogue.Title,
            Description = catalogue.Description,
            Clusters = catalogue.Clusters.Select(ClusterDto.ToDto).ToList(),
            Item = catalogue.Items.Select(ItemDto.ToDto).ToList(),
            Pairs = catalogue.Pairs.Select(PairInfoDto.ToDto).ToList()
        };
    }
    
    public Catalogue ToDomain()
    {
        var catalogue = new Catalogue(
            Title,
            Description
        );

        return catalogue;
    }
    
}
