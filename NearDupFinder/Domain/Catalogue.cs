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
    
    public void AddItem(Item item)
    {
        this.Items.Add(item);
    }
    
    
    public void DeleteItem(Item item)
    {
       
        this.Items.Remove(item);
    }
    
    public void AddPairInfo(PairInfo pairInfo)
    {
        this.Pairs.Add(pairInfo);
    }
    
    public void DeletePairInfo(PairInfo pairInfo)
    {
       
        this.Pairs.Remove(pairInfo);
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