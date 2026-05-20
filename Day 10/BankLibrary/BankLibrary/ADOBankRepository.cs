using System;
using Microsoft.Data.SqlClient;
using System.Transactions;
using Azure.Core;
using System.Security.Cryptography.Pkcs;
using System.Reflection.Metadata;
namespace BankLibrary;
public class ADOBankRepository : IBankRepository {
    SqlConnection connection;
    SqlCommand command;
    public ADOBankRepository() {
        connection = new SqlConnection();
        connection.ConnectionString = @"data source=LTIN719146\SQLEXPRESS; database=CTSBankDB; integrated security=true; trust server certificate=true";
        command = new SqlCommand();
        command.Connection = connection;
    }
    public void AddAccount(SBAccount account) {
        command.CommandText = $"INSERT INTO SBAccount VALUES({account.AccountNumber}, '{account.CustomerName}', '{account.CustomerAddress}', {account.CurrentBalance})";
        connection.Open();
        command.ExecuteNonQuery();
        connection.Close();
    }
    public void DepositAmount(string accno, decimal amt) {
        using (connection) {
            using(TransactionScope scope = new TransactionScope()) {
                command.CommandText = "INSERT INTO SBTransaction VALUES(@TRDATE, @ACCNO, @AMT, @TRTYPE)";
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@TRDATE", DateTime.Now);
                command.Parameters.AddWithValue("@ACCNO", accno);
                command.Parameters.AddWithValue("@AMT", amt);
                command.Parameters.AddWithValue("@TRTYPE", "D");
                connection.Open();
                command.ExecuteNonQuery();
                command.CommandText = "UPDATE SBAccount SET CurrentBalance = CurrentBalance + @AMT WHERE AccountNumber = @ACCNO";
                command.ExecuteNonQuery();
                connection.Close();
                scope.Complete();
            }
        }
    }
    public SBAccount GetAccount(string accno) {
        command.CommandText = $"SELECT * FROM SBAccount WHERE AccountNumber = '{accno}'";
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        if (reader.HasRows) {
            reader.Read();
            SBAccount account = new SBAccount();
            account.AccountNumber = (string)reader["AccountNumber"];
            account.CustomerName = (string)reader["CustomerName"];
            account.CustomerAddress = (string)reader["CustomerAddress"];
            account.CurrentBalance = (decimal)reader["CurrentBalance"];
            connection.Close();
            return account;
        }
        else {
            connection.Close();
            throw new BankException("No such A/C #");
        }
    }

    public List<SBAccount> GetAllAccounts() {
        command.CommandText = "SELECT * FROM SBAccount";
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        List<SBAccount> accounts = new List<SBAccount>();
        while(reader.Read()) {
            SBAccount account = new SBAccount();
            account.AccountNumber = (string)reader["AccountNumber"];
            account.CustomerName = (string)reader["CustomerName"];
            account.CustomerAddress = (string)reader["CustomerAddress"];
            account.CurrentBalance = (decimal)reader["CurrentBalance"];
            accounts.Add(account);
        }
        connection.Close();
        return accounts;
    }
    public List<SBTransaction> GetTransactions(string accno) {
        command.CommandText = $"SELECT * FROM SBTransaction WHERE AccountNumber='{accno}'";
        connection.Open();
        SqlDataReader reader = command.ExecuteReader();
        List<SBTransaction> transactions = new List<SBTransaction>();
        if (reader.HasRows) {
            while(reader.Read()) {
                SBTransaction transaction = new SBTransaction();
                transaction.TransactionId = (int)reader["TransactionId"];
                transaction.TransactionDate = (DateTime)reader["TransactionDate"];
                transaction.AccountNumber = (string)reader["AccountNumber"];
                transaction.Amount = (decimal)reader["Amount"];
                transaction.TransactionType = (string)reader["TransactionType"];
                transactions.Add(transaction);
            }
            connection.Close();
            return transactions;
        }
        else {
            connection.Close();
            throw new BankException("No transactions for this A/C");
        }
    }
    public void WithdrawAmount(string accno, decimal amt) {
        SBAccount account = GetAccount(accno);
        if (account.CurrentBalance >= amt) {
            using (connection) {
                using(TransactionScope scope = new TransactionScope()) {
                    command.CommandText = "INSERT INTO SBTransaction VALUES(@TRDATE, @ACCNO, @AMT, @TRTYPE)";
                    command.Parameters.Clear();
                    command.Parameters.AddWithValue("@TRDATE", DateTime.Now);
                    command.Parameters.AddWithValue("@ACCNO", accno);
                    command.Parameters.AddWithValue("@AMT", amt);
                    command.Parameters.AddWithValue("@TRTYPE", "W");
                    connection.Open();
                    command.ExecuteNonQuery();
                    command.CommandText = "UPDATE SBAccount SET CurrentBalance = CurrentBalance - @AMT WHERE AccountNumber = @ACCNO";
                    command.ExecuteNonQuery();
                    connection.Close();
                    scope.Complete();
                }
            }
        }
        else {
            throw new BankException("Cannot withdraw. Insufficient funds");
        }
    }
}
