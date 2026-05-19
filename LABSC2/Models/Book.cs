using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace LABCS2.Models {
    public class Book : Media {
        public int PageCount { get; set; }
        public string Genre { get; set; } = string.Empty;

        public override string ToCsvRow() {
            return $"Book|{Title}|{Author}|{YearPublished}|{IsAvailable}|{PageCount}|{Genre}";
        }
    }
}
