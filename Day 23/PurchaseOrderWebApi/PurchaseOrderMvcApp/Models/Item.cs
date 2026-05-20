using System;

namespace PurchaseOrderMvcApp.Models;

public class Item
{
    public string ItemCode { get; set; }
    public string ItemDescription { get; set; }
    public decimal ItemRate { get; set; }
}
