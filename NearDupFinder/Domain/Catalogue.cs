namespace Domain;

public class Catalogue
{
    private string _title;
    private string _description;
    private List<Cluster> _clusters = new List<Cluster>();
    private List<Item> _items = new List<Item>();
    private List<PairInfo> _pairs = new List<PairInfo>();

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El título no puede ser vacío");
            }

            if (value.Length > 120)
            {
                throw new ArgumentException("El título no puede tener más de 120 caracteres");
            }

            _title = value;
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (value.Length > 400)
            {
                throw new ArgumentException("La descripción no puede tener más de 400 caracteres");
            }

            _description = value;
        }
    }

    public List<Cluster> Clusters
    {
        get => _clusters;
        set => _clusters = value;
    }

    public List<Item> Items
    {
        get => _items;
        set => _items = value;
    }

    public List<PairInfo> Pairs
    {
        get => _pairs;
        set => _pairs = value;
    }
    
    public void AddItem(Item item)
    {
        ValidateDuplicateItem(item);
        
        foreach (var i in _items)
        {
            if (FindCluster(i) == null || FindCluster(i).Canonical == i)
            {
                PairInfo pi = CreatePairInfo(item, i);
                AddPairInfo(pi);
            }
        }
        this.Items.Add(item);
    }

    public Item SearchItem(int id)
    {
        return this.Items.FirstOrDefault(item => item.Id == id);
    }
    
    private void ValidateNullItem(int id)
    {
        if (!this.Items.Contains(SearchItem(id)))
        {
            throw new ArgumentException("No existe un item con el ID especificado");
        }
    }
    
    public void DeleteItem(int id)
    {
        ValidateNullItem(id);
        Item item = SearchItem(id);
        
        
        
        Cluster cluster = FindCluster(item);
        if (cluster.Members.Count == 2)
        {
            RemoveCluster(cluster);
        }
        else
        {
            cluster.RemoveMember(item);
        }
        
        
        DeleteItemFromPairInfoList(item);
        
        this.Items.Remove(item);

    }


    private List<PairInfo> PairInfoListWithItem(Item item)
    {
        return Pairs
            .Where(p => p.IdA == item.Id || p.IdB == item.Id)
            .ToList();
    }
    
    public void DeleteItemFromPairInfoList(Item notCanonical)
    {
        List<PairInfo> pairsToDelete = PairInfoListWithItem(notCanonical);

        foreach (var pair in pairsToDelete)
        {
            DeletePairInfo(pair);
        }
    }

    public string ItemState(int id)
    {
        Item item =  SearchItem(id);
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

    private void ValidateDuplicatePairInfo(PairInfo pairInfo)
    {
        if (this.Pairs.Contains(pairInfo))
        {
            throw new ArgumentException("El pairInfo ya fue agregado");
        }
    }
    public void AddPairInfo(PairInfo pairInfo)
    {
        ValidateDuplicatePairInfo(pairInfo);
        this.Pairs.Add(pairInfo);
    }
    
    public void DeletePairInfo(PairInfo pairInfo)
    {
       
        this.Pairs.Remove(pairInfo);
    }
    
    private void ValidateDuplicateItem(Item item)
    {
        if (this.Items.Contains(item))
        {
            throw new ArgumentException("El item ya fue agregado a este catalogo");
        }
    }
    
    public Item CreateItem(string title,  string description, Catalogue catalogue, string brand = null, string model = null, string  category = null)
    {
        Item item = new Item(title, description, catalogue, brand, model, category);
        AddItem(item);
        return item;
    }
    
    public Item EditItem(int id, string title,  string description, Catalogue catalogue, string brand = null, string model = null, string  category = null)
    {
        
        Item item = SearchItem(id);
        item.Title = title;
        item.Description = description;
        item.Catalogue = catalogue;
        item.Brand = brand;
        item.Model = model;
        item.Category = category;
        return item;
    }

   
    public PairInfo CreatePairInfo(Item itemA, Item itemB) 
    {

        
         int idA = itemA.Id;
         int idB = itemB.Id;
         
         if (itemA.Catalogue != itemB.Catalogue){
          throw new ArgumentException ("Los items son de diferente catalogo");
         }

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
    
    public void AddCluster(Cluster cluster)
    {
        this.Clusters.Add(cluster);
    }

    public void RemoveCluster(Cluster cluster)
    {
        if (!this.Clusters.Contains(cluster))
        {
            throw new InvalidOperationException("El cluster a eliminar no existe");
        }

        this.Clusters.Remove(cluster);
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
    
    public Cluster FindCluster(Item item)
    {
        return Clusters
        .FirstOrDefault(cluster => cluster.Members
            .Any(member => member.Id == item.Id));
        //tomamos en cuenta nulll?
    }
    public void RemoveItemFromCluster(Item item)
    {
        Cluster cluster = FindCluster(item);
       
        if (cluster == null)
        {
            return;
        }
       
        cluster.RemoveMember(item);

        if (cluster.Members.Count < 2)
        {
            Item lastItem = cluster.GetAllItems()[0];
            //mandarlo a pairInfo
            Clusters.Remove(cluster);
        }
        
    }

    
    
    public Catalogue(string title, string description)
    {
        this.Title = title;
        this.Description = description;
        this.Clusters = new List<Cluster>();
        this.Items = new List<Item>();
        this.Pairs = new List<PairInfo>();

    }

    public Catalogue()
    {
        this.Clusters = new List<Cluster>();
        this.Items = new List<Item>();
        this.Pairs = new List<PairInfo>();
    }

}