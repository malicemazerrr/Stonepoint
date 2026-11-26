using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Project_Test.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            hopeTextBox4.PasswordChar = '*';
            hopeTextBox5.PasswordChar = '*';

            checkBox1.Checked = false;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();

            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validasi kolom kosong
            if (string.IsNullOrWhiteSpace(hopeTextBox1.Text) ||
                string.IsNullOrWhiteSpace(hopeTextBox2.Text) ||
                string.IsNullOrWhiteSpace(hopeTextBox3.Text) ||
                string.IsNullOrWhiteSpace(hopeTextBox4.Text) ||
                string.IsNullOrWhiteSpace(hopeTextBox5.Text))
            {
                MessageBox.Show(
                    "Semua kolom wajib diisi!",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Validasi password
            if (hopeTextBox4.Text != hopeTextBox5.Text)
            {
                MessageBox.Show(
                    "Password dan konfirmasi password tidak sama!",
                    "Validasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Simulasi registrasi berhasil
            MessageBox.Show(
                "Pendaftaran berhasil! Silakan login.",
                "Registrasi Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LoginForm login = new LoginForm();
            login.Show();

            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool tampilkan = checkBox1.Checked;

            hopeTextBox4.PasswordChar = tampilkan ? '\0' : '*';
            hopeTextBox5.PasswordChar = tampilkan ? '\0' : '*';
        }
    }
}
