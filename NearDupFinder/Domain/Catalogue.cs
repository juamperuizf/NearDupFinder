namespace Domain;

public class Catalogue
{
    public string _title;
    public string _description;
    public List<Cluster> _clusters;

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
    }
    
    public void AddCluster(Cluster cluster)
    {
        _clusters = new List<Cluster>();
        _clusters.Add(cluster);
    }
    public Catalogue(string title, string description)
    {
        this.Title = title;
        this.Description = description;
    }

    public Catalogue()
    {
    }
}