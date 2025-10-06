namespace Repository;
using Domain;
public class CatalogueList
{
    private List<Catalogue> _catalogues;

    public List<Catalogue> Catalogues 
    { 
        get => _catalogues; 
        private set => _catalogues = value; 
    }

    public void AddCatalogue(Catalogue c)
    {
        
        
        if (c == null)
        {
            throw new ArgumentException("El catalogue no puede ser nulo");
        }
        
        int index = 0;
        while (index < _catalogues.Count) 
        {
            if(_catalogues[index].Title == c.Title) {
                throw new ArgumentException("El catalogue ya fue agregado a la lista");
            }
            index++;
        }
        _catalogues.Insert(index, c);
        
    }
    
    public Catalogue SearchCatalogue(string title)
    {
        int index = 0;
        while (index < _catalogues.Count)
        {
            if (_catalogues[index].Title == title)
            {
                return _catalogues[index];
            }
            index++;
        }

        return null; 
    }
    
    public void DeleteCatalogue(string title)
    {
        int index = 0;
        while ((index < _catalogues.Count)&&(_catalogues[index].Title != title))
        {
            index++;
        }
        
        _catalogues.RemoveAt(index);
        
        /*
        Catalogue catalogue = SearchCatalogue(title); 
        if (catalogue == null)
            throw new ArgumentException("No existe un catalogue con el titulo especificado");

        _catalogues.Remove(catalogue);
        */
    }
    
    public CatalogueList()
    {
        this.Catalogues = new List<Catalogue>();
    }
    
}