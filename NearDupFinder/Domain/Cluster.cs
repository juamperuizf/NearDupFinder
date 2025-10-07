namespace Domain;

public class Cluster
{
    private  List<Item> _members = new List<Item>();
    
    public IReadOnlyCollection<Item> Members => _members.AsReadOnly();
    
    
    public Cluster(Item itemA, Item itemB)
    {
        if (itemA.Catalogue != itemB.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo.");

        _members.Add(itemA);
        _members.Add(itemB);

    }
}