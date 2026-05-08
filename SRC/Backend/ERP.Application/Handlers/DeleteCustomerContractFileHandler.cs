using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class DeleteCustomerContractFileHandler
    : IRequestHandler<DeleteCustomerContractFileQuery, bool>
    {
        private readonly ERPContext _db;

        public DeleteCustomerContractFileHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<bool> Handle(
            DeleteCustomerContractFileQuery request,
            CancellationToken ct)
        {
            string sql = $@"
            UPDATE CUSTOMER_CONTRACT_MASTER_NEW
            SET IMAGE_NAME=NULL,
                FILE_TYPE=NULL,
                FILE_PATH=NULL,
                MODIFY_BY='{request.UserCode}',
                MODIFY_DATE=GETDATE()
            WHERE CUSTOMER_CODE='{request.CustomerCode}'
              AND CONTRACT_NO='{request.ContractNo}'";

            await _db.Database.ExecuteSqlRawAsync(sql, ct);
            return true;
        }
    }
}
