namespace Repository.Interfaces;
using Domain;

public interface ICatalogueRepository
{
    void AddCatalogue(Catalogue catalogue);
    Catalogue? SearchCatalogue(string name);
    void DeleteCatalogue(string name);
    List<Catalogue> GetCatalogues();
    void UpdateCatalogue(Catalogue catalogue);

    void SaveChanges();
}