using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Common
{
    public class PagedResult<T>
    {
        public int PageNumber {  get; set; }
        public int PageSize { get; set;  }
        public int TotalRecords { get; set;  }
        public IEnumerable<T> Items { get; set; } = new List<T>();
    }
}
