using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FastagApiResponse
{
    public int Id { get; set; }

    public string? RequestId { get; set; }

    public string? ResTime { get; set; }

    public string? ResCode { get; set; }

    public string? ResMessage { get; set; }

    public string? WalletId { get; set; }

    public decimal? TxnAmt { get; set; }

    public DateTime? ReqTime { get; set; }

    public string? MerchantId { get; set; }

    public string? PartnerRefId { get; set; }

    public string? ReqSource { get; set; }

    public string? TxnMode { get; set; }

    public string? VehicleNo { get; set; }

    public string? Udf1 { get; set; }

    public string? Udf2 { get; set; }

    public string? Udf3 { get; set; }

    public string? Udf4 { get; set; }

    public string? Udf5 { get; set; }

    public string? LaneDirection { get; set; }

    public string? LaneId { get; set; }

    public string? TollPlazaId { get; set; }

    public DateTime? TxnPostedTime { get; set; }

    public string? TollPlazaName { get; set; }

    public string? TransactionType { get; set; }

    public string? VehicleCategory { get; set; }

    public string? VehicleDesc { get; set; }

    public string? Narration { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? ClosingBalance { get; set; }

    public string? TagId { get; set; }

    public string? OriginalTxnId { get; set; }

    public string? Tid { get; set; }

    public string? AcqId { get; set; }

    public string? TollPlazaType { get; set; }

    public DateTime? TollTxnDateTime { get; set; }

    public DateTime? TxnReconDate { get; set; }
}
