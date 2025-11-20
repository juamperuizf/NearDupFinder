using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository;

public class CatalogueRepository : ICatalogueList
{
    private readonly SqlContext _context;

    public CatalogueRepository(SqlContext context)
    {
        _context = context;
    }

    // =============================================
    // 1) Obtener todos los catálogos con sus items
    // =============================================
    public List<Catalogue> GetAllCatalogues()
    {
        return _context.Catalogues
            .Include(c => c.Items)
            .ToList();
    }

    // =============================================
    // 2) Buscar catálogo por título
    // =============================================
    public Catalogue? SearchCatalogue(string title)
    {
        return _context.Catalogues
            .Include(c => c.Items)
            .FirstOrDefault(c => c.Title.ToLower() == title.ToLower());
    }

    // =============================================
    // 3) Crear catálogo nuevo
    // =============================================
    public void AddCatalogue(Catalogue catalogue)
    {
        _context.Catalogues.Add(catalogue);
        _context.SaveChanges();
    }

    // =============================================
    // 4) Guardar item dentro de catálogo
    // =============================================
    public void AddItemToCatalogue(Catalogue catalogue, Item item)
    {
        // Asociar explícitamente para evitar problemas con EF
        item.CatalogueId = catalogue.Id;
        _context.Items.Add(item);

        _context.SaveChanges();
    }

    // =============================================
    // 5) Obtener siguiente ID interno (en DB)
    // =============================================
    public int GetNextInternalId()
    {
        if (!_context.Items.Any())
            return 1;

        return _context.Items.Max(i => i.Id) + 1;
    }

    // =============================================
    // 6) Actualizar catálogo
    // =============================================
    public void UpdateCatalogue(Catalogue catalogue)
    {
        _context.Catalogues.Update(catalogue);
        _context.SaveChanges();
    }

    // =============================================
    // 7) Eliminar catálogo completo
    // =============================================
    public void DeleteCatalogue(Catalogue catalogue)
    {
        _context.Catalogues.Remove(catalogue);
        _context.SaveChanges();
    }
}
