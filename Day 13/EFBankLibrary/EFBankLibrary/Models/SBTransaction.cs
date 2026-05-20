using System;
using System.Collections.Generic;

namespace EFBankLibrary.Models;

public partial class SBTransaction
{
    public int TransactionId { get; set; }

    public DateTime? TransactionDate { get; set; }

    public string? AccountNumber { get; set; }

    public decimal? Amount { get; set; }

    public string? TransactionType { get; set; }

    public virtual SBAccount? AccountNumberNavigation { get; set; }
}
