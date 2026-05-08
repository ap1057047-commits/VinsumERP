namespace ERP.Application.DTOs
{
    public class DocketDrsVehicleDto
    {
        public string DktNo { get; set; }
        public string DktDt { get; set; }
        public string BkgStn { get; set; }
        public string DlyStn { get; set; }
        public string ACTUALWEIGHT { get; set; }
        public string CHARGABLE_WEIGHT { get; set; }

        public string Route_CLN { get; set; }
        public string RT_CLN_FROM { get; set; }
        public string RT_CLN_TO { get; set; }
        public string RT_CLN_DT { get; set; }
        public string RT_CLN_TRK { get; set; }
        public string ROUTE_TCSNO { get; set; }

        public string DRS_NO { get; set; }
        public string DRS_FROM { get; set; }
        public string DRS_TO { get; set; }
        public string DRS_DATE { get; set; }
        public string DRS_TRK { get; set; }
        public string DRS_TCSNO { get; set; }
        public string DRS_CloseDt { get; set; }

        public string customer_name { get; set; }
    }
}
