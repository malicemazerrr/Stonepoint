using Project_Test.Data;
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
    public partial class NewProjectForm : Form
    {
        public Project? CreatedProject { get; private set; }

        public NewProjectForm()
        {
            InitializeComponent();

            Text = "Stonepoint — Proyek Baru";

            // Nilai awal tanggal (relatif terhadap hari ini, seperti data contoh lain)
            dtReceived.Value = DateTime.Today;
            dtDeadline.Value = DateTime.Today.AddDays(30);

            // Sisa tagihan berubah otomatis saat Total / DP diketik
            txtTotal.TextChanged += (_, _) => UpdateRemaining();
            txtDP.TextChanged += (_, _) => UpdateRemaining();

            btnPhoto.Click += (_, _) => PickPhoto();
            btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (_, _) => Save();
        }

        private void PickPhoto()
        {
            using var dlg = new OpenFileDialog { Filter = "Gambar|*.jpg;*.jpeg;*.png" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            lblPhoto.Text = Path.GetFileName(dlg.FileName);
            lblPreview.Text = "Preview: " + Path.GetFileName(dlg.FileName);
        }

        // HopeTextBox turunan dari TextBox, jadi parameter TextBox biasa sudah cukup
        private static decimal Parse(Control t) => decimal.TryParse(t.Text, out var v) ? v : 0;


        private void UpdateRemaining()
        {
            lblRemaining.Text = Store.FormatRupiah(Parse(txtTotal) - Parse(txtDP));
        }

        private void Save()
        {
            // Sembunyikan pesan error lama dulu (frame "Proyek baru Empty" di Figma)
            lblTitleError.Visible = false;
            lblClientError.Visible = false;
            lblTotalError.Visible = false;
            lblDeadlineError.Visible = false;

            // Validasi — tampilkan SEMUA error sekaligus, seperti frame "Proyek baru Empty" di Figma
            // (jangan return per field: kalau return di error pertama, hanya 1 pesan yang muncul)
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { lblTitleError.Visible = true; ok = false; }
            if (string.IsNullOrWhiteSpace(txtClient.Text)) { lblClientError.Visible = true; ok = false; }
            if (Parse(txtTotal) <= 0) { lblTotalError.Visible = true; ok = false; }
            if (dtDeadline.Value.Date < dtReceived.Value.Date) { lblDeadlineError.Visible = true; ok = false; }
            if (!ok) return;

            CreatedProject = new Project
            {
                Title = txtTitle.Text.Trim(),
                Client = txtClient.Text.Trim(),
                Notes = txtNotes.Text.Trim(),
                ReceivedDate = dtReceived.Value.Date,
                Deadline = dtDeadline.Value.Date,
                TotalCost = Parse(txtTotal),
                PaidAmount = Parse(txtDP),
                Status = "Berjalan",
                // Kode unik 8 karakter, supaya tidak duplikat "AB12CD34" milik proyek contoh
                Code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            };
            // Proyek baru langsung punya 1 langkah progres, seperti data contoh lain
            CreatedProject.ProgressSteps.Add(new ProgressStep
            {
                Number = 1,
                Title = "Proyek dimulai",
                Description = "Proyek dibuat.",
                Date = DateTime.Now
            });

            Store.MyProjects.Insert(0, CreatedProject);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
