using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;

namespace ERP.Domain.Entities
{
    // Internal class representing CM_ERP_MESSAGE table
    public class CM_ERP_MESSAGE
    {
        public int DIV_CODE { get; set; }          // DIV_CODE (NUMBER)
        public string? APP_NAME { get; set; }       // APP_NAME (VARCHAR2)
        public int ID { get; set; }               // ID (NUMBER)
        public string? DISPLAY_MESSAGE { get; set; }// DISPLAY_MESSAGE (VARCHAR2)
        public string? VALID { get; set; }         // VALID (VARCHAR2)
    }
}

