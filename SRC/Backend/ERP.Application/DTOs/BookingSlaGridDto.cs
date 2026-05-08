using Microsoft.EntityFrameworkCore;

namespace ERP.Application.DTOs
{
    public class BookingSlaGridDto
    {
        public string CNOR_CODE { get; set; }
        public string CNOR_CONTACT_NAME { get; set; }
        public string CNOR_CONTACT_DESG { get; set; }
        public string CNOR_CONTACT_EMAIL { get; set; }
        public string CNOR_CONTACT_MOBILE { get; set; }
        public string BKG_BRANCH { get; set; }
        public string DLY_BRANCH { get; set; }
        public string CNEE_CODE { get; set; }
        public string CNEE_CONTACT_NAME { get; set; }
        public string CNEE_CONTACT_DESG { get; set; }
        public string CNEE_CONTACT_EMAIL { get; set; }
        public string CNEE_CONTACT_MOBILE { get; set; }
        public decimal BKG_WEIGHT { get; set; }
        public int FTL_TAT_DAYS { get; set; }
        public decimal FTL_BIZ_WEIGHT { get; set; }
        public int PTL_TAT_DAYS { get; set; }
        public decimal PTL_BIZ_WEIGHT { get; set; }
        public int EXPRESS_TAT_DAYS { get; set; }
        public decimal EXPRESS_BIZ_WEIGHT { get; set; }
        public int AIR_TAT_DAYS { get; set; }
        public decimal AIR_BIZ_WEIGHT { get; set; }
        public int TRAIN_TAT_DAYS { get; set; }
        public decimal TRAIN_BIZ_WEIGHT { get; set; }
        public int WH_STOCK_DAYS { get; set; }
        public decimal WH_ARE_REQUIRED { get; set; }
        public string PAYMENT_MODE_BOD { get; set; }
        public string PAYMENT_MODE_TBB { get; set; }
        public string PAYMENT_MODE_COD { get; set; }
        public int PAYMENT_DAYS { get; set; }
        public string REMARKS { get; set; }
    }
}
