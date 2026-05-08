using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomerGSTQueryHandler : IRequestHandler<GetCustomerGSTQuery, List<CustomerDTO>>
    {
        private readonly ERPContext _context;

        public GetCustomerGSTQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDTO>> Handle(GetCustomerGSTQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.SearchQuery))
                return new List<CustomerDTO>();

            var customers = await _context.Database
                .SqlQueryRaw<CustomerDTO>(@"SELECT
                    -- ID Fields
                    T1.ID AS Id,
                    T1.CUSTOMER_CODE AS CustomerCode,
                    T1.OLD_CUSTOMER_CODE AS OldCustomerCode,

                    -- Core Details
                    T1.BRANCH AS Branch,
                    T1.CUSTOMER_NAME AS CustomerName,
                    T1.[TYPE] AS Type, -- [TYPE] uses brackets due to SQL reserved keyword
                    T1.PAN_NUMBER AS PanNumber,
                    T1.GSTIN AS Gstin,
                    T1.TAX_APPLICABLE AS TaxApplicable,

                    -- Location & Contact
                    T1.ADDRESS AS Address,
                    T1.CITY AS City,
                    T1.STATE AS State,
                    T1.PIN_CODE AS PinCode,
                    T1.COUNTRY AS Country,
                    T1.WEBSITE AS Website,

                    -- Contact 1
                    T1.DEALING_PERSON1 AS DealingPerson1,
                    T1.E_MAIL1 AS EMail1,
                    T1.LANDLINE_NO1 AS LandlineNo1,
                    T1.MOBILE_NO1 AS MobileNo1,

                    -- Contact 2
                    T1.DEALING_PERSON2 AS DealingPerson2,
                    T1.E_MAIL2 AS EMail2,
                    T1.LANDLINE_NO2 AS LandlineNo2,
                    T1.MOBILE_NO2 AS MobileNo2,

                    -- Status & Financial
                    T1.IsActive AS IsActive,
                    T1.BillPartyStatus AS BillPartyStatus,
                    T1.reg_status AS RegStatus,
                    T1.CFT AS Cft,
                    T1.FCM_Flag AS FcmFlag,
                    T1.CORP_CUST_CODE AS CorpCustCode,
                    T1.OutstaningMailFlag AS OutstaningMailFlag,
                    T1.CreditDays AS CreditDays,
                    T1.BILLING_BASE AS BillingBase,
                    T1.OEM_FLAG AS OemFlag,
                    T1.CONTROLLING_BRANCH AS ControllingBranch,
                    T1.FirstSufix AS FirstSufix,
                    T1.SecondSufix AS SecondSufix,
                    T1.RoundFlag AS RoundFlag,
                    T1.VendorCodeNew AS VendorCodeNew,

                    -- Employee/Sales Codes
                    T1.KAM_EMPLID AS KamEmplid,
                    T1.SALES_PERSON_EMPLID AS SalesPersonEmplid,
                    T1.MANAGER_EMPLID AS ManagerEmplid,
                    T1.DRS_ALLOW_FLAG AS DrsAllowFlag,
                    T1.Monthly_Contracted_Value AS MonthlyContractedValue,
                    T1.Monthly_Potential_value AS MonthlyPotentialValue,
                    T1.Company_Id AS CompanyId,
                    T1.Vndr_Code AS VndrCode,

                    -- Audit Fields
                    T1.Created_By AS CreatedBy,
                    T1.Created_On AS CreatedOn,
                    T1.Modified_By AS ModifiedBy,
                    T1.Modified_On AS ModifiedOn
                FROM
                    Customer T1
                where gstin='" + request.SearchQuery + "';")
                .ToListAsync(cancellationToken);

            return customers;
        }
    }
}
