using System;
using EFBankLibrary.Models;

namespace EFBankLibrary.Repos;

public interface IBankRepository
{
    void AddAccount(SBAccount account);
    SBAccount GetAccount(string accno);
    List<SBAccount> GetAllAccounts();
    void DepositAmount(string accno, decimal amt);
    void WithdrawAmount(string accno, decimal amt);
    List<SBTransaction> GetTransactions(string accno);
}
