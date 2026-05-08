using MediatR;

namespace ERP.Application.Commands
{
    public class SaveDispatchedTCSCommand : IRequest<int>
    {
        public string DispatchMode { get; set; }
        public string CourierName { get; set; }
        public string CourierNo { get; set; }
        public string DispatchDate { get; set; }
        public string OriginBranch { get; set; }
        public string ToBranch { get; set; }
        public int UserCode { get; set; }
        public List<int> TcsNumbers { get; set; }
    }
     
}
