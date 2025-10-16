using System.ComponentModel.DataAnnotations;
using Domain;
namespace Services.DTOs;

public class ItemDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio")]
    public string Title { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria")]
    public string Description { get; set; }

    [Required(ErrorMessage = "El catálogo es obligatorio")]
    public string CatalogueTitle { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Category { get; set; }

    public static ItemDto ToDto(Item? item)
    {
        return new ItemDto
        {
            Id = item.Id, 
            Title = item.Title,
            Description = item.Description,
            CatalogueTitle = item.Catalogue.Title,
            Brand = item.Brand,
            Model = item.Model,
            Category = item.Category
        };
    }

    public Item ToDomain(Catalogue catalogue)
    {
            var item = new Item(
                Title,
                Description,
                catalogue,
                Brand,
                Model,
                Category
            );

            if (Id != 0)
            {
                item.Id = Id;
            }

            return item;
    }
    public static List<ItemDto> GetAllItemDto(List<Item> items)
    {
        return items.Select(i => ToDto(i)).ToList();
    }
    
}