namespace Domain;

public class Cluster
{
    private  List<Item> _members = new List<Item>();
    private Item _canonical;

    public List<Item> Members => _members;

    public Item Canonical
    {
        get => _canonical;
        private set => _canonical = value;
    }

    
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
    public void UpdateCanonical ()
    {
        if (string.IsNullOrWhiteSpace(_canonical.Brand))
        {
            var longestBrand = _members
                .Where(i => !string.IsNullOrWhiteSpace(i.Brand))
                .OrderByDescending(i => i.Brand.Length)
                .FirstOrDefault()?.Brand;

            if (!string.IsNullOrWhiteSpace(longestBrand))
                _canonical.Brand = longestBrand;
        }

        if (string.IsNullOrWhiteSpace(_canonical.Model))
        {
            var longestModel = _members
                .Where(i => !string.IsNullOrWhiteSpace(i.Model))
                .OrderByDescending(i => i.Model.Length)
                .FirstOrDefault()?.Model;

            if (!string.IsNullOrWhiteSpace(longestModel))
                _canonical.Model = longestModel;
        }

        if (string.IsNullOrWhiteSpace(_canonical.Category))
        {
            var longestCategory = _members
                .Where(i => !string.IsNullOrWhiteSpace(i.Category))
                .OrderByDescending(i => i.Category.Length)
                .FirstOrDefault()?.Category;

            if (!string.IsNullOrWhiteSpace(longestCategory))
                _canonical.Category = longestCategory;
        }

    }

    public void AddMember(Item item)
    {
        if(_members.Contains(item))
            throw new ArgumentException("El item seleccionado ya pertenece al cluster");
        /*
        if (item.Catalogue != _members[0].Catalogue)
            throw new ArgumentException("El item seleccionado no pertenece al catálogo");
        */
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
        }
    }

    public List<Item> GetAllItems()
    {
        return _members;
    }
    public Cluster()
    {
    }

}