namespace ERP.Application.DTOs
{
    public class DocketEntryInitResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public bool BookingAllowed { get; set; } = true;
        public bool IsOnlineDocketAllowed { get; set; }

        public List<DropdownItemDto> ServiceModes { get; set; } = new List<DropdownItemDto>();
        public List<DropdownItemDto> PaymentBases { get; set; } = new List<DropdownItemDto>();
        public List<DropdownItemDto> DeliveryBranches { get; set; } = new List<DropdownItemDto>();
        public List<DropdownItemDto> ReturnCustomers { get; set; } = new List<DropdownItemDto>();
        public List<DropdownItemDto> PackingTypes { get; set; } = new List<DropdownItemDto>();
        public List<DropdownItemDto> MaterialTypes { get; set; } = new List<DropdownItemDto>();

    }

    public class DropdownSqlDto
    {
        public string? CODE { get; set; }
        public string? TEXT { get; set; }
        public string? VAL { get; set; }
    }

    public class OnlineDocketResponse
    {
        public string NextDocketNumber { get; set; }
    }

    public class InvoiceDetailDto
    {
        public string InvoiceNo { get; set; }
        public string EWayBill { get; set; }
        public string EWayBillDate { get; set; }
        public string Date { get; set; } // Invoice Date
        public string Value { get; set; } // Invoice Value
        public string ConsignorPartNo { get; set; }
        public string ConsigneePartNo { get; set; }
        public string Qty { get; set; } // ItemQty
        public string ItemSkuId { get; set; }
        public string PalletId { get; set; }
        public string PalletQty { get; set; }
        public string AsnNumber { get; set; }
    }

    public class CftDetailDto
    {
        public string Height { get; set; }
        public string Length { get; set; }
        public string Breath { get; set; }
        public string CftAmount { get; set; }
        public string Packages { get; set; }
        public string CftWeight { get; set; }
    }

    public class PackagingDetailDto
    {
        // Corresponds to DWBPackaging table insertion
        public string KitId { get; set; }
        public string ProductType { get; set; }
        public string Quantity { get; set; }
        public string ActualWeight { get; set; }
        public string ChargingWeight { get; set; }
        public string Description { get; set; }
    }

    public class ProductDetailDto
    {
        public string ProductType { get; set; }
        public string KitId { get; set; } // txtKitID (split value)
        public string Quantity { get; set; }
        public string Remarks { get; set; } // Packaging remarks

        // Hidden Fields
        public string MasterKitId { get; set; } // hdnKitID
        public string FlowId { get; set; }      // hdnFlowid
        public string KitQuantity { get; set; } // hdnKitQuantity

        // Short/Extra items
        public string Short { get; set; }       // txtShort
        public string Extra { get; set; }       // txtExtra
    }

    public class SaveDocketResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string GeneratedDocketNo { get; set; }
    }

}
