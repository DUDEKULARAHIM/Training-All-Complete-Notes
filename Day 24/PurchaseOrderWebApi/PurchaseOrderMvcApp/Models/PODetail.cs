using System;

namespace PurchaseOrderMvcApp.Models;

public class PODetail
{
    public string PONo { get; set; }
    public string ItemCode { get; set; }
    public int Quantity { get; set; }
}
