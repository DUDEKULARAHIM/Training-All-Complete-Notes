using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using PurchaseOrderMvcApp.Models;

namespace PurchaseOrderMvcApp.Helpers;

public class POHelper {
    public static async Task<List<SelectListItem>> GetSuplNos() {
        //ISupplierRepository suplRepo = new EFSupplierRepository();
        //List<Supplier> suppliers = await suplRepo.GetAllSuppliersAsync();
        HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/Supplier/") };
        List<Supplier>? suppliers = await client.GetFromJsonAsync<List<Supplier>>("");
        List<SelectListItem> items = new List<SelectListItem>();
        foreach(Supplier supplier in suppliers) {
            SelectListItem item = new SelectListItem();
            item.Text = supplier.SuplName;
            item.Value = supplier.SuplNo;
            items.Add(item);
        }
        return items;
    }
    public static async Task<List<SelectListItem>> GetItemCodes() {
        //IItemRepository itemRepo = new EFItemRepository();
        //List<Item> items = await itemRepo.GetAllItemsAsync();
        HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5290/api/Item/") };
        List<Item>? items = await client.GetFromJsonAsync<List<Item>>("");
        List<SelectListItem> listItems = new List<SelectListItem>();
        foreach(Item item in items) {
            SelectListItem listItem = new SelectListItem();
            listItem.Text = item.ItemDescription;
            listItem.Value = item.ItemCode;
            listItems.Add(listItem);
        }
        return listItems;
    }
}
