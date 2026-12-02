using System.Transactions;

namespace CI.Server.Plugins.SFC.WS
{
    public class TransactionProvider
    {
        public static TransactionScope GetTransaction()
        {
            TransactionOptions options = new TransactionOptions();
            //设置事务等级
            options.IsolationLevel = IsolationLevel.ReadCommitted;
            TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required, options);

            return transactionScope;
        }


        public static TransactionScope GetTransactionAsync()
        {
            TransactionOptions options = new TransactionOptions();
            //设置事务等级
            options.IsolationLevel = IsolationLevel.ReadCommitted;
            TransactionScope transactionScope = new TransactionScope(TransactionScopeOption.Required, options, TransactionScopeAsyncFlowOption.Enabled);

            return transactionScope;
        }

    }
}
