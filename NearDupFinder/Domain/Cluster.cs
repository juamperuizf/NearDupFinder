namespace Domain;

/// <summary>
/// Representa un grupo de ítems potencialmente duplicados dentro de un catálogo.
/// Contiene un ítem canónico elegido por reglas de prioridad.
/// </summary>
public class Cluster
{
    // ======================================================
    // 🧩 Campos privados
    // ======================================================
    private readonly List<Item> _members = new();
    private Item _canonical;

    // ======================================================
    // 🧩 Propiedades públicas
    // ======================================================
    public IReadOnlyList<Item> Members => _members;
    public Item Canonical => _canonical;

    // ======================================================
    // 🧩 Constructores
    // ======================================================

    public Cluster() { }

    public Cluster(Item firstItem, Item secondItem)
    {
        ValidateSameCatalogue(firstItem, secondItem);

        _members.Add(firstItem);
        _members.Add(secondItem);

        SelectCanonical();
        UpdateCanonicalFromNonCanonical(firstItem, secondItem);
    }

    // ======================================================
    // 🧩 Métodos públicos
    // ======================================================

    public void AddMember(Item item)
    {
        EnsureItemNotInCluster(item);
        _members.Add(item);
    }

    public void AddMemberAndMergeData(Item item)
    {
        EnsureItemNotInCluster(item);
        _members.Add(item);
        UpdateCanonicalFromItem(item);
    }

    public void RemoveMember(Item item)
    {
        EnsureItemExists(item);

        _members.Remove(item);
        if (item == _canonical && _members.Count > 0)
        {
            SelectCanonical();
            UpdateCanonical();
        }
    }

    public List<Item> GetAllItems() => new(_members);

    public void UpdateCanonical()
    {
        _canonical.Brand ??= GetLongestValue(i => i.Brand);
        _canonical.Model ??= GetLongestValue(i => i.Model);
        _canonical.Category ??= GetLongestValue(i => i.Category);
    }

    public void SelectCanonical()
    {
        _canonical = _members
            .OrderByDescending(i => i.Description.Length)
            .ThenByDescending(i => i.Title.Length)
            .ThenBy(i => i.Id)
            .First();
    }

    // ======================================================
    // 🧩 Métodos privados de ayuda
    // ======================================================

    private static void ValidateSameCatalogue(Item a, Item b)
    {
        if (a.Catalogue != b.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");
    }

    private void EnsureItemNotInCluster(Item item)
    {
        if (_members.Contains(item))
            throw new ArgumentException("El ítem ya pertenece al clúster");
    }

    private void EnsureItemExists(Item item)
    {
        if (!_members.Contains(item))
            throw new ArgumentException("El ítem no pertenece al clúster");
    }

    private void UpdateCanonicalFromNonCanonical(Item first, Item second)
    {
        var nonCanonical = _canonical == first ? second : first;
        UpdateCanonicalFromItem(nonCanonical);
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

    private string? GetLongestValue(Func<Item, string?> selector) =>
        _members
            .Select(selector)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .OrderByDescending(v => v!.Length)
            .FirstOrDefault();
}
