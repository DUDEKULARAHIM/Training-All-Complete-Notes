using System;
using EFPurchaseOrderLibrary.Models;
using EFPurchaseOrderLibrary.Repos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace PurchaseOrderMvcApp.Helpers;

public class POHelper {
    public static async Task<List<SelectListItem>> GetSuplNos() {
        ISupplierRepository suplRepo = new EFSupplierRepository();
        List<Supplier> suppliers = await suplRepo.GetAllSuppliersAsync();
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
        IItemRepository itemRepo = new EFItemRepository();
        List<Item> items = await itemRepo.GetAllItemsAsync();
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
