using System;
using System.Collections.Generic;
using System.Text;

namespace Project_Test.Models
{
    public class ProgressStep
    {
        public int Number { get; set; }              // 1, 2, 3, 4, ...
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public string PhotoName { get; set; } = "foto-progres.jpg";
        public string Link { get; set; } = "https://stonepoint.app/bukti/checkout";
    }
}
