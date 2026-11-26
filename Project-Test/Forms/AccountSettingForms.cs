using Project_Test.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project_Test
{
    public partial class AccountSettingsform : Form
    {
        public AccountSettingsform()
        {
            InitializeComponent();

            Text = "Stonepoint — Account Settings";

            // Isi awal dari Store (data demo: Noe / noe / noe@mail.com)
            txtName.Text = Store.CurrentUserName;
            txtUsername.Text = Store.CurrentUsername;
            txtEmail.Text = Store.CurrentEmail;

            // Revisi Poin 3: sapaan header dibaca dari Store (label1 yang terlihat).
            label1.Text = "Halo, " + Store.CurrentUserName;
            lblGreeting.Text = "Halo, " + Store.CurrentUserName;

            // Revisi Poin 1: kolom 640px tetap di tengah saat fullscreen.
            Resize += (_, _) => CenterContent();
            CenterContent();

            // Revisi: header punya 2 pasang sapaan+avatar (label1/hopeButton1
            // dan lblGreeting/btnProfileAvatar) — sembunyikan duplikatnya.
            lblGreeting.Visible = false;
            btnProfileAvatar.Visible = false;

            btnBack.Click += (_, _) => Close();

            btnSaveProfile.Click += (_, _) => SaveProfile();
            btnChangePassword.Click += (_, _) => ChangePassword();

            chkShowPassword.CheckedChanged += (_, _) =>
            {
                bool show = chkShowPassword.Checked;
                txtOldPassword.UseSystemPasswordChar = !show;
                txtNewPassword.UseSystemPasswordChar = !show;
                txtRepeatPassword.UseSystemPasswordChar = !show;
            };

            btnLogout.Click += (_, _) =>
            {
                if (MessageBox.Show("Keluar dari akun " + Store.CurrentUserName + "?", "Stonepoint",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                // Revisi: "Keluar" beneran menutup aplikasi (sebelumnya cuma
                // menutup form ini dan balik ke Dashboard).
                Application.Exit();
            };
        }

        // Revisi Poin 1: kolom 640px tetap di tengah saat fullscreen.
        private void CenterContent()
        {
            int x = (ClientSize.Width - pnlProfileCard.Width) / 2;
            if (x < 0) x = 0;
            pnlProfileCard.Left = x;
            pnlPasswordCard.Left = x;
            btnBack.Left = x;
            btnLogout.Left = x + pnlProfileCard.Width - btnLogout.Width;
        }

        private void SaveProfile()
        {
            // Sembunyikan pesan lama dulu
            lblEmailError.Visible = false;
            lblProfileSuccess.Visible = false;

            // Validasi email (frame Error di Figma: "Format email tidak valid")
            string email = txtEmail.Text.Trim();
            if (!email.Contains("@") || !email.Contains(".") || email.StartsWith("@"))
            {
                lblEmailError.Visible = true;
                return;
            }

            Store.CurrentUserName = txtName.Text.Trim();
            Store.CurrentEmail = email;

            // Revisi Poin 3: sapaan header langsung ikut nama baru.
            label1.Text = "Halo, " + Store.CurrentUserName;
            lblGreeting.Text = "Halo, " + Store.CurrentUserName;

            // Sukses (frame Success di Figma): pesan ungu muncul, tombol pindah ke kanan
            lblProfileSuccess.Visible = true;
            btnSaveProfile.Location = new Point(474, 238);
        }

        private void ChangePassword()
        {
            // Sembunyikan pesan lama dulu
            lblOldError.Visible = false;
            lblNewError.Visible = false;
            lblRepeatError.Visible = false;
            lblPasswordSuccess.Visible = false;

            // Frame Error di Figma: password lama salah
            if (txtOldPassword.Text != Store.CurrentPassword)
            {
                lblOldError.Visible = true;
                return;
            }
            // Frame Error di Figma: password baru minimal 8 karakter
            if (txtNewPassword.Text.Length < 8)
            {
                lblNewError.Visible = true;
                return;
            }
            // Frame Error 2 di Figma: ulangi tidak sama (hanya kolom ini yang merah)
            if (txtRepeatPassword.Text != txtNewPassword.Text)
            {
                lblRepeatError.Visible = true;
                return;
            }

            Store.CurrentPassword = txtNewPassword.Text;
            txtOldPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtRepeatPassword.Text = string.Empty;

            // Sukses (frame Success di Figma): "Perubahan tersimpan" di tengah baris bawah
            lblPasswordSuccess.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {

        }
    }
}
