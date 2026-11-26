using System;
using System.Collections.Generic;
using System.Text;

namespace Project_Test.Models
{
    public class Comment
    {
        public string Author { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Pemilik | Klien | Penonton
        public DateTime Date { get; set; } = DateTime.Now;
        public string Text { get; set; } = string.Empty;
    }
}
