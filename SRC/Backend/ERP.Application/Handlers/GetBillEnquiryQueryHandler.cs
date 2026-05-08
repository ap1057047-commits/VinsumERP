using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

public class GetBillEnquiryQueryHandler : IRequestHandler<GetBillEnquiryQuery, List<BillEnquiryResultDto>>
{
    private readonly classTransConnection _oper;

    public GetBillEnquiryQueryHandler(IConfiguration configuration)
	{
		_oper = new classTransConnection(configuration);
	}

    public Task<List<BillEnquiryResultDto>> Handle(GetBillEnquiryQuery request, CancellationToken cancellationToken)
    {
        string sql = @"SELECT DD.DWBNO as [Dkt No],DD.DWB_DATE as [Dkt date],DD.ORIGIN as [Origin],
                       DD.DESTINATION as [Destination],cus.CUSTOMER_NAME as [CNor Name],
                       cust.CUSTOMER_NAME as [CNee Name],DD.ACTUALWEIGHT,DD.CHARGABLE_WEIGHT
                       FROM DWB_DATA DD
                       JOIN BillDetail BD ON BD.DWBNO=DD.DWBNO
                       join customer cus on cus.CUSTOMER_CODE=dd.SHIPPER_CODE
                       join customer cust on cust.CUSTOMER_CODE=dd.CONSIGNEE_CODE
                       WHERE BD.GroupInvNumber='" + request.BillNo + "'";

        DataSet ds = _oper.getDataSet(sql);

        List<BillEnquiryResultDto> result = new List<BillEnquiryResultDto>();

        if (ds.Tables.Count > 0)
        {
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                result.Add(new BillEnquiryResultDto
                {
                    Dkt_No = row["Dkt No"].ToString(),
                    Dkt_date = row["Dkt date"].ToString(),
                    Origin = row["Origin"].ToString(),
                    Destination = row["Destination"].ToString(),
                    CNor_Name = row["CNor Name"].ToString(),
                    CNee_Name = row["CNee Name"].ToString(),
                    ACTUALWEIGHT = row["ACTUALWEIGHT"].ToString(),
                    CHARGABLE_WEIGHT = row["CHARGABLE_WEIGHT"].ToString()
                });
            }
        }

        ds.Clear();
        return Task.FromResult(result);
    }
}
