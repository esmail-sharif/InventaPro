using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.DAL
{
    public interface IAccountingDAL
    {
        int CreateAccountingTransaction(string transactionType, string referenceType, int referenceID,
            List<JournalEntryData> entries, string description = null, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null);
        decimal GetAccountBalance(int accountID);
        int GetAccountIDByCode(string accountCode);
        int? TryGetAccountIDByCode(string accountCode);
        bool VoidTransaction(int transactionID);
        int? GetTransactionIdByReference(string referenceType, int referenceID);
        DateTime? GetTransactionDate(int transactionID);
        List<JournalEntryData> GetJournalEntriesByTransactionId(int transactionID);
        bool GetTransactionInfo(int transactionID, out string transactionType, out string referenceType, out int referenceID, out string description);
        bool HasReversingTransaction(int originalTransactionID);
        int CreateReversingTransaction(int originalTransactionID, DateTime? reversalDate = null);
        bool HasTransactionByReference(string referenceType, int referenceID);
    }
}
