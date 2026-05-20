using System;
using EFPurchaseOrderLibrary.Models;

namespace EFPurchaseOrderLibrary.Repos;

public interface IItemRepository
{
    Task AddItemAsync(Item item);
    Task UpdateItemAsync(string icode, Item item);
    Task DeleteItemAsync(string icode);
    Task<List<Item>> GetAllItemsAsync();
    Task<Item> GetItemAsync(string icode);
}
