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

    private void SelectCanonical()
    {
        List<Item> candidates = new List<Item> { _members[0] };
        int descMaxLength = _members[0].Description.Length;

        for (int i = 1; i < _members.Count; i++)
        {
            int currentLength = _members[i].Description.Length;

            if (currentLength > descMaxLength)
            {
                candidates = new List<Item> { _members[i] };
                descMaxLength = currentLength;
            }
            else if (currentLength == descMaxLength)
            {
                candidates.Add(_members[i]);
            }
        }

        Item item = candidates[0];
        int titleMaxLength = item.Title.Length;

        for (int i = 1; i < candidates.Count; i++)
        {
            int currentLength = candidates[i].Title.Length;
            if (currentLength > titleMaxLength)
            {
                item = candidates[i];
                titleMaxLength = currentLength;
            }
        }

        Canonical = candidates.OrderBy(i => i.Id).First();
    }

    public void AddMember(Item item)
    {
        if(_members.Contains(item))
            throw new ArgumentException("El item seleccionado ya pertenece al cluster");
        
        if (item.Catalogue != _members[0].Catalogue)
            throw new ArgumentException("El item seleccionado no pertenece al catálogo");
        
        _members.Add(item);
        SelectCanonical();
    }

    public void RemoveMember(Item item)
    {
        if(!_members.Contains(item))
            throw new ArgumentException("El item seleccionado no pertenece al cluster");
        
        _members.Remove(item);
        SelectCanonical();
    }
    

}