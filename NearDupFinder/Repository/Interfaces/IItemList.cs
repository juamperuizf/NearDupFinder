namespace Repository.Interfaces;
using Domain;

public interface IItemList
{
    void AddItem(Item item);
    Item SearchItem(int id);
    void DeleteItem(int id);
    List<Item> Items { get; }
}