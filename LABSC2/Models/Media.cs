using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABCS2.Models {
    public abstract class Media {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int YearPublished { get; set; }
        public bool IsAvailable { get; set; } = true;

        public abstract string ToCsvRow();
    }
}
