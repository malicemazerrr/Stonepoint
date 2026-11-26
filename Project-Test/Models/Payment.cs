using System;
using System.Collections.Generic;
using System.Text;

namespace Project_Test.Models
{
    public class Payment
    {
        public string Type { get; set; } = "Pelunasan"; // DP | Pelunasan
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string ProofFile { get; set; } = string.Empty;
    }
}
