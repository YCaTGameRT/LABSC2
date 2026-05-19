using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABCS2.Models {
    public class MusicAlbum : Media {
        public string Artist { get; set; } = string.Empty;
        public int TrackCount { get; set; }

        public override string ToCsvRow() {
            return $"MusicAlbum|{Title}|{Author}|{YearPublished}|{IsAvailable}|{Artist}|{TrackCount}";
        }
    }
}
