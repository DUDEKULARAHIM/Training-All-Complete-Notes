using System;
using EFPurchaseOrderLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace EFPurchaseOrderLibrary.Repos;

public class EFItemRepository : IItemRepository {
    PurchaseOrderContext context = new PurchaseOrderContext();
    public async Task AddItemAsync(Item item) {
        try {
            await context.Items.AddAsync(item);
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new POException(ex.Message);
        }
    }
    public async Task DeleteItemAsync(string icode) {
        Item item2del = await GetItemAsync(icode);
        try {
            context.Items.Remove(item2del);
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new POException(ex.Message);
        }
    }
    public async Task<List<Item>> GetAllItemsAsync() {
        List<Item> items = await context.Items.ToListAsync();
        return items;
    }
    public async Task<Item> GetItemAsync(string icode) {
        try {
            Item item = await (from it in context.Items where it.ItemCode == icode select it).FirstAsync();
            return item;
        }
        catch {
            throw new POException("No such item code");
        }
    }
    public async Task UpdateItemAsync(string icode, Item item) {
        Item item2edit = await GetItemAsync(icode);
        try {
            item2edit.ItemDescription = item.ItemDescription;
            item2edit.ItemRate = item.ItemRate;
            await context.SaveChangesAsync();
        }
        catch(Exception ex) {
            throw new POException(ex.Message);
        }
    }
}
