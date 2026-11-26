using Project_Test.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project_Test
{
    public partial class UpdateProgressForm : Form
    {
        private readonly Project _p;
        private string _photoName = "";
        public UpdateProgressForm() : this(new Project()) { }

        // Form ini menerima proyek yang sedang dibuka di Detail
        public UpdateProgressForm(Project p)
        {
            _p = p;
            InitializeComponent();

            Text = "Stonepoint — Update Progres";

            dtDate.Value = DateTime.Now;

            btnPhoto.Click += (_, _) => PickPhoto();
            btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (_, _) => Save();
        }

        private void PickPhoto()
        {
            using var dlg = new OpenFileDialog { Filter = "Gambar|*.jpg;*.jpeg;*.png" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            _photoName = Path.GetFileName(dlg.FileName);
            lblPhoto.Text = _photoName;
            lblPreview.Text = "Preview: " + _photoName;
        }

        private void Save()
        {
            // Sembunyikan pesan error lama dulu
            lblTitleError.Visible = false;
            lblDetailError.Visible = false;
            lblLinkError.Visible = false;

            // Validasi — tampilkan SEMUA error sekaligus
            // (jangan return per field: kalau return di error pertama, hanya 1 pesan yang muncul)
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { lblTitleError.Visible = true; ok = false; }
            if (string.IsNullOrWhiteSpace(txtDetail.Text)) { lblDetailError.Visible = true; ok = false; }
            // Link opsional — tapi kalau diisi, harus diawali http:// atau https://
            string link = txtLink.Text.Trim();
            if (link.Length > 0 && !link.StartsWith("http://") && !link.StartsWith("https://"))
            {
                lblLinkError.Visible = true;
                ok = false;
            }
            if (!ok) return;

            // Nomor tahap baru = nomor terbesar yang sudah ada + 1
            int nextNumber = _p.ProgressSteps.Count == 0
                ? 1
                : _p.ProgressSteps.Max(s => s.Number) + 1;

            _p.ProgressSteps.Add(new ProgressStep
            {
                Number = nextNumber,
                Title = txtTitle.Text.Trim(),
                Description = txtDetail.Text.Trim(),
                Date = dtDate.Value,
                PhotoName = _photoName,
                Link = link
            });

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
