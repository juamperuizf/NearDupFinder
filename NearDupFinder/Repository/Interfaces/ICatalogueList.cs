
using Domain;

namespace Repository.Interfaces;

public interface ICatalogueList
{
    // Nuevo: usado por ImportAsync
    List<Catalogue> GetAllCatalogues();

    // Nuevo: buscar catálogo por título
    Catalogue? SearchCatalogue(string title);

    // Nuevo: crear catálogo en la base
    void AddCatalogue(Catalogue catalogue);

    // Nuevo: agregar item a un catálogo en DB
    void AddItemToCatalogue(Catalogue catalogue, Item item);

    // Ya existía en CatalogueList, ahora obligatorio en SQL
    int GetNextInternalId();
    
    void UpdateCatalogue(Catalogue catalogue);
    void DeleteCatalogue(Catalogue catalogue);
}
