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
    public partial class EditProjectForm : Form
    {
        private readonly Project _p;

        // Konstruktor tanpa parameter — WAJIB ada supaya Designer bisa membuka form ini.
        // Tanpa ini, setelah paste kode Langkah 7, Designer akan error ("no parameterless
        // constructor") kalau kamu buka lagi formnya untuk betulkan layout.
        // Konstruktor ini hanya dipakai Designer; saat dibuka dari Detail, yang dipakai
        // konstruktor berparameter di bawah ini.
        public EditProjectForm() : this(new Project()) { }

        // Form ini menerima proyek yang sedang diedit — semua field diisi dari _p
        public EditProjectForm(Project p)
        {
            _p = p;
            InitializeComponent();

            Text = "Stonepoint — Ubah Proyek";

            // Isi semua field dari data proyek lama
            txtCode.Text = _p.Code;
            cmbStatus.SelectedItem = _p.Status;
            txtTitle.Text = _p.Title;
            txtClient.Text = _p.Client;
            txtNotes.Text = _p.Notes;
            dtReceived.Value = _p.ReceivedDate < DateTimePicker.MinDateTime ? DateTime.Today : _p.ReceivedDate;
            dtDeadline.Value = _p.Deadline < DateTimePicker.MinDateTime ? DateTime.Today.AddDays(30) : _p.Deadline;
            txtTotal.Text = _p.TotalCost.ToString("0");
            txtDP.Text = _p.PaidAmount.ToString("0");

            // Sisa tagihan berubah otomatis saat Total / DP diketik
            txtTotal.TextChanged += (_, _) => UpdateRemaining();
            txtDP.TextChanged += (_, _) => UpdateRemaining();
            UpdateRemaining();

            btnCopyCode.Click += (_, _) =>
            {
                Clipboard.SetText(_p.Code);
                MessageBox.Show("Kode " + _p.Code + " disalin.", "Stonepoint");
            };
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

        // HopeTextBox (ReaLTaiizor) TIDAK turunan TextBox — jadi parameternya Control, bukan TextBox
        // (pakai TextBox di sini akan error CS1503 saat build, seperti di Proyek Baru)
        private static decimal Parse(Control t) => decimal.TryParse(t.Text, out var v) ? v : 0;

        private void UpdateRemaining()
        {
            lblRemaining.Text = Store.FormatRupiah(Parse(txtTotal) - Parse(txtDP));
        }

        private void Save()
        {
            // Sembunyikan pesan error lama dulu (frame "Ubah Proyek Error" di Figma)
            lblTitleError.Visible = false;
            lblClientError.Visible = false;
            lblTotalError.Visible = false;
            lblDeadlineError.Visible = false;

            // Validasi — tampilkan SEMUA error sekaligus, seperti frame "Ubah Proyek Error" di Figma
            // (jangan return per field: kalau return di error pertama, hanya 1 pesan yang muncul)
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { lblTitleError.Visible = true; ok = false; }
            if (string.IsNullOrWhiteSpace(txtClient.Text)) { lblClientError.Visible = true; ok = false; }
            if (Parse(txtTotal) <= 0) { lblTotalError.Visible = true; ok = false; }
            if (dtDeadline.Value.Date < dtReceived.Value.Date) { lblDeadlineError.Visible = true; ok = false; }
            if (!ok) return;

            // Simpan kembali ke objek proyek yang sama (tidak dibuat baru — Kode dan progresnya tetap)
            _p.Title = txtTitle.Text.Trim();
            _p.Client = txtClient.Text.Trim();
            _p.Notes = txtNotes.Text.Trim();
            _p.ReceivedDate = dtReceived.Value.Date;
            _p.Deadline = dtDeadline.Value.Date;
            _p.TotalCost = Parse(txtTotal);
            _p.PaidAmount = Parse(txtDP);
            _p.Status = cmbStatus.SelectedItem?.ToString() ?? _p.Status;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void EditProjectForm_Load(object sender, EventArgs e)
        {

        }
    }
}
