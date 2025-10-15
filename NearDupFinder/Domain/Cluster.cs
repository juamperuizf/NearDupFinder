namespace Domain;

public class Cluster
{

    private readonly List<Item> _members = new();
    private Item _canonical;
    public List<Item> Members => _members;
    public Item Canonical => _canonical;

    private Detection _det;
    public Detection Det { get; set; } = new Detection();
    
    public Cluster(Item itemA, Item itemB)
    {
        ValidateSameCatalogue(itemA, itemB);

        _members.Add(itemA);
        _members.Add(itemB);

        SelectCanonicalItem();
    }

    public void AddMember(Item item)
    {
        if (_members.Contains(item))
            throw new ArgumentException("El item seleccionado ya pertenece al cluster");

        _members.Add(item);
    }

    public void RemoveMember(Item item)
    {
        if (!_members.Contains(item))
            throw new ArgumentException("El item seleccionado no pertenece al cluster");

        _members.Remove(item);
        
        if (IsCanonical(item) && _members.Count > 0)
        {
            SelectCanonicalItem();
            UpdateCanonicalAttributes();
        }
    }



    public void SelectCanonicalItem()
    {
        _canonical = _members
            .OrderByDescending(i => i.Description.Length)
            .ThenByDescending(i => i.Title.Length)
            .ThenBy(i => i.Id)
            .First();
    }

    public void UpdateCanonicalAttributes()
    {
       
        if (_canonical.Brand == null)
        {
            _canonical.Brand = GetLongestValue(i => i.Brand);
            if (_canonical.Brand != null)
            {
                Det.Brand = _canonical.Brand;
                Det.ChangeBrand = true;
            }
        }

        if (_canonical.Model == null)
        {
            _canonical.Model = GetLongestValue(i => i.Model);
            if (_canonical.Brand != null)
            {
                Det.Model = _canonical.Model;
                Det.ChangeModel = true;
            }
        }

        if (_canonical.Category == null)
            {
                _canonical.Category = GetLongestValue(i => i.Category);
                if (_canonical.Brand != null)
                {
                    Det.Category = _canonical.Category;
                    Det.ChangeCategory = true;
                }
            }

    }

    private bool IsCanonical(Item item)
    {
        return item == _canonical;
    }
    
    private static void ValidateSameCatalogue(Item a, Item b)
    {
        if (a.Catalogue != b.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");
    }

    private void UpdateCanonicalFromItem(Item newItem)
    {
        if (string.IsNullOrWhiteSpace(_canonical.Brand))
            _canonical.Brand = newItem.Brand;

        if (string.IsNullOrWhiteSpace(_canonical.Model))
            _canonical.Model = newItem.Model;

        if (string.IsNullOrWhiteSpace(_canonical.Category))
            _canonical.Category = newItem.Category;
    }

    private string? GetLongestValue(Func<Item, string?> selector)
    {
        return _members
            .Select(selector)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .OrderByDescending(v => v!.Length)
            .FirstOrDefault();
    }
}