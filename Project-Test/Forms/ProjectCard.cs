using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Project_Test.Models;
namespace Project_Test
{
    public partial class ProjectCard : UserControl
    {
        public event EventHandler? OpenClicked;
        public ProjectCard()
        {
            InitializeComponent();
            btnOpen.Click += (_, _) => OpenClicked?.Invoke(this, EventArgs.Empty);
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {

        }
        // Lebarkan kartu mengikuti grid (Dashboard fullscreen): garis aksen ikut
        // (Dock Top), judul boleh membungkus lebih lebar, BUKA + lencana Penonton
        // nempel kanan.
        public void SetCardWidth(int w)
        {
            if (w < 320) w = 320;
            Width = w;
            lblCardTitle.MaximumSize = new Size(w - 52, 36);
            btnOpen.Left = w - 26 - btnOpen.Width;
            lblCardRole.Left = w - 26 - lblCardRole.Width;
        }

        public void Bind(Project p, bool isShared)
        {
            lblCardTitle.Text = p.Title;
            lblCardClient.Text = isShared ? "Pemilik: " + p.Owner : "Klien: " + p.Client;
            lblCardDeadline.Text = "Deadline: " + p.Deadline.ToString("dd MMM yyyy",
                new System.Globalization.CultureInfo("id-ID"));
            lblCardStatus.Text = p.IsCompleted ? "✓ Selesai" : "● Berjalan";
            lblCardStatus.ForeColor = p.IsCompleted
                ? ColorTranslator.FromHtml("#0BBBA4")   // Selesai = teal/hijau
                : ColorTranslator.FromHtml("#4B1FE0");  // Berjalan = ungu
            pnlCardAccent.BackColor = p.IsCompleted
                ? ColorTranslator.FromHtml("#0BBBA4")
                : ColorTranslator.FromHtml("#4B1FE0");
            lblCardRole.Visible = isShared;
        }
    }
}
