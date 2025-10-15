using Domain;
using Repository.Interfaces;
using Services.Audit;
using Services.DTOs;

namespace Services;

public class CatalogueServices
{
    private readonly ICatalogueList _repository;
    private readonly DuplicateDetector _detector = new();
    private readonly AuditService _auditService;

    
    public CatalogueServices(ICatalogueList repository, AuditService auditService)
    {
        _repository = repository;
        _auditService = auditService;

    }

    public void CreateCatalogue(CatalogueDto dto)
    {
        if (dto == null)
            throw new NullReferenceException("El catálogo no puede ser nulo");

        var catalogue = dto.ToDomain();
        _repository.AddCatalogue(catalogue);
    }

    public void EditCatalogue(CatalogueDto dto, string oldTitle)
    {
        if (dto == null)
            throw new NullReferenceException("El catálogo no puede ser nulo");

        if (string.IsNullOrWhiteSpace(oldTitle))
            throw new ArgumentException("El título anterior no puede ser nulo o vacío");

        // Decodifica el texto de la URL (por si viene con %20, etc.)
        oldTitle = Uri.UnescapeDataString(oldTitle).Trim();

        // Busca de forma tolerante (sin tocar el repositorio)
        var existing = _repository.Catalogues
            .FirstOrDefault(c =>
                string.Equals(c.Title.Trim(), oldTitle, StringComparison.OrdinalIgnoreCase));

        if (existing == null)
            throw new ArgumentException("No existe un catálogo con el título especificado");

        existing.Title = dto.Title.Trim();
        existing.Description = dto.Description?.Trim() ?? string.Empty;
    }
    public void DeleteCatalogue(CatalogueDto dto)
    {
        if (dto == null)
            throw new NullReferenceException("El catálogo a eliminar no puede ser nulo");
        _repository.DeleteCatalogue(dto.Title);
    }
    public List<CatalogueDto> GetAllCatalogues()
    {
        List<CatalogueDto> cataloguesDtos = new List<CatalogueDto>();
        foreach (var cat in (_repository.Catalogues))
        {
            var catDto = CatalogueDto.ToDto(cat);
            cataloguesDtos.Add(catDto);
        }

        return cataloguesDtos;
    }
    public Catalogue SearchCatalogue(string title)
    {
        return _repository.SearchCatalogue(title);
    }
    
    public Item EditItem(ItemDto dto, string title, string actingUserEmail)
    {
        Catalogue newCatalogue = SearchCatalogue(dto.CatalogueTitle);
        Catalogue oldCatalogue = SearchCatalogue(title);
        Item changedItem = oldCatalogue.EditItem(dto.Id, dto.Title, dto.Description, oldCatalogue, dto.Brand, dto.Model, dto.Category);
        
        if (oldCatalogue.Title != newCatalogue.Title)
        {
            ChangeCatalogue(changedItem, oldCatalogue, newCatalogue);
        }
        _auditService.Log(
            actingUserEmail,
            "Edit Item",
            $"Item '{changedItem.Id}' in catalogue '{changedItem.Catalogue.Title}' has been edited."
        );
        return changedItem;
    }
    public void DeleteItem(int id, string title, string actingUserEmail)
    {
        Catalogue catalogue = SearchCatalogue(title);
        catalogue.DeleteItem(id);
        _auditService.Log(
            actingUserEmail,
            "Delete Item",
            $"Item '{id}' in catalogue '{title}' has been deleted."
        );
        
    }
    public List<Item> GetAllItems(Catalogue catalogue)
    {
        return catalogue.Items;
    }
    public List<ItemDto> GetAllItemDto(string title)
    {
        return ItemDto.GetAllItemDto(GetAllItems(SearchCatalogue(title)));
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

    public List<Item> GetAllGlobalItems()
    {
        var allItems = new List<Item>();
        var catalogues = _repository.Catalogues;

        foreach (var catalogue in catalogues)
        {
            var items = GetAllItems(catalogue); 
            allItems.AddRange(items);
        }

        return allItems;
    }

    public List<ItemDto> GetAllGlobalItemDto()
    {
        return ItemDto.GetAllItemDto(GetAllGlobalItems());
    }
    public PairInfoDto GetPairInfo(CatalogueDto cat, int idA, int idB)
    {
        return GetAllPairInfos(cat).FirstOrDefault(p =>
            (p.IdA == idA && p.IdB == idB) ||
            (p.IdA == idB && p.IdB == idA));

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


        //Falta CleanCode
    public void ConfirmDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto, string actingUserEmail)
    {
        var catalogue = _repository.SearchCatalogue(catalogueDto.Title);

        if (catalogue == null)
        {
            throw new NullReferenceException("El catálogo no existe");
        }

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
        
        _auditService.Log(
            actingUserEmail,
            "Confirmed duplicate",
            $"Confirm duplicate of item '{itemA.Id}' and '{itemB.Id}' in catalogue '{itemA.Catalogue.Title}'."
        );
        
    }

    private void UpdatePairInfoList(Item notCanonical, Catalogue catalogue)
    {
        catalogue.DeleteItemFromPairInfoList(notCanonical);

    }

    //Falta CleanCode
    public void DiscardDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto, string actingUserEmail)
    {
        var catalogue = _repository.SearchCatalogue(catalogueDto.Title);

        if (catalogue == null)
            throw new NullReferenceException("El catálogo no existe");

        var pair = catalogue.Pairs.Find(p =>
            (p.IdA == pairDto.IdA && p.IdB == pairDto.IdB) ||
            (p.IdA == pairDto.IdB && p.IdB == pairDto.IdA));

        if (pair == null)
            throw new ArgumentException("El par no existe en el catálogo.");

        _auditService.Log(
            actingUserEmail,
            "Discarded duplicate",
            $"Discarded duplicate of item '{pair.IdA}' and '{pair.IdB}' in catalogue '{catalogue.Title}'."
        );
        
        catalogue.DeletePairInfo(pair);
    }

    public Item CreateItem(ItemDto dto, string actingUserEmail)
    {
        ;
        Catalogue catalogue = SearchCatalogue(dto.CatalogueTitle);
        DateTimeOffset startDet = DateTimeOffset.UtcNow;
        Item result = catalogue.CreateItem(dto.Title, dto.Description, catalogue, dto.Brand, dto.Model, dto.Category);
        _auditService.Log(
            actingUserEmail,
            "Create Item",
            $"Item '{result.Id}' added to catalogue '{result.Catalogue.Title}'."
        );
        if (catalogue.Dets.Count > 0)
        {
            foreach (var d in catalogue.Dets)
            {
                _auditService.Log(
                    actingUserEmail,
                    "Duplicate detected",
                    $"Duplicate detection of item '{d.Item1}' with item '{d.Item2}' in catalogue '{result.Catalogue.Title}' duration '{d.End - startDet}'."
                );
            }
            catalogue.Dets.Clear();
        }
        
        return result;
    }

    public List<ClusterDto> GetAllClusterDto(string title)
    {
        Catalogue catalogue = SearchCatalogue(title);
        List<Cluster> clusters = catalogue.Clusters;
        return ClusterDto.GetAllClusterDto(clusters);
    }

    public void FusionCanonical(ItemDto canonicalDto, string catalogueTitle, string actingUserEmail)
    {
        Catalogue catalogue = SearchCatalogue(catalogueTitle);
        Cluster cluster = catalogue.FindCluster(catalogue.SearchItem(canonicalDto.Id));
        cluster.UpdateCanonicalAttributes();
        var detalles = new List<string>();

        if (cluster.Det.ChangeBrand)
        {
            detalles.Add($"Brand='{cluster.Det.Brand}'");
        }
        if (cluster.Det.ChangeModel)
        {
            detalles.Add($"Model='{cluster.Det.Model}'");
        }
        if (cluster.Det.ChangeCategory)
        {
            detalles.Add($"Category='{cluster.Det.Category}'");
        }

        string detallesTexto = detalles.Count > 0 
            ? string.Join(", ", detalles) 
            : "No hubo cambios en atributos";

        _auditService.Log(
            actingUserEmail,
            "Fusion members to canonical",
            $"Fusioned members to canonical '{canonicalDto.Id}' updating if a field was empty to the longest present in the members: '{detallesTexto}'."
        );
    }

    public string ItemDtoState(int id, string catalogueTitle)
    {
        Catalogue catalogue = SearchCatalogue(catalogueTitle);
        return catalogue.ItemState(id);
    }

}
