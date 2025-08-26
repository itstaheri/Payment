using Microsoft.EntityFrameworkCore;
using Tr.Domain.Repositories.Read;
using Tr.Infrastrucure.Persistence.Database;

namespace Infrastructure.Repositories.Transaction;

public class TransactionWriteRepository(TransactionDBContext context) :
    WriteRepository<global::Transaction,long>(context), 
    ITransactionWriteRepository 
{
   
}