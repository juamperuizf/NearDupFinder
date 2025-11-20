using System.ComponentModel.DataAnnotations;
using Domain;
namespace Services.DTOs;

public class ItemDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; }
    
    [Required(ErrorMessage = "You must select a catalogue.")]
    public string CatalogueTitle { get; set; }
    
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public double Price { get; set; }
    
    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    public int Stock { get; set; }
    
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Category { get; set; }
    public string? ImageBase64 { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "Stock umbral must be 0 or greater.")]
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
                ImageBase64,
                StockUmbral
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