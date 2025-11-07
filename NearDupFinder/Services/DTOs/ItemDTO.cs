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
    
    public double Price { get; set; }
    
    public int Stock { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Category { get; set; }
    public string? ImageBase64 { get; set; }
    public int? StockUmbral { get; set; }

    public static ItemDto ToDto(Item? item)
    {
        return new ItemDto
        {
            Id = item.Id, 
            Title = item.Title,
            Description = item.Description,
            CatalogueTitle = item.Catalogue.Title,
            Price = item.Price,
            Stock = item.Stock,
            Brand = item.Brand,
            Model = item.Model,
            Category = item.Category,
            ImageBase64 = item.ImageBase64,
            StockUmbral =  item.StockUmbral
        };
    }

    public Item ToDomain(Catalogue catalogue)
    {
            var item = new Item(
                Title,
                Description,
                catalogue,
                Price,
                Stock,
                Brand,
                Model,
                Category,
                ImageBase64
                //StockUmbral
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