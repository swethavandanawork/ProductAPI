using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Common
{
    public class BaseEntities
    {
        public int Id { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set;  }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set;
    }
}}
