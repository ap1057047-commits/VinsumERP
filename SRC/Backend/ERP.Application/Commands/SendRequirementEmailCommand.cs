namespace ERP.Application.Commands
{
    public class SendRequirementEmailCommand
    {
        public string Requirement { get; set; }
        public string ReasonRequirement { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string RequestRaisedBy { get; set; }
        public string BranchCode { get; set; }
    }
}