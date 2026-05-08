namespace ERP.Application.DTOs
{
    public class CsCodeRequestInitDto
    {
        public string RequestDate { get; set; }
        public string RequestBranch { get; set; }
        public List<CsCodeBranch> Branches { get; set; } = new();
        public List<StateDto> States { get; set; } = new();
    }

    public class CsCodeBranch
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class FreightBasisDropdown
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

}
