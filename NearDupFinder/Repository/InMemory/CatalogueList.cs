namespace Repository;
using Repository.Interfaces;
using Domain;
public class CatalogueList : ICatalogueList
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
        Catalogue catalogue = SearchCatalogue(title); 
        if (catalogue == null)
            throw new ArgumentException("No existe un catalogue con el titulo especificado");

        _catalogues.Remove(catalogue);
    }
    
    public CatalogueList()
    {
        this.Catalogues = new List<Catalogue>();
        Catalogue c = new Catalogue("title", "description");
        Catalogue c2 = new Catalogue("title2", "description2");
        var item1 = new Item("Title1", "Description1", c, "BrandX1", "ModelY1", "CategoryZ1");
        var item2 = new Item("Title2", "Description2", c, "BrandX2", "ModelY2", "CategoryZ2");
        var item3 = new Item("Title3", "Description3", c2, "BrandX3", "ModelY3", "CategoryZ3");
        var item4 = new Item("Title4", "Description4 Canonic", c);
        
        c.Items.Add(item1);
        c.Items.Add(item2);
        c2.Items.Add(item3);
        c.Items.Add(item4);

        this.Catalogues.Add(c);
        this.Catalogues.Add(c2);
        Cluster cluster = new Cluster(item4, item2);
        c.AddCluster(cluster);
    }
    
    public int GetNextInternalId()
    {
        if (!Catalogues.Any() || !Catalogues.SelectMany(c => c.Items).Any())
            return 1;
        return Catalogues.SelectMany(c => c.Items).Max(i => i.Id) + 1;
    }
    

    }