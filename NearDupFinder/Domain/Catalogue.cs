using System.Collections;

namespace Domain;

public class Catalogue
{
    private string _title;
    private string _description;
    private readonly List<Cluster> _clusters = new();
    private readonly List<Item> _items = new();
    private readonly List<PairInfo> _pairs = new();
    
    public Catalogue(string title, string description)
    {
        Title = title;
        Description = description;
    }
    public Catalogue() { }
    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El título no puede ser vacío");

            if (value.Length > 120)
                throw new ArgumentException("El título no puede tener más de 120 caracteres");

            _title = value;
        }
    }
    public string Description
    {
        get => _description;
        set
        {
            if (value.Length > 400)
                throw new ArgumentException("La descripción no puede tener más de 400 caracteres");

            _description = value;
        }
    }
    
    public List<Cluster> Clusters => _clusters;
    public List<Item> Items => _items;
    public List<PairInfo> Pairs => _pairs;
    
    
    public void AddItem(Item item)
    {
        EnsureItemIsUnique(item);
        _items.Add(item);
    }
    public Item CreateItem(string title,  string description, Catalogue catalogue, string brand = null, string model = null, string  category = null)
    {
        Item item = new Item(title, description, catalogue, brand, model, category);
        AddItem(item);
        return item;
    }
    public Item EditItem(int id, string title, string description, Catalogue catalogue, string brand = null, string model = null, string category = null)
    {
        var item = GetItemOrThrow(id);
        item.Title = title;
        item.Description = description;
        item.Catalogue = catalogue;
        item.Brand = brand;
        item.Model = model;
        item.Category = category;
        return item;
    }
    public void DeleteItem(int itemId)
    {
        var item = GetItemOrThrow(itemId);
        _items.Remove(item);
    }
    public Item SearchItem(int itemId)
    {
        return _items.FirstOrDefault(item => item.Id == itemId);
    }
    private Item GetItemOrThrow(int itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new ArgumentException("No existe un ítem con el ID especificado");
        return item;
    }
    private void EnsureItemIsUnique(Item item)
    {
        if (_items.Contains(item))
            throw new ArgumentException("El ítem ya existe en el catálogo");
    }

    
    public PairInfo CreatePairInfo(Item itemA, Item itemB) 
    {

        
         int idA = itemA.Id;
         int idB = itemB.Id;
         
         if (itemA.Catalogue != itemB.Catalogue)
          throw new ArgumentException ("Los items son de diferente catalogo");
         

         DuplicateDetector detector = new DuplicateDetector();

         //TITLE
         string titleA = itemA.Title;
         string titleB = itemB.Title;
         titleA = detector.Normalizate(titleA);
         titleB = detector.Normalizate(titleB);
         List<string> tokensTitleA = detector.Tokenize(titleA);
         List<string> tokensTitleB = detector.Tokenize(titleB);
         double jaccardTitle = detector.CalculateJaccard(tokensTitleA, tokensTitleB);
         List<string> sharedTokensTitle = detector.SharedTokens(tokensTitleA, tokensTitleB);

         //DESCRIPTION
         string descriptionA = itemA.Description;
         string descriptionB = itemB.Description;
         descriptionA = detector.Normalizate(descriptionA);
         descriptionB = detector.Normalizate(descriptionB);
         List<string> tokensDescriptionA = detector.Tokenize(descriptionA);
         List<string> tokensDescriptionB = detector.Tokenize(descriptionB);
         double jaccardDescription = detector.CalculateJaccard(tokensDescriptionA, tokensDescriptionB);
         List<string> sharedTokensDescription = detector.SharedTokens(tokensDescriptionA, tokensDescriptionB);

         // BRAND
         string brandA = itemA.Brand;
         string brandB = itemB.Brand;
         double brandEq = detector.CalculateBrandEq(brandA, brandB);

         // MODEL
         string modelA = itemA.Model;
         string modelB = itemB.Model;
         double modelEq = detector.CalculateModelEq(modelA, modelB);

        //SCORE
        double score = detector.CalculateScore(jaccardTitle, jaccardDescription, brandEq,  modelEq );
        //TYPE
        string type = detector.CalculatePairInfoType(score);


       //PairInfo
        PairInfo pi = new PairInfo
        (
            idA,
            idB,
            jaccardTitle,
            jaccardDescription,
            brandEq,
            modelEq,
            score,
            tokensTitleA,
            tokensTitleB,
            sharedTokensTitle,
            tokensDescriptionA,
            tokensDescriptionB,
            sharedTokensDescription,
            type
        );
        
        return pi;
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
    private void EnsurePairIsUnique(PairInfo pair)
    {
        if (_pairs.Contains(pair))
            throw new ArgumentException("El par ya existe en el catálogo");
    }
    
    
    public void AddCluster(Cluster cluster)
    {
        _clusters.Add(cluster);
    }
    public void RemoveCluster(Cluster cluster)
    {
        if (!_clusters.Contains(cluster))
            throw new InvalidOperationException("El cluster a eliminar no existe");

        _clusters.Remove(cluster);
    }
    public Cluster FindCluster(Item item)
    {
        return _clusters.FirstOrDefault(c => c.Members.Any(m => m.Id == item.Id));
    }
    public void MergeCluster(Cluster clusterA, Cluster clusterB)
    {
        var itemsToMove = clusterB.Members.ToList();
        foreach (var item in itemsToMove)
        {
            clusterA.AddMember(item);
        }
        clusterA.SelectCanonical();
        clusterA.UpdateCanonical();
    }
    public void RemoveItemFromCluster(Item item)
    {
        var cluster = FindCluster(item);
        if (cluster == null)
            return;

        cluster.RemoveMember(item);
        if (cluster.Members.Count < 2)
        {
            _clusters.Remove(cluster);
        }
    }

}