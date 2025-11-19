namespace Repository.Interfaces;
using Domain;

public interface ICatalogueList
{
    void AddCatalogue(Catalogue catalogue);
    Catalogue? SearchCatalogue(string name);
    void DeleteCatalogue(string name);
    List<Catalogue> Catalogues { get; }
    void UpdateCatalogue(Catalogue catalogue);

    void SaveChanges();
}