using Domain;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Repository.Interfaces;
using Services.Audit;
using Services.DTOs;

namespace Services;

public class CatalogueServices
{
    private readonly ICatalogueList _repository;
    private readonly AuditService _auditService;
    private readonly IUserList _userRepository;

    public CatalogueServices(ICatalogueList repository, IUserList userRepository, AuditService auditService)
    {
        _repository = repository;
        _userRepository = userRepository;
        _auditService = auditService;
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

        var existingCatalogue = GetCatalogueByTitle(oldTitle)
            ?? throw new NullReferenceException("No existe un catálogo con el título especificado");

        existingCatalogue.Title = dto.Title;
        existingCatalogue.Description = dto.Description;
        _repository.UpdateCatalogue(existingCatalogue);
    }

    public void DeleteCatalogue(CatalogueDto dto)
    {
        ValidateNotNull(dto, "El catálogo a eliminar no puede ser nulo");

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

        var catalogue = GetCatalogueByTitle(title);
        return catalogue == null ? null : CatalogueDto.ToDto(catalogue);
    }

    public List<CatalogueDto> FilterCatalogues(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return GetAllCatalogues();

        var normalizedSearch = Normalize(searchText);

        return _repository.Catalogues
            .Select(CatalogueDto.ToDto)
            .Where(c =>
                Normalize(c.Title).Contains(normalizedSearch) ||
                Normalize(c.Description).Contains(normalizedSearch))
            .ToList();
    }


    
    public Item CreateItem(ItemDto dto, string actingUserEmail)
    {
        var catalogue = GetCatalogueByTitle(dto.CatalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        var creator = _userRepository.Users.FirstOrDefault(u => u.Email == actingUserEmail);
        
        DateTimeOffset startDet = DateTimeOffset.UtcNow;
        Item result = catalogue.CreateItem(dto.Title, dto.Description, catalogue, dto.Price, dto.Stock,
            dto.Brand, dto.Model, dto.Category, dto.ImageBase64);
        _repository.UpdateCatalogue(catalogue);
        catalogue.DetectPossibleDuplicates(result);
        _repository.UpdateCatalogue(catalogue);
        
        _auditService.Log(
            actingUserEmail,
            "Create Item",
            $"Item '{result.Id}' added to catalogue '{result.Catalogue.Title}'."
        );
        if (catalogue.Entrys.Count > 0)
        {
            foreach (var e in catalogue.Entrys)
            {
                _auditService.Log(
                    actingUserEmail,
                    "Duplicate detected",
                    $"{e.Details} Duration '{e.End - startDet}'."
                );
            }
            catalogue.Entrys.Clear();
        }
        
        result.CreatedBy = creator;
        
        return result;
    }

    public Item EditItem(ItemDto dto, string catalogueTitle, string actingUserEmail)
    {
        var catalogue = GetCatalogueByTitle(catalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        var updatedItem = catalogue.EditItem(dto.Id, dto.Title, dto.Description,
            catalogue, dto.Price, dto.Stock, dto.Brand, dto.Model, dto.Category, dto.ImageBase64);

        _auditService.Log(
            actingUserEmail,
            "Edit Item",
            $"Item '{updatedItem.Id}' in catalogue '{updatedItem.Catalogue.Title}' has been edited."
        );
        
        _repository.UpdateCatalogue(catalogue);
        return updatedItem;
    }

    public void DeleteItem(int id, string catalogueTitle, string actingUserEmail)
    {
        var catalogue = GetCatalogueByTitle(catalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        catalogue.DeleteItem(id);
        _auditService.Log(
            actingUserEmail,
            "Delete Item",
            $"Item '{id}' in catalogue '{catalogueTitle}' has been deleted."
        );
        
        _repository.UpdateCatalogue(catalogue);
    }

    public List<ItemDto> GetItemsFromCatalogue(string catalogueTitle)
    {
        var catalogue = GetCatalogueByTitle(catalogueTitle)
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


    public List<PairInfoDto> GetAllPairInfos(CatalogueDto dto)
    {
        ValidateNotNull(dto, "El catálogo no puede ser nulo");

        var catalogue = GetCatalogueByTitle(dto.Title)
                        ?? throw new NullReferenceException("El catálogo no existe");

        return catalogue.Pairs
            .Select(PairInfoDto.ToDto)
            .ToList();
    }
    
    public PairInfoDto? GetPairInfo(CatalogueDto catDto, int idA, int idB)
    {
        ValidateNotNull(catDto, "El catálogo no puede ser nulo");

        return GetAllPairInfos(catDto)
            .FirstOrDefault(p =>
                (p.IdA == idA && p.IdB == idB) ||
                (p.IdA == idB && p.IdB == idA));
    }
    
    public void ConfirmDuplicate(CatalogueDto catDto, PairInfoDto pairDto, string actingUserEmail)
    {
        ValidateNotNull(catDto, "El catálogo no puede ser nulo");

        var catalogue = _repository.SearchCatalogue(catDto.Title)
                        ?? throw new NullReferenceException("El catálogo no existe");

        catalogue.ConfirmDuplicate(pairDto.IdA, pairDto.IdB);
        
        _auditService.Log(
            actingUserEmail,
            "Confirmed duplicate",
            $"Confirm duplicate of item '{pairDto.IdA}' and '{pairDto.IdB}' in catalogue '{catalogue.Title}'."
        );
        _repository.UpdateCatalogue(catalogue);
    }



    public void DiscardDuplicate(CatalogueDto catalogueDto, PairInfoDto pairDto, string actingUserEmail)
    {
        ValidateNotNull(catalogueDto, "El catálogo no puede ser nulo");

        var catalogue = _repository.SearchCatalogue(catalogueDto.Title)
            ?? throw new NullReferenceException("El catálogo no existe");

        var pair = FindPairInfo(pairDto, catalogue)
            ?? throw new ArgumentException("El par no existe en el catálogo.");
        
        catalogue.DeletePairInfo(pair);
        
        _auditService.Log(
            actingUserEmail,
            "Discarded duplicate",
            $"Discarded duplicate of item '{pair.IdA}' and '{pair.IdB}' in catalogue '{catalogue.Title}'."
        );
        _repository.UpdateCatalogue(catalogue);

    }
    

    public List<ClusterDto> GetAllClusterDto(string title)
    {
        Catalogue catalogue = GetCatalogueByTitle(title);
        List<Cluster> clusters = catalogue.Clusters;
        return ClusterDto.GetAllClusterDto(clusters);
    }
    public void FusionCanonical(ItemDto canonicalDto, string catalogueTitle, string actingUserEmail)
    {
        Catalogue catalogue = GetCatalogueByTitle(catalogueTitle);
        Cluster? cluster = catalogue.FindCluster(catalogue.SearchItem(canonicalDto.Id));
    
        if (cluster != null)
        {
            cluster.UpdateCanonicalAttributes();
            _repository.UpdateCatalogue(catalogue);
            
            _auditService.Log(
                actingUserEmail,
                "Fusion members to canonical",
                $"Fusioned members to canonical '{canonicalDto.Id}' updating if a field was empty to the longest present in the members:{cluster.Entry.Details}."
            );
        }
    }

    
    
    private Catalogue GetCatalogueByTitle(string? title)
    {
        return _repository.SearchCatalogue(title);
    }
    private static PairInfo? FindPairInfo(PairInfoDto pairDto, Catalogue catalogue)
    {
        var pair = catalogue.Pairs.Find(p =>
            (p.IdA == pairDto.IdA && p.IdB == pairDto.IdB) ||
            (p.IdA == pairDto.IdB && p.IdB == pairDto.IdA));
        return pair;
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

    public string ItemDtoState(int id, string catalogueTitle)
    {
        Catalogue catalogue = GetCatalogueByTitle(catalogueTitle);
        return catalogue.ItemState(id);
    }

    public ClusterDto SearchClusterDtoWithCanonicalId(string catalogueTitle, int canonicalId)
    {
        Catalogue catalogue = GetCatalogueByTitle(catalogueTitle);
        if (catalogue == null)
        {
            return null; 
        }
        Cluster foundCluster = catalogue.SearchClusterWithCanonicId(canonicalId);
        return ClusterDto.ToDto(foundCluster);
    }

    public void ReserveItem( int selectedItemToReserveId, int quantityToReserve, string catalogueTitle)
    {
        Catalogue catalogue =  GetCatalogueByTitle(catalogueTitle);
        Cluster cluster = catalogue.SearchClusterWithCanonicId(selectedItemToReserveId);
        cluster.ReserveItem(selectedItemToReserveId, quantityToReserve);
        _repository.UpdateCatalogue(catalogue);
        
        //EvaluateStockThreshold(catalogueTitle, selectedItemToReserveId);
    }

    public void EvaluateStockThreshold(string catalogueTitle, int itemId)
    {
        var catalogue = GetCatalogueByTitle(catalogueTitle)
                        ?? throw new NullReferenceException("El catálogo no existe");

        var item = catalogue.SearchItem(itemId)
                   ?? throw new NullReferenceException("El ítem no existe");

        if (item.Stock < item.StockUmbral)
        {
            var supervisor = item.CreatedBy
                             ?? throw new NullReferenceException("No existe creador asociado al item");
            
            var notification = new Notification(supervisor, item);

            supervisor.AddNotification(notification);
        }
    }
}
