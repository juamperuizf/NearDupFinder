using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.SqlRepository;

public class CatalogueRepository : ICatalogueList
{
    private SqlContext _context;
    
    public CatalogueRepository(SqlContext context)
    {
        _context = context;
    }

    public List<Catalogue> Catalogues => _context.Catalogues
        .Include(c => c.Items) 
        .Include(c => c.Clusters) 
        .Include(c => c.Pairs) 
        .ToList();
    public void AddCatalogue(Catalogue c)
    {
        if (c == null) throw new ArgumentException("El catalogue no puede ser nulo");
        if (_context.Catalogues.Any(cat => cat.Title == c.Title))
            throw new ArgumentException("El catalogue ya fue agregado a la lista");
        
        _context.Catalogues.Add(c);
        _context.SaveChanges();
    }
    
    public Catalogue SearchCatalogue(string title)
    {
        return _context.Catalogues
            .Include(c => c.Items)     
            .Include(c => c.Clusters)   
            .Include(c => c.Pairs)     
            .FirstOrDefault(c => c.Title == title);
    }

    public void DeleteCatalogue(string title)
    {
        var catalogue = SearchCatalogue(title);
        if (catalogue == null)
            throw new ArgumentException("No existe un catalogue con el titulo especificado");
        
        _context.Catalogues.Remove(catalogue);
        _context.SaveChanges();
    }
    
    public void UpdateCatalogue(Catalogue c)
    {
        if (c == null) throw new ArgumentException("El catalogue no puede ser nulo");
        _context.Catalogues.Update(c); 
        _context.SaveChanges();
    }
}

