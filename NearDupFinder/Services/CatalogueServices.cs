using Domain;
using Repository.Interfaces;
using Services.DTOs;

namespace Services;

public class CatalogueServices
{
    private readonly ICatalogueList _repository;
    public CatalogueServices(ICatalogueList repository)
    {
        _repository = repository;
    }

    
    
    public void CreateCatalogue(CatalogueDto dto)
    {
        ValidateNotNull(dto, "El catálogo no puede ser nulo");
        var catalogue = dto.ToDomain();
        _repository.AddCatalogue(catalogue);
    }
    
    public void EditCatalogue(CatalogueDto dto, string oldTitle)
    {
        ValidateNotNull(dto , "El catálogo no puede ser nulo");

        var catalogue = _repository.SearchCatalogue(oldTitle);
        ValidateCatalogueNotNull(catalogue,"No existe un catálogo con el título especificado" );

        catalogue.Title = dto.Title;
        catalogue.Description = dto.Description;
    }
    
    public void DeleteCatalogue(CatalogueDto dto)
    {
        ValidateNotNull(dto,"El catálogo a eliminar no puede ser nulo");
        _repository.DeleteCatalogue(dto.Title);
    }
    
    public List<CatalogueDto> GetAllCatalogues()
    {
        return _repository.Catalogues
            .Select(CatalogueDto.ToDto)
            .ToList();
    }

    
    
    public Item CreateItem(ItemDto dto)
    {
        Catalogue catalogue = SearchCatalogue(dto.CatalogueTitle);
        return catalogue.CreateItem(dto.Title, dto.Description, catalogue, dto.Brand, dto.Model, dto.Category);
    }
    
    public Item EditItem(ItemDto dto, string title)
    {
        Catalogue newCatalogue = SearchCatalogue(dto.CatalogueTitle);
        Catalogue oldCatalogue = SearchCatalogue(title);
        Item changedItem = oldCatalogue.EditItem(dto.Id, dto.Title, dto.Description, oldCatalogue, dto.Brand, dto.Model, dto.Category);
        
        if (oldCatalogue.Title != newCatalogue.Title)
        {
            ChangeCatalogue(changedItem, oldCatalogue, newCatalogue);
        }

        return changedItem;
    }
    
    public void DeleteItem(int id, string title)
    {
        Catalogue catalogue = SearchCatalogue(title);
        catalogue.DeleteItem(id);
    }
    
    public CatalogueDto? SearchCatalogueDto(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título no puede ser vacío");

        var catalogue = _repository.SearchCatalogue(title);
        if (catalogue == null)
            return null;

        return CatalogueDto.ToDto(catalogue);
    }
    public List<CatalogueDto> FilterCatalogues(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return GetAllCatalogues();

        string normalizedSearch = Normalize(searchText);

        return _repository.Catalogues
            .Select(CatalogueDto.ToDto)
            .Where(c =>
                Normalize(c.Title).Contains(normalizedSearch) ||
                Normalize(c.Description).Contains(normalizedSearch)
            )
            .ToList();
    }



    
    public List<ItemDto> GetItemsFromCatalogue(string catalogueTitle)
    {
        var catalogue = SearchCatalogue(catalogueTitle);
        return ItemDto.GetAllItemDto(catalogue.Items);
    }
    
    public List<ItemDto> GetAllItemsFromAllCatalogues()
    {
        var allItems = _repository.Catalogues
            .SelectMany(c => c.Items).ToList();

        return ItemDto.GetAllItemDto(allItems);
    }
    
    

    
    public void RemoveItemFromCluster(Catalogue catalogue, Item item)
    {
        catalogue.RemoveItemFromCluster(item);
    }
    
    public void ChangeCatalogue(Item item, Catalogue oldCatalogue, Catalogue newCatalogue)
    {
        oldCatalogue.DeleteItem(item.Id);
        newCatalogue.CreateItem(item.Title,item.Description,newCatalogue, item.Brand,item.Model,item.Category);
        item.Catalogue = newCatalogue;
    }
    
    public ItemDto SearchItem(int id)
    {
        return ItemDto.ToDto(_repository
            .Catalogues
            .SelectMany(c => c.Items)
            .FirstOrDefault(item => item.Id == id));
    }
    public List<ItemDto> FilterItems(string searchText, string category)
    {
        if (string.IsNullOrWhiteSpace(searchText) && string.IsNullOrWhiteSpace(category))
            return GetAllItemsFromAllCatalogues();

        var allItems = GetAllItemsFromAllCatalogues();
        string normalizedSearch = Normalize(searchText);

        return allItems
            .Where(i =>
                (string.IsNullOrWhiteSpace(category) || i.Category == category) &&
                (string.IsNullOrWhiteSpace(normalizedSearch) ||
                 Normalize(i.Title).Contains(normalizedSearch) ||
                 Normalize(i.Description).Contains(normalizedSearch))
            )
            .ToList();
    }

    
    
