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
    public partial class AddPaymentForm : Form
    {
        private readonly Project _p;
        private string _photoName = "";

        public AddPaymentForm() : this(new Project()) { }

        // Form ini menerima proyek yang sedang dibuka di Detail
        public AddPaymentForm(Project p)
        {
            _p = p;
            InitializeComponent();

            Text = "Stonepoint — Catat Pembayaran";

            // Tanggal pembayaran default hari ini 
            // Tabel Pembayaran hanya menampilkan tanggal ("dd MMM yyyy"), jadi Today sudah cukup.
            dtDate.Value = DateTime.Today;

            // Sisa tagihan di kartu kanan dihitung dari proyek yang sedang dibuka
            // (untuk Website Toko Nusa: Rp12.000.000 - Rp9.000.000 = Rp3.000.000),
            // lalu berkurang live begitu Jumlah diketik.
            UpdateRemaining();
            txtAmount.TextChanged += (_, _) => UpdateRemaining();

            btnPhoto.Click += (_, _) => PickPhoto();
            btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (_, _) => Save();
        }

        private static decimal Parse(Control t) => decimal.TryParse(t.Text, out var v) ? v : 0;

        private void UpdateRemaining()
        {
            decimal sisa = _p.Remaining - Parse(txtAmount);
            if (sisa < 0) sisa = 0; // jangan tampil negatif kalau Jumlah melebihi sisa tagihan
            lblRemainingValue.Text = Store.FormatRupiah(sisa);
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
            // Sembunyikan pesan error lama dulu (frame "Catat Pembayaran Empty" di Figma)
            lblAmountError.Visible = false;
            decimal amount = Parse(txtAmount);
            if (amount <= 0)
            {
                lblAmountError.Visible = true;
                return;
            }

            _p.Payments.Add(new Payment
            {
                Type = rbDP.Checked ? "DP" : "Pelunasan",
                Amount = amount,
                Date = dtDate.Value,
                ProofFile = _photoName
            });

            // PENTING: PaidAmount itu field tersimpan, bukan dihitung otomatis dari Payments.
            // Kalau baris ini lupa, baris pembayaran baru memang muncul di tabel,
            // tapi ringkasan "Sudah dibayar / Sisa tagihan" di Detail tidak berubah.
            _p.PaidAmount += amount;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
