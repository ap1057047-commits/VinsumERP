using System;

namespace ERP.Application.DTOs.Employee
{
    public class EmpQualDataDto
    {
        public string? QUL_ID { get; set; }        // PK of HRT_QUALIFICATION_MAST or Degree ID
        public string? DEGREE { get; set; }        // Name from HRM_QUALIFICATION_MAST
        public string? UNIVERSITY { get; set; }    // Name from HRM_UNIVERSITY_MAST
        public string? PASSED_YEAR { get; set; }
        public string? RANKS { get; set; }
        public string? MARKS { get; set; }
        public string? DOC_PATH { get; set; }
        public string? DOC_NAME { get; set; }
        public string? BOARD_ID { get; set; }      // ID for binding
        public string? DEGREE_ID { get; set; }     // ID for binding
    }
}
