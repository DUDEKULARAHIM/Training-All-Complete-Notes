using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFPurchaseOrderLibrary.Models;

[Table("Item")]
public class Item
{
    [Key]
    [Column(TypeName = "CHAR(3)")]
    public string ItemCode { get; set; }
    [Required]
    [Column(TypeName = "VARCHAR(30)")]
    public string ItemDescription { get; set; }
    [Column(TypeName = "MONEY")]
    public decimal ItemRate { get; set; }

    public virtual ICollection<PODetail> PODetails { get; set; } = new List<PODetail>();
}
