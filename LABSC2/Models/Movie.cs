using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABCS2.Models {
    public class Movie : Media {
        public int Duration { get; set; }
        public string Director { get; set; } = string.Empty;

        public override string ToCsvRow() {
            return $"Movie|{Title}|{Author}|{YearPublished}|{IsAvailable}|{Duration}|{Director}";
        }
    }
}
