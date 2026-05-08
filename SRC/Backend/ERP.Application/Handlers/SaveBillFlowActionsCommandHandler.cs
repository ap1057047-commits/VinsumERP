using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;

public class SaveBillFlowActionsCommandHandler
    : IRequestHandler<SaveBillFlowActionsCommand, string>
{
    private readonly classTransConnection _tran;

    public SaveBillFlowActionsCommandHandler(IConfiguration configuration)
    {
        _tran = new classTransConnection(configuration);
    }

    public Task<string> Handle(
        SaveBillFlowActionsCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Request.Items == null || request.Request.Items.Count == 0)
            throw new Exception("No invoice selected.");

        _tran.TransactionBegin();

        try
        {
            foreach (var item in request.Request.Items)
            {
                // --- mandatory validation (backend enforced) ---
                if (string.IsNullOrWhiteSpace(item.FlowActionTaken) ||
                    string.IsNullOrWhiteSpace(item.ActionDate) ||
                    string.IsNullOrWhiteSpace(item.NewFlowDate) ||
                    string.IsNullOrWhiteSpace(item.Remarks) ||
                    string.IsNullOrWhiteSpace(item.Status))
                {
                    throw new Exception("Mandatory fields missing.");
                }

                // --- EXISTING RECORD CASE ---
                if (!string.IsNullOrWhiteSpace(item.CreatedOn))
                {
                    _tran.ExecuteNonQueryTrans(
                        @"INSERT INTO Bill_FlowActions_history
                          SELECT * FROM Bill_FlowActions
                          WHERE GROUPINVNUMBER='" + item.InvoiceNo + @"'");
                }

                // --- UPSERT ---
                _tran.ExecuteNonQueryTrans(
                    @"DELETE FROM Bill_FlowActions
                      WHERE GROUPINVNUMBER='" + item.InvoiceNo + @"'");

                _tran.ExecuteNonQueryTrans(
                    @"INSERT INTO Bill_FlowActions
                      (GROUPINVNUMBER, FLOW_ACTION_TAKEN, ACTION_DATE,
                       NEW_FLOW_DATE, REMARKS, STATUS, UPDATED_BY, UPDATED_ON)
                      VALUES
                      ('" + item.InvoiceNo + @"',
                       '" + item.FlowActionTaken + @"',
                       '" + item.ActionDate + @"',
                       '" + item.NewFlowDate + @"',
                       '" + item.Remarks + @"',
                       '" + item.Status + @"',
                       '" + request.Request.UpdatedBy + @"',
                       GETDATE())");
            }

            _tran.Transaction_Commit();
            _tran.ConnectionClose();

            return Task.FromResult("Flow actions updated successfully.");
        }
        catch
        {
            _tran.Transaction_Rollback();
            _tran.ConnectionClose();
            throw;
        }
    }
}
