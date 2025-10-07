namespace Domain;

public class Cluster
{
    private  List<Item> _members = new List<Item>();
    private Item _canonical;
    public IReadOnlyCollection<Item> Members => _members.AsReadOnly();

    public Item Canonical { get; private set; }

    
    public Cluster(Item itemA, Item itemB)
    {
        if (itemA.Catalogue != itemB.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");

        _members.Add(itemA);
        _members.Add(itemB);
        SelectCanonical();
    }

    private  void SelectCanonical()
    {
        Canonical = _members[0];
    }
}