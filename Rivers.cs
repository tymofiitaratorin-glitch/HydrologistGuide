using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HydrologistGuide.Models
{
    public class River : WaterObject
    {
        private static readonly List<string> list = new List<string>();

        public double Length { get; set; }

        public double AnnualFlow { get; set; }

        public double BasinArea { get; set; }

        public string Country { get; set; } = "";

        public string MouthType { get; set; } = "";

        public List<string> Tributaries { get; set; }
            = list;
    }
}
