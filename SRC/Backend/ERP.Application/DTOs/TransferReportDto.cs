using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class TransferReportDto
    {
        // Aliased from DISTINCT(A.Request_No)
        public int? RequestNo { get; set; }
        public string? LrNo { get; set; }
        public int? FromCustomer { get; set; }
        public string? FromCustName { get; set; } // CNOR.CUSTOMER_NAME
        public int? ToCustomer { get; set; }
        public string? ToCustName { get; set; } // CNEE.CUSTOMER_NAME
        public string? InvoiceNo { get; set; }
        public string? PartName { get; set; } // B.PART_NAME
        public string? FlowId { get; set; } // B.FLOW_ID
        public int? Qty { get; set; } // B.QTY
        public string? KitType { get; set; } // KM.KIT_TYPE
        public string? OnDate { get; set; } // formatted(A.On_date,'dd-MMM-yyy')
        public string? TransferOutDate { get; set; } // FORMAT(A.TRANSFER_OUT_DATE,'dd-MMM-yyy')
        public string? TransporterName { get; set; }
        public string? RefPoNo { get; set; }
    }

    public class IssueReportDto
    {
        public int? RequestNo { get; set; }
        public int? FromCustomer { get; set; }
        public string? FromCustName { get; set; } // CNOR.CUSTOMER_NAME
        public int? ToCustomer { get; set; }
        public string? ToCustName { get; set; } // CNEE.CUSTOMER_NAME
        public string? Date { get; set; } // format(A.ON_DATE,'dd-MMM-yyy')
        public string? ReferenceNo { get; set; } // A.REFERENCE_NO
        public int? Qty { get; set; } // B.QTY
        public string? PartName { get; set; } // B.PART_NAME
        public string? FlowId { get; set; } // B.FLOW_ID
        public int? RpeKitId { get; set; } // C.RPE_KIT_ID
    }
}
