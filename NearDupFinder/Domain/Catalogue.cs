namespace Domain;

public class Catalogue
{
    public int Id { get; set; }

    private string _title = string.Empty;
    private string _description = string.Empty;

    private readonly List<Cluster> _clusters = new();
    private readonly List<Item> _items = new();
    private readonly List<PairInfo> _pairs = new();
    private readonly List<AuditLogEntry> _entrys = new();

    public Catalogue()
    {
    }

    public Catalogue(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public string? Title
    {
        get => _title;
        set
        {
            ValidateTitle(value);
            _title = value;
        }
    }

    public string? Description
    {
        get => _description;
        set
        {
            ValidateDescription(value);
            _description = value;
        }
    }

    public List<Cluster> Clusters => _clusters;
    public List<Item> Items => _items;
    public List<PairInfo> Pairs => _pairs;
    public List<AuditLogEntry> Entrys => _entrys;

    public Item CreateItem(string title, string description, Catalogue catalogue, double price, int stock,
        string? brand = null, string? model = null, string? category = null, string? imageBase64 = null)
    {
        var item = new Item(title, description, catalogue, price, stock, brand, model, category, imageBase64);

        AddItem(item);

        return item;
    }

    public Item EditItem(int id, string title, string description, Catalogue catalogue, double price, int stock,
        string? brand = null, string? model = null, string? category = null, string? imageBase64 = null, int? stockUmbral = null)
    {
        var item = GetItemOrThrow(id);
        item.Title = title;
        item.Description = description;
        item.Catalogue = catalogue;
        item.Price = price;
        item.Stock = stock;
        item.Brand = brand;
        item.Model = model;
        item.Category = category;
        item.ImageBase64 = imageBase64;
        item.StockUmbral = stockUmbral;

        Cluster cluster = FindCluster(item);
        if (cluster != null)
        {
            int canonicFromItemCluster = cluster.Canonical.Id;
            DetectPossibleDuplicatesIgnoreItem(item, canonicFromItemCluster);
        }
        else
        {
            DetectPossibleDuplicates(item);
        }

        return item;
    }

    public void DeleteItem(int itemId)
    {
        Console.WriteLine($"Items loaded: {_items.Count}");
        var item = GetItemOrThrow(itemId);
        Console.WriteLine($"=== tiene item ===  {item.Id}" );
        RemoveItemRelations(item);
        Console.WriteLine($"=== removerelations ===  {item.Id}" );
        _items.Remove(item);
    }

    public Item? SearchItem(int itemId)
    {
        return _items.FirstOrDefault(item => item.Id == itemId);
    }

    public PairInfo CreatePairInfoForTests(Item itemA, Item itemB)
    {
        ValidateItemNotNull(itemA, itemB);
        ValidateSameCatalogue(itemA, itemB);

        return new DuplicateDetector().BuildPairInfo(itemA, itemB);
    }

    public void AddPairInfo(PairInfo pairInfo)
    {
        EnsurePairIsUnique(pairInfo);
        _pairs.Add(pairInfo);
    }

    public void DeletePairInfo(PairInfo pairInfo)
    {
        _pairs.Remove(pairInfo);
    }


    public void AddCluster(Cluster cluster)
    {
        _clusters.Add(cluster);
    }

    private List<PairInfo> PairInfoListWithItem(Item item)
    {
        return Pairs
            .Where(p => (p.IdA == item.Id || p.IdB == item.Id))
            .ToList();
    }
    private List<PairInfo> PairInfoListWithItemSameCluster(Cluster cluster)
    {
        var list = _pairs
            .Where(p => {
                var itemA = SearchItem(p.IdA);
                var itemB = SearchItem(p.IdB);

                var clA = FindCluster(itemA!);
                var clB = FindCluster(itemB!);

                return clA == cluster && clB == cluster;
            })
            .ToList();

        if (list.Count == 0)
            return new List<PairInfo>(); 

        return list;
    }

    public void DeleteItemFromPairInfoList(Item i)
    {
        List<PairInfo> pairsToDelete = PairInfoListWithItem(i);

        DeletePairsList(pairsToDelete);
    }
    
    public void DeleteItemFromPairInfoListSameCluster(Cluster cluster)
    {
        var pairsToDelete = PairInfoListWithItemSameCluster(cluster);

        if (pairsToDelete.Count == 0)
            return;   

        DeletePairsList(pairsToDelete);
    }
    public void DeletePairsList(List<PairInfo> pairsToDelete)
    {
        foreach (var pair in pairsToDelete)
        {
            DeletePairInfo(pair);
        }
    }


    public string ItemState(int id)
    {
        Item item = SearchItem(id);
        Cluster cluster = FindCluster(item);
        if (cluster != null)
        {
            return "In cluster";
        }

        if (PairInfoListWithItem(item).Count != 0)
        {
            return "With duplicate candidates";
        }
        else
        {
            return "No duplicate candidates";
        }
    }

    public Cluster? FindCluster(Item item)
    {
        return _clusters.FirstOrDefault(c =>
            c.ClusterItems.Any(ci => ci.ItemId == item.Id));
    }


    public void MergeCluster(Cluster clusterA, Cluster clusterB)
    {
        var itemsToMove = clusterB.ClusterItems.ToList();

        foreach (var ci in itemsToMove)
        {
            clusterB.ClusterItems.Remove(ci);
            
            clusterA.ClusterItems.Add(new ClusterItem 
            {
                Item = ci.Item,
                ItemId = ci.ItemId,
                Cluster = clusterA,
                ClusterId = clusterA.Id
            });
        }
        
        clusterA.SelectCanonicalItem();
        
        clusterB.Canonical = null;
        clusterB.CanonicalItemId = null;

        _clusters.Remove(clusterB);
    }

    public void RemoveItemFromCluster(Item item)
    {
        int deletedItemId = item.Id;
        var cluster = FindCluster(item);
        Console.WriteLine($"=== busco cluster === " );
        if (cluster == null)
            return;
        Console.WriteLine($"=== encontro cluster===  {cluster.Id}" );
        
        bool wasCanonical = cluster.Canonical?.Id == item.Id;
        Console.WriteLine($"wascanoncial — A{wasCanonical}");

        cluster.RemoveMember(item);
        
        int count = cluster.ClusterItems.Count;

        if (count < 2)
        {
            Console.WriteLine($"borrar cluster — A{count}");
            DeleteCluster(cluster);
            
            return;
        }

        if (wasCanonical)
        {
            cluster.SelectCanonicalItem();
            DetectPossibleDuplicatesIgnoreItem(cluster.Canonical, deletedItemId);
            Console.WriteLine($"canonico nuevo — A{cluster.Canonical}");
        }
    }


    public void DeleteCluster(Cluster cluster)
    {
        if (!_clusters.Contains(cluster))
            throw new InvalidOperationException("Cant eliminate cluster, it does not exist.");
      
        cluster.RemoveAllMembers();
        _clusters.Remove(cluster); 
        cluster.Canonical = null;
        cluster.CanonicalItemId = null;
    }

    public void RemoveClusterRelations()
    {
        foreach (var cluster in _clusters)
        {
            cluster.RemoveAllMembers();
        }
    }
    
    public void AddItem(Item item)
    {
        EnsureItemIsUnique(item);

        _items.Add(item);
    }

    private void EnsureItemIsUnique(Item item)
    {
        if (_items.Contains(item))
            throw new ArgumentException("Item already exists in catalogue.");
    }

    private Item GetItemOrThrow(int itemId)
    {
        var item = SearchItem(itemId);
        if (item == null)
            throw new ArgumentException("No item exist with the specified ID.");

        return item;
    }

    private void RemoveItemRelations(Item item)
    {
        Console.WriteLine($"=== entro removerelationsm ===  {item.Id}" );
        DeleteItemFromPairInfoList(item);
        Console.WriteLine($"=== saco relations de pair ===  {item.Id}" );
        RemoveItemFromCluster(item);
        Console.WriteLine($"=== saco relations de cluster ===  {item.Id}" );
    }

    private void EnsurePairIsUnique(PairInfo pair)
    {
        if (_pairs.Contains(pair))
            throw new ArgumentException("Pair already exists in catalogue.");
    }

    private bool ShouldCreatePair(Item item, Item i)
    {
        return (i.Id != item.Id && (FindCluster(i) == null || FindCluster(i).Canonical == i));
    }

    private void CreateDuplicatePair(Item item, Item existing)
    {
        ValidateItemNotNull(item, existing);
        ValidateSameCatalogue(item, existing);
        var detector = new DuplicateDetector();
        var pair = detector.BuildPairInfo(item, existing);

        if (FindPairInfo(item.Id, existing.Id) != null)
        {
            return;
        }
        if (pair.Score >= 0.6)
        {
            AddPairInfo(pair);

            AuditLogEntry entry = new AuditLogEntry();
            entry.End = DateTimeOffset.UtcNow;
            entry.Details =
                $"Duplicate detection of item '{item.Id}' with item '{existing.Id}' in catalogue '{item.Catalogue.Title}'.";
            item.Catalogue.Entrys.Add(entry);
        }
    }

    public void DetectPossibleDuplicates(Item item)
    {
        foreach (var i in _items)
        {
            if (ShouldCreatePair(item, i))
            {
                CreateDuplicatePair(i, item);
            }
        }
    }
    
    public void DetectPossibleDuplicatesIgnoreItem(Item item, int ignoreItemId)
    {
        foreach (var i in _items)
        {
            if (i.Id != ignoreItemId)
            {
                if (ShouldCreatePair(item, i))
                {
                    CreateDuplicatePair(i, item);
                }
            }
        }
    }

    private static void ValidateTitle(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Title cant be empty.");

        if (value.Length > 120)
            throw new ArgumentException("Title cant have more than 120 characters.");
    }

    private static void ValidateDescription(string value)
    {
        if (value.Length > 400)
            throw new ArgumentException("Description cant have more than 400 characters.");
    }


    private static void ValidateItemNotNull(Item itemA, Item itemB)
    {
        if (itemA == null || itemB == null)
            throw new ArgumentException("Items cant be null.");
    }

    private static void ValidateSameCatalogue(Item itemA, Item itemB)
    {
        if (itemA.Catalogue != itemB.Catalogue)
            throw new ArgumentException("Items need to belong to the same catalogue.");
    }

    private void  CreateClusterForItems(Item a, Item b)
    {
        var cluster = new Cluster(a, b);
        Console.WriteLine($"creo el clsuter — A{cluster.Id}");
        AddCluster(cluster);
        Console.WriteLine($"agrego a la lista el cluster — A{cluster.CanonicalItemId}");
        RemoveRedundantPairsAfterConfirm(cluster);
    }
    private void RemoveRedundantPairsAfterConfirm(Cluster cluster)
    {
        var canonical = cluster.Canonical;
        var nonCanonicals = cluster.ClusterItems
            .Where(ci => ci.ItemId != canonical.Id)
            .Select(ci => ci.Item)
            .ToList();
        Console.WriteLine($"tiene canonical y la lista de noncanonicall — A{canonical.Id} B {nonCanonicals.Count}");

        var pairsToDelete = _pairs
            .Where(p =>
            {
                var nc = nonCanonicals.FirstOrDefault(n => n.Id == p.IdA || n.Id == p.IdB);
                if (nc == null) return false;
                
                int otherId = (p.IdA == nc.Id) ? p.IdB : p.IdA;
                return _pairs.Any(pp =>
                    (pp.IdA == canonical.Id && pp.IdB == otherId) ||
                    (pp.IdB == canonical.Id && pp.IdA == otherId)
                );
            })
            .ToList();
        Console.WriteLine($"Consiguio lista a borrar {pairsToDelete.Count}");

        DeletePairsList(pairsToDelete);
        Console.WriteLine($"pudo borrar {pairsToDelete.Count}");
        
    }

    private void AddItemToCluster(Cluster cluster, Item item)
    {
        cluster.AddMember(item);
    }

    public void ConfirmDuplicate(int idA, int idB)
    {
        Console.WriteLine($"Entro a catalogue — A:{idA} B:{idB}");
        var itemA = SearchItem(idA)
                    ?? throw new ArgumentException("ItemA has not been found on the catalogue.");
        var itemB = SearchItem(idB)
                    ?? throw new ArgumentException("ItemB has not been found on the catalogue.");
        Cluster clusterA = null;
        Cluster clusterB = null;
        
        
        if (_clusters.Count > 0)
        {
          clusterA = FindCluster(itemA);
          clusterB = FindCluster(itemB);
        }

        var pair = FindPairInfo(idA, idB)
            ?? throw new ArgumentException("Pair does not belong to catalogue.");
        
        Console.WriteLine($"abajo de pair {pair.Id}");


        if (clusterA == null && clusterB == null){
            CreateClusterForItems(itemA, itemB);
        }
        else if (clusterA != null && clusterB == null)
        {
            AddItemToCluster(clusterA, itemB);
            RemoveRedundantPairsAfterConfirm(clusterA);
            DeleteItemFromPairInfoListSameCluster(clusterA);
        }
        else if (clusterA == null && clusterB != null)
        {
            AddItemToCluster(clusterB, itemA);
            RemoveRedundantPairsAfterConfirm(clusterB);
            DeleteItemFromPairInfoListSameCluster(clusterB);
        }
        else if (clusterA != clusterB)
        {
            MergeCluster(clusterA!, clusterB!);
        RemoveRedundantPairsAfterConfirm(clusterA);
        DeleteItemFromPairInfoListSameCluster(clusterA);
        }
        if (Pairs.Contains(pair)){
            Console.WriteLine($"El par sigue — A:{idA} B:{idB}");
            DeletePairInfo(pair);
             Console.WriteLine($"Se Borro el par — A:{idA} B:{idB}");
        }
        
    }

    public void DiscardDuplicate(int idA, int idB)
    {
        var pair = FindPairInfo(idA, idB)
                   ?? throw new ArgumentException("Pair does not belong to catalogue.");
        DeletePairInfo(pair);
        
    }

    public Cluster SearchClusterWithCanonicId(int id)
    {
       return  Clusters
            .FirstOrDefault(c => c.Canonical.Id == id);
    }
    
    private PairInfo? FindPairInfo(int idA, int idB)
    {
        
        var pair = Pairs.Find(p =>
            (p.IdA == idA && p.IdB == idB) ||
            (p.IdA == idB && p.IdB == idA));
        return pair;
    }
    
    private PairInfo? FindItemPairInfo(int id)
    {
        var pair = Pairs.Find(p =>
            (p.IdA == id) ||
            (p.IdB == id));
        return pair;
    }
    
    
}

