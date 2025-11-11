namespace Domain;

public class Cluster
{
    public int Id { get; set; } 

    private readonly List<Item> _members = new();
    private Item _canonical;
    public List<Item> Members => _members;
    public Item Canonical 
    { 
        get => _canonical; 
        private set => _canonical = value; 
    }
    private AuditLogEntry _entry;
    public AuditLogEntry Entry  { get; set; } = new AuditLogEntry();
    public Cluster() { }
    private int _catalogueId; 
    public int CatalogueId 
    {
        get => _catalogueId;
        set => _catalogueId = value;
    }
 
    private int _stock;
    public int Stock
    {
        get
        {
            int totalStock = 0; 
            if (Members != null)
            {
                totalStock += Members.Sum(i => i.Stock);
            }
            return totalStock;
        }
    }
    
    public Cluster(Item itemA, Item itemB)
    {
        ValidateSameCatalogue(itemA, itemB);

        _members.Add(itemA);
        _members.Add(itemB);

        SelectCanonicalItem();
    }

    public void AddMember(Item item)
    {
        if (_members.Contains(item))
            throw new ArgumentException("El item seleccionado ya pertenece al cluster");

        _members.Add(item);
    }

    public void RemoveMember(Item item)
    {
        if (!_members.Contains(item))
            throw new ArgumentException("El item seleccionado no pertenece al cluster");

        bool wasCanonical = IsCanonical(item);
        _members.Remove(item);
        
        if (wasCanonical)
        {
            SelectCanonicalItem();
        }
    }



    public void SelectCanonicalItem()
    {
        _canonical = _members
            .OrderByDescending(i => i.Description.Length)
            .ThenByDescending(i => i.Title.Length)
            .ThenBy(i => i.DomainId)
            .First();
    }

    public void UpdateCanonicalAttributes()
    {
        var details = new List<string>();
        if (_canonical.Brand == null)
        {
            _canonical.Brand = GetLongestValue(i => i.Brand);
            if (_canonical.Brand != null)
            {
                details.Add($"Brand: '{_canonical.Brand}'");
            }
        }

        if (_canonical.Model == null)
        {
            _canonical.Model = GetLongestValue(i => i.Model);
            if (_canonical.Model != null)
            {
                details.Add($" Model: '{_canonical.Model}'");
            }
        }

        if (_canonical.Category == null)
        {
                _canonical.Category = GetLongestValue(i => i.Category);
                if (_canonical.Category != null)
                {
                    details.Add($"Category: '{_canonical.Category}'");
                }
        }

        Entry.Details = details.Count > 0 
            ? string.Join(", ", details) 
            : "No hubo cambios en atributos";
        }
    

    private bool IsCanonical(Item item)
    {
        return item == _canonical;
    }
    
    private static void ValidateSameCatalogue(Item a, Item b)
    {
        if (a.Catalogue != b.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");
    }

    private string? GetLongestValue(Func<Item, string?> selector)
    {
        return _members
            .Select(selector)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .OrderByDescending(v => v!.Length)
            .FirstOrDefault();
    }

    public void ReserveItem(int id, int quantity)
    {
        int remainingQuantity = quantity;
        List<Item> allItems = new List<Item>();
        allItems.AddRange(_members);

        var itemsByLowestStock = allItems
            .Where(i => i.Stock > 0)
            .OrderBy(i => i.Stock)
            .ToList();

        foreach (var item in itemsByLowestStock)
        {
            if (remainingQuantity <= 0)
            {
                break;
            }

            if (item.Stock >= remainingQuantity)
            {
                item.Stock -= remainingQuantity;
                remainingQuantity = 0;
                break;
            }
            else
            {
                remainingQuantity -= item.Stock;
                item.Stock = 0;
            }
        }

        if (remainingQuantity > 0)
        {
            throw new InvalidOperationException(
                $"Reserva parcial. Solo se pudieron reservar {quantity - remainingQuantity} unidades. Faltaron {remainingQuantity}.");
        }
    }
}