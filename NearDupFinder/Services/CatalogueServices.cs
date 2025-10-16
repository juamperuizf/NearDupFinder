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
        ValidateNotNull(dto, "El catálogo no puede ser nulo");

        var existingCatalogue = FindCatalogue(oldTitle);
        if (existingCatalogue == null)
            throw new NullReferenceException("No existe un catálogo con el título especificado");

        existingCatalogue.Title = dto.Title;
        existingCatalogue.Description = dto.Description;
    }

    public void DeleteCatalogue(CatalogueDto dto)
    {
        ValidateNotNull(dto, "El catálogo a eliminar no puede ser nulo");

        var existingCatalogue = FindCatalogue(dto.Title);
        if (existingCatalogue == null)
            throw new ArgumentException("No existe un catalogue con el titulo especificado");

        _repository.DeleteCatalogue(dto.Title);
    }

    public List<CatalogueDto> GetAllCatalogues()
    {
        return _repository.Catalogues
            .Select(CatalogueDto.ToDto)
            .ToList();
    }

    public CatalogueDto? SearchCatalogueDto(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título no puede ser vacío");

        var catalogue = FindCatalogue(title);
        return catalogue == null ? null : CatalogueDto.ToDto(catalogue);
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
                Normalize(c.Description).Contains(normalizedSearch))
            .ToList();
    }


    
    public Item CreateItem(ItemDto dto)
    {
        var catalogue = FindCatalogue(dto.CatalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        return catalogue.CreateItem(dto.Title, dto.Description, catalogue,
            dto.Brand, dto.Model, dto.Category);
    }

    public Item EditItem(ItemDto dto, string catalogueTitle)
    {
        var catalogue = FindCatalogue(catalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        var updatedItem = catalogue.EditItem(dto.Id, dto.Title, dto.Description,
            catalogue, dto.Brand, dto.Model, dto.Category);

        return updatedItem;
    }

    public void DeleteItem(int id, string catalogueTitle)
    {
        var catalogue = FindCatalogue(catalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        catalogue.DeleteItem(id);
    }

    public List<ItemDto> GetItemsFromCatalogue(string catalogueTitle)
    {
        var catalogue = FindCatalogue(catalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        return ItemDto.GetAllItemDto(catalogue.Items);
    }

    public List<ItemDto> GetAllItemsFromAllCatalogues()
    {
        var allItems = _repository.Catalogues.SelectMany(c => c.Items).ToList();
        return ItemDto.GetAllItemDto(allItems);
    }

    public List<ItemDto> FilterItems(string searchText, string category)
    {
        if (string.IsNullOrWhiteSpace(searchText) && string.IsNullOrWhiteSpace(category))
            return GetAllItemsFromAllCatalogues();

        var normalizedSearch = Normalize(searchText);

        return GetAllItemsFromAllCatalogues()
            .Where(i =>
                (string.IsNullOrWhiteSpace(category) || i.Category == category) &&
                (string.IsNullOrWhiteSpace(normalizedSearch) ||
                 Normalize(i.Title).Contains(normalizedSearch) ||
                 Normalize(i.Description).Contains(normalizedSearch)))
            .ToList();
    }

    public ItemDto SearchItem(int id)
    {
        return ItemDto.ToDto(_repository
            .Catalogues
            .SelectMany(c => c.Items)
            .FirstOrDefault(item => item.Id == id));
    }
    public void ChangeCatalogue(Item item, Catalogue oldCatalogue, Catalogue newCatalogue)
    {
        oldCatalogue.DeleteItem(item.Id);
        newCatalogue.CreateItem(item.Title,item.Description,newCatalogue, item.Brand,item.Model,item.Category);
        item.Catalogue = newCatalogue;
    }
    public void RemoveItemFromCluster(Catalogue catalogue, Item item)
    {
        catalogue.RemoveItemFromCluster(item);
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
    public void ConfirmDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto)
    {
        var catalogue = _repository.SearchCatalogue(catalogueDto.Title);

        ValidateNotNull(catalogue,"El catálogo no existe");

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
    
    
    public List<ClusterDto> GetAllClusterDto(string title)
    {
        Catalogue catalogue = FindCatalogue(title);
        List<Cluster> clusters = catalogue.Clusters;
        return ClusterDto.GetAllClusterDto(clusters);
    }
    public void FusionCanonical(ItemDto canonicalDto, string catalogueTitle)
    {
        Catalogue catalogue = FindCatalogue(catalogueTitle);
        Cluster cluster = catalogue.FindCluster(catalogue.SearchItem(canonicalDto.Id));
        cluster.UpdateCanonicalAttributes();
    }
    public string ItemDtoState(int id, string catalogueTitle)
    {
        Catalogue catalogue = FindCatalogue(catalogueTitle);
        return catalogue.ItemState(id);
    }
    
    
    private Catalogue FindCatalogue(string title)
    {
        return _repository.SearchCatalogue(title);
    }
    private void UpdatePairInfoList(Item notCanonical, Catalogue catalogue)
    {
        catalogue.DeleteItemFromPairInfoList(notCanonical);
    }
    private static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.ToLowerInvariant();
        text = text.Normalize(System.Text.NormalizationForm.FormD);

        var chars = text.Where(c =>
            System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
            != System.Globalization.UnicodeCategory.NonSpacingMark);

        return new string(chars.ToArray());
    }
    private static void ValidateNotNull(object? obj, string message)
    {
        if (obj is null)
            throw new NullReferenceException(message);
    }


}