    public List<PairInfoDto> GetAllPairInfos(CatalogueDto dto)
    {
        List<PairInfoDto> pairInfos = new List<PairInfoDto>();
        var catalogue = _repository.SearchCatalogue(dto.Title);

        if (catalogue == null)
            throw new NullReferenceException("El catálogo no existe");

        foreach (var pi in catalogue.Pairs)
        {
            var pairInfoDto = PairInfoDto.ToDto(pi);
            pairInfos.Add(pairInfoDto);
        }

        return pairInfos;
    }
    
    public PairInfoDto GetPairInfo(CatalogueDto cat, int idA, int idB)
    {
        return GetAllPairInfos(cat).FirstOrDefault(p =>
            (p.IdA == idA && p.IdB == idB) ||
            (p.IdA == idB && p.IdB == idA));

    }
    
    //Falta CleanCode
    public void ConfirmDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto)
    {
        var catalogue = _repository.SearchCatalogue(catalogueDto.Title);

        ValidateCatalogueNotNull(catalogue,"El catálogo no existe");

        var itemA = catalogue.Items.FirstOrDefault(i => i.Id == pairDto.IdA);
        var itemB = catalogue.Items.FirstOrDefault(i => i.Id == pairDto.IdB);

        if (itemA == null || itemB == null)
        {
            throw new ArgumentException("No se encontraron los ítems dentro del catálogo.");
        }

        var clusterItemA = catalogue.FindCluster(itemA);
        var clusterItemB = catalogue.FindCluster(itemB);

        if (clusterItemA == null && clusterItemB == null)
        {
            var newCluster = new Cluster(itemA, itemB);
            catalogue.AddCluster(newCluster);
            UpdatePairInfoList(newCluster.Canonical, catalogue);
        }
        else if (clusterItemA != null && clusterItemB == null)
        {
            clusterItemA.AddMember(itemB);
            UpdatePairInfoList(itemB, catalogue);
        }
        else if (clusterItemA == null && clusterItemB != null)
        {
            clusterItemB.AddMember(itemA);
            UpdatePairInfoList(itemA, catalogue);
        }
        else if (clusterItemA != clusterItemB)
        {
            catalogue.MergeCluster(clusterItemA, clusterItemB);
            catalogue.Clusters.Remove(clusterItemB);
        }
    }
    
    //Falta CleanCode
    public void DiscardDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto)
    {
        var catalogue = _repository.SearchCatalogue(catalogueDto.Title);

        if (catalogue == null)
            throw new NullReferenceException("El catálogo no existe");

        var pair = catalogue.Pairs.Find(p =>
            (p.IdA == pairDto.IdA && p.IdB == pairDto.IdB) ||
            (p.IdA == pairDto.IdB && p.IdB == pairDto.IdA));

        if (pair == null)
            throw new ArgumentException("El par no existe en el catálogo.");

        catalogue.DeletePairInfo(pair);
    }
    
    
    private void UpdatePairInfoList(Item notCanonical, Catalogue catalogue)
    {
        catalogue.DeleteItemFromPairInfoList(notCanonical);

    }
    
    
    
    
    public List<ClusterDto> GetAllClusterDto(string title)
    {
        Catalogue catalogue = SearchCatalogue(title);
        List<Cluster> clusters = catalogue.Clusters;
        return ClusterDto.GetAllClusterDto(clusters);
    }
    
    public void FusionCanonical(ItemDto canonicalDto, string catalogueTitle)
    {
        Catalogue catalogue = SearchCatalogue(catalogueTitle);
        Cluster cluster = catalogue.FindCluster(catalogue.SearchItem(canonicalDto.Id));
        cluster.UpdateCanonicalAttributes();
    }
    
    public string ItemDtoState(int id, string catalogueTitle)
    {
        Catalogue catalogue = SearchCatalogue(catalogueTitle);
        return catalogue.ItemState(id);
    }
    
    
    
    
    private Catalogue SearchCatalogue(string title)
    {
        return _repository.SearchCatalogue(title);
    }
    private static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.ToLowerInvariant();
        text = text.Normalize(System.Text.NormalizationForm.FormD);
        var chars = text.Where(c =>
            System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) !=
            System.Globalization.UnicodeCategory.NonSpacingMark);
        return new string(chars.ToArray());
    }
    private static void ValidateNotNull(CatalogueDto dto, string message)
    {
        if (dto == null)
            throw new NullReferenceException(message);
    }
    private static void ValidateNotEmpty(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(message);
    }
    private static void ValidateCatalogueNotNull(Catalogue catalogue,string message)
    {
        if (catalogue == null)
        {
            throw new NullReferenceException(message);
        }
    }

}
