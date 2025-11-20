using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.SqlRepository;

public class CatalogueRepository : ICatalogueRepository
{
    private SqlContext _context;
    
    public CatalogueRepository(SqlContext context)
    {
        _context = context;
    }

    public List<Catalogue> GetCatalogues()
    {
        return _context.Catalogues
            .AsSplitQuery()
            .Include(c => c.Items) 
            .Include(c => c.Clusters) 
            .Include(c => c.Pairs) 
            .ToList();
    }
    public void AddCatalogue(Catalogue c)
    {
        if (c == null) throw new ArgumentException("Catalogue cant be null.");
        if (_context.Catalogues.Any(cat => cat.Title == c.Title))
            throw new ArgumentException("Catalogue already exists in the database.");
        
        _context.Catalogues.Add(c);
        _context.SaveChanges();
    }
    
    public Catalogue? SearchCatalogue(string title)
    {
        return _context.Catalogues
            .AsSplitQuery()
            .Include(c => c.Items)
            .Include(c => c.Clusters)
            .ThenInclude(cl => cl.ClusterItems)
            .ThenInclude(ci => ci.Item)
            .Include(c => c.Pairs)
            .FirstOrDefault(c => c.Title == title);
    }

    public void DeleteCatalogue(string title)
    {
        var catalogue = SearchCatalogue(title);
        if (catalogue == null)
            throw new ArgumentException("No catalogue exists with that title.");
        
        _context.Catalogues.Remove(catalogue);
        _context.SaveChanges();
        _context.ChangeTracker.Clear();
    }
    
    public void UpdateCatalogue(Catalogue c)
    {
        if (c == null) throw new ArgumentException("Catalogue cant be null.");
        _context.SaveChanges();

    }
    
    public void SaveChanges() => _context.SaveChanges();
    
}

