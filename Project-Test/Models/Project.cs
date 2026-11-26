using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Project_Test.Models
{
    public class Project
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        public string Title { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Owner { get; set; } = "Noe";
        public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);
        public DateTime ReceivedDate { get; set; } = DateTime.Today.AddDays(-30);
        public string Status { get; set; } = "Berjalan"; // Berjalan | Selesai
        public bool IsShared { get; set; }               // true = proyek dibagikan
        public string Code { get; set; } = "AB12CD34";   // kode gabung 8 karakter
        public string Notes { get; set; } = string.Empty;
        public decimal TotalCost { get; set; }           // total biaya (Rp)
        public decimal PaidAmount { get; set; }          // sudah dibayar (Rp)
        public decimal Remaining => TotalCost - PaidAmount;
        public bool IsCompleted => Status == "Selesai";
        public List<ProgressStep> ProgressSteps { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
    }
}
