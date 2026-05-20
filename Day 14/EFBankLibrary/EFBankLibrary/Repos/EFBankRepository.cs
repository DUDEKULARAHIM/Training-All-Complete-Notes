using System;
using EFBankLibrary.Models;
namespace EFBankLibrary.Repos;
public class EFBankRepository : IBankRepository {
    CTSBankDBContext context = new CTSBankDBContext();
    public void AddAccount(SBAccount account) {
        try {
            context.SBAccounts.Add(account);
            context.SaveChanges();
        }
        catch(Exception ex) {
            throw new BankException(ex.Message);
        }
    }
    public void DepositAmount(string accNo, decimal amt) {
        try {
            SBTransaction transaction = new SBTransaction();
            transaction.AccountNumber = accNo;
            transaction.TransactionDate = DateTime.Now;
            transaction.Amount = amt;
            transaction.TransactionType = "D";
            context.SBTransactions.Add(transaction);
            SBAccount account = GetAccount(accNo);
            account.CurrentBalance += amt;
            context.SaveChanges();
        }
        catch(Exception ex) {
            throw new BankException(ex.Message);
        }
    }
    public SBAccount GetAccount(string accNo) {
        try {
            SBAccount account = (from acc in context.SBAccounts where acc.AccountNumber == accNo select acc).First();
            return account;
        }
        catch {
            throw new BankException("No such A/C #");
        }
    }
    public List<SBAccount> GetAllAccounts() {
        List<SBAccount> accounts = context.SBAccounts.ToList();
        return accounts;
    }
    public List<SBTransaction> GetTransactions(string accNo) {
        List<SBTransaction> transactions = (from tr in context.SBTransactions where tr.AccountNumber == accNo select tr).ToList();
        return transactions;
    }
    public void WithdrawAmount(string accNo, decimal amt) {
        SBAccount account = GetAccount(accNo);
        if (account.CurrentBalance >= amt) {
            try {
                SBTransaction transaction = new SBTransaction();
                transaction.AccountNumber = accNo;
                transaction.TransactionDate = DateTime.Now;
                transaction.Amount = amt;
                transaction.TransactionType = "W";
                context.SBTransactions.Add(transaction);            
                account.CurrentBalance -= amt;
                context.SaveChanges();
            }
            catch(Exception ex) {
                throw new BankException(ex.Message);
            }
        }
        else {
            throw new BankException("Cannot withdraw. Insufficient funds");
        }
    }
}
 
 