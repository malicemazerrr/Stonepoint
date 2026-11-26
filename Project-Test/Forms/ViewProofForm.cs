using Project_Test.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project_Test
{
    public partial class ViewProofForm : Form
    {
        private readonly ProgressStep _step;
        public ViewProofForm() : this(new ProgressStep()) { }

        // Form ini menerima 1 kartu progres yang link "Lihat bukti"-nya diklik
        public ViewProofForm(ProgressStep step)
        {
            _step = step;
            InitializeComponent();

            Text = "Stonepoint — Lihat Bukti";

            lblTitle.Text = _step.Title;
            lblDate.Text = _step.Date.ToString("dd MMM yyyy, HH.mm",
                new System.Globalization.CultureInfo("id-ID"));

            bool hasPhoto = !string.IsNullOrWhiteSpace(_step.PhotoName);
            bool hasLink = !string.IsNullOrWhiteSpace(_step.Link);

            // Foto: tampilkan panel foto; kalau ada nama file, tampilkan namanya di tengah panel
            pnlPhoto.Visible = hasPhoto;
            if (hasPhoto)
                lblPhoto.Text = _step.PhotoName;

            // Link: tampilkan baris link; posisinya di bawah foto kalau ada foto, di atas kalau tidak
            pnlLinkRow.Visible = hasLink;
            if (hasLink)
            {
                lnkUrl.Text = _step.Link;
                pnlLinkRow.Location = new Point(24, hasPhoto ? 536 : 100);
            }

            int height = 84 + 69; // header + footer
            if (hasPhoto) height += 440; // foto 420 + jarak bawah 20
            if (hasLink) height += 52;   // baris link 36 + jarak atas 16
            Size = new Size(720, height);
            pnlFooter.Location = new Point(0, height - 69);

            btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnTutup.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            lnkUrl.LinkClicked += (_, _) => OpenLink();
            btnCopyLink.Click += (_, _) => CopyLink();
        }

        private void OpenLink()
        {
            // Buka URL di browser default
            Process.Start(new ProcessStartInfo
            {
                FileName = _step.Link,
                UseShellExecute = true
            });
        }

        private void CopyLink()
        {
            Clipboard.SetText(_step.Link);
            MessageBox.Show("Link disalin ke clipboard.", "Stonepoint",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
