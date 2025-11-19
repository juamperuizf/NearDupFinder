using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

public class Cluster
{
    public int Id { get; set; }

    [NotMapped] public List<Item> Members => ClusterItems.Select(ci => ci.Item).ToList();

    private Item? _canonical;

    public Item? Canonical
    {
        get => _canonical;
        set => _canonical = value;
    }

    public int? CanonicalItemId { get; set; }

    public List<ClusterItem> ClusterItems { get; set; } = new();

    private AuditLogEntry _entry;
    public AuditLogEntry Entry { get; set; } = new AuditLogEntry();

    public Cluster()
    {
    }

    private int? _catalogueId;

    public int? CatalogueId
    {
        get => _catalogueId;
        set => _catalogueId = value;
    }


    private int _stock;

    public int Stock
    {
        get
        {
            return ClusterItems?
                .Where(ci => ci.Item != null)
                .Sum(ci => ci.Item.Stock) ?? 0;
        }
    }



    public Cluster(Item itemA, Item itemB)
    {
        ValidateSameCatalogue(itemA, itemB);

        ClusterItems.Add(new ClusterItem { Item = itemA, ItemId = itemA.Id });
        ClusterItems.Add(new ClusterItem { Item = itemB, ItemId = itemB.Id });

        SelectCanonicalItem();
    }

    public void AddMember(Item item)
    {
        if (ClusterItems.Any(ci => ci.Item == item))
            throw new ArgumentException("Item already exists in cluster.");

        ClusterItems.Add(new ClusterItem { Item = item, ItemId = item.Id });
    }

    public void RemoveMember(Item item)
    {
        var ci = ClusterItems.FirstOrDefault(c => c.Item == item);
        if (ci == null)
            throw new ArgumentException("Item does not belong to the cluster.");

        bool wasCanonical = IsCanonical(ci.Item);
        ClusterItems.Remove(ci);

        if (wasCanonical)
            SelectCanonicalItem();
    }




    public void SelectCanonicalItem()
    {
        var members = ClusterItems.Select(ci => ci.Item).ToList();

        if (members.Count == 0)
        {
            _canonical = null;
            CanonicalItemId = null;
            return;
        }

        Item item = members
            .OrderByDescending(i => i.Description?.Length ?? 0)
            .ThenByDescending(i => i.Title?.Length ?? 0)
            .ThenBy(i => i.DomainId)
            .First();

        _canonical = item;
        CanonicalItemId = item.Id;
    }

    public void UpdateCanonicalAttributes()
    {
        var details = new List<string>();
        if (string.IsNullOrWhiteSpace(_canonical.Brand))
        {
            _canonical.Brand = GetLongestValue(i => i.Brand);
            if (_canonical.Brand != null)
            {
                details.Add($"Brand: '{_canonical.Brand}'");
            }
        }

        if (string.IsNullOrWhiteSpace(_canonical.Model))
        {
            _canonical.Model = GetLongestValue(i => i.Model);
            if (_canonical.Model != null)
            {
                details.Add($" Model: '{_canonical.Model}'");
            }
        }

        if (string.IsNullOrWhiteSpace(_canonical.Category))
        {
            _canonical.Category = GetLongestValue(i => i.Category);
            if (_canonical.Category != null)
            {
                details.Add($"Category: '{_canonical.Category}'");
            }
        }

        Entry.Details = details.Count > 0
            ? string.Join(", ", details)
            : "No changes in attributes.";
    }


    private bool IsCanonical(Item item)
    {
        return item == _canonical;
    }

    private static void ValidateSameCatalogue(Item a, Item b)
    {
        if (a.Catalogue != b.Catalogue)
            throw new ArgumentException("Items must belong to the same catalogue.");
    }

    private string? GetLongestValue(Func<Item, string?> selector)
    {
        return Members
            .Select(selector)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .OrderByDescending(v => v!.Length)
            .FirstOrDefault();
    }

    public void ReserveItem(int id, int quantity)
    {
        if (quantity > Stock)
        {
            throw new InvalidOperationException(
                $"Cannot reserve {quantity} units. Only {Stock} available.");
        }

        int remainingQuantity = quantity;
        var itemsByLowestStock = ClusterItems
            .Select(ci => ci.Item)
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

    }

    public void RemoveAllMembers()
    {
        var items = ClusterItems.Select(ci => ci.Item).ToList();

        foreach (var item in items)
        {
            RemoveMember(item);
        }
    }
    
    public void MergeWith(Cluster other)
    {
        if (other == null) throw new ArgumentNullException(nameof(other));

        foreach (var ci in other.ClusterItems.ToList())
        {
                ClusterItems.Add(new ClusterItem
                {
                    Item = ci.Item,
                    ItemId = ci.ItemId,
                    Cluster = this,
                    ClusterId = this.Id
                });
        }

       
        SelectCanonicalItem();
        
        other.RemoveAllMembers();
        other.Canonical = null;
        other.CanonicalItemId = null;
    }
    
    public void ClearCluster()
    {
        RemoveAllMembers();
        Canonical = null;
        CanonicalItemId = null;
    }
    
    public List<Item> GetAllNonCanonicals()
        {
            return ClusterItems
                .Where(ci => ci.ItemId != Canonical.Id)
                .Select(ci => ci.Item)
                .ToList();
        }
    
}