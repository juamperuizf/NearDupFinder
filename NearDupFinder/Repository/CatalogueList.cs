namespace Repository;
using Domain;
public class CatalogueList
{
    private List<Catalogue> _catalogues;

    public List<Catalogue> Catalogues
    {
        get { return _catalogues; }
        set { _catalogues = value; }
    }
    
    public CatalogueList()
    {
        this.Catalogues = new List<Catalogue>();
    }
    
}