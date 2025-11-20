namespace Repository;
using Repository.Interfaces;
using Domain;

public class CatalogueRepositoryInMemory : ICatalogueRepository
{
    private List<Catalogue> _catalogues;

    public List<Catalogue> GetCatalogues()
    {
        throw new NotImplementedException();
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
            if (_catalogues[index].Title == c.Title)
            {
                throw new ArgumentException("El catalogue ya fue agregado a la lista");
            }

            index++;
        }

        _catalogues.Insert(index, c);

    }

    public Catalogue SearchCatalogue(string title)
    {
        title = title.Trim().ToLower();

        foreach (var c in _catalogues)
        {
            if (c.Title.Trim().ToLower() == title)
                return c;
        }

        return null;
    }


    public void DeleteCatalogue(string title)
    {
        Catalogue catalogue = SearchCatalogue(title);
        if (catalogue == null)
            return;
        _catalogues.Remove(catalogue);
    }

    public CatalogueRepositoryInMemory() { }

    public int GetNextInternalId()
    {
        if (!GetCatalogues().Any() || !GetCatalogues().SelectMany(c => c.Items).Any())
            return 1;
        return GetCatalogues().SelectMany(c => c.Items).Max(i => i.Id) + 1;
    }

    public void UpdateCatalogue(Catalogue catalogue)
    {
        throw new NotImplementedException();
    }

    public void SaveChanges()
    {
    }
}