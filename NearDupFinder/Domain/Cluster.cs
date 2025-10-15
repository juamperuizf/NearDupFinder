namespace Domain;

public class Cluster
{
    private readonly List<Item> _members = new();
    private Item _canonical;

    public IReadOnlyList<Item> Members => _members;
    public Item Canonical => _canonical;


    public Cluster() { }
    public Cluster(Item itemA, Item itemB)
    {
        ValidateSameCatalogue(itemA, itemB);

        _members.Add(itemA);
        _members.Add(itemB);
        
        SelectCanonical();
        UpdateCanonicalFromNonCanonical(itemA, itemB);
    }

    private void UpdateCanonicalFromNonCanonical(Item firstItem, Item secondItem)
    {
        if (firstItem == _canonical)
            UpdateCanonicalFromItem(secondItem);
        
        else
            UpdateCanonicalFromItem(firstItem);
    }

    private static void ValidateSameCatalogue(Item itemA, Item itemB)
    {
        if (itemA.Catalogue != itemB.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");
    }

    public void SelectCanonical()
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
        
        if (candidates.Count > 1)
        {
            List<Item> titleCandidates = new List<Item> { candidates[0] };
            int titleMaxLength = candidates[0].Title.Length;

            for (int i = 1; i < candidates.Count; i++)
            {
                int currentLength = candidates[i].Title.Length;

                if (currentLength > titleMaxLength)
                {
                    titleCandidates = new List<Item> { candidates[i] };
                    titleMaxLength = currentLength;
                }
                else if (currentLength == titleMaxLength)
                {
                    titleCandidates.Add(candidates[i]);
                }
            }

            candidates = titleCandidates;
        }


        Canonical = candidates[0];
        for (int i = 1; i < candidates.Count; i++)
        {
            if (candidates[i].Id < Canonical.Id)
            {
                Canonical = candidates[i];
            }
        }
    }
    
    private void UpdateCanonicalFromItem (Item newItem)
    {
        if (string.IsNullOrWhiteSpace(_canonical.Brand))
        {
            _canonical.Brand = newItem.Brand;
        }
        if (string.IsNullOrWhiteSpace(_canonical.Model))
        {
            _canonical.Model = newItem.Model;
        }
        if (string.IsNullOrWhiteSpace(_canonical.Category))
        {
            _canonical.Category = newItem.Category;
        }

    }
    private string GetLongestValue(Func<Item, string> selector)
    {
        return _members
            .Select(selector)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .OrderByDescending(v => v.Length)
            .FirstOrDefault();
    }

    public void UpdateCanonical()
    {
        if (string.IsNullOrWhiteSpace(_canonical.Brand))
            _canonical.Brand = GetLongestValue(i => i.Brand);

        if (string.IsNullOrWhiteSpace(_canonical.Model))
            _canonical.Model = GetLongestValue(i => i.Model);

        if (string.IsNullOrWhiteSpace(_canonical.Category))
            _canonical.Category = GetLongestValue(i => i.Category);
    }

    public void AddMember(Item item)
    {
        if(_members.Contains(item))
            throw new ArgumentException("El item seleccionado ya pertenece al cluster");
        
        _members.Add(item);
        
    }
    public void AddMemberOnlyOneItem(Item item)
    {
        if(_members.Contains(item))
            throw new ArgumentException("El item seleccionado ya pertenece al cluster");
        
        AddMember(item);
        UpdateCanonicalFromItem(item);
        
    }

    public void RemoveMember(Item item)
    {
        if(!_members.Contains(item))
            throw new ArgumentException("El item seleccionado no pertenece al cluster");
        
        _members.Remove(item);
        if (item == _canonical)
        {
            SelectCanonical();
            UpdateCanonical();
        }
    }

    public List<Item> GetAllItems()
    {
        return _members;
    }


}