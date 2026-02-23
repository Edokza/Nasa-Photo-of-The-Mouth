using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NasaPhoto.Domain
{
    public class Apod
    {
        public string? Title { get; set; }
        public string? Explanation { get; set; }
        public string? Url { get; set; }
        public string? HdUrl { get; set; }
        public string? Media_Type { get; set; }
        public DateTime Date { get; set; }
        public string? Copyright { get; set; }
    }
}
