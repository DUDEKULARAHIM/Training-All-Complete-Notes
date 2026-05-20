using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace EFPurchaseOrderLibrary.Models;

[Table("PODetail")]
[PrimaryKey("PONo", "ItemCode")]
public class PODetail
{
    [Column(TypeName = "CHAR(4)")]
    [ForeignKey("PONoNavigation")]
    public string PONo { get; set; }
    [Column(TypeName = "CHAR(3)")]
    [ForeignKey("ItemCodeNavigation")]
    public string ItemCode { get; set; }
    public int Quantity { get; set; }

    public virtual POMaster? PONoNavigation { get; set; }
    public virtual Item? ItemCodeNavigation { get; set; }
}
