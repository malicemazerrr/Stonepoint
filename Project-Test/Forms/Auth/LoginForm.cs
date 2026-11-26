using Project_Test.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Project_Test.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            hopeTextBox2.PasswordChar = '*';
            checkBox1.Checked = false;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void PicLogo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            bool usernameKosong = string.IsNullOrWhiteSpace(hopeTextBox1.Text);
            bool passwordKosong = string.IsNullOrWhiteSpace(hopeTextBox2.Text);

            label5.Visible = usernameKosong;
            label6.Visible = passwordKosong;

            hopeTextBox1.BackColor = usernameKosong ? Color.MistyRose : Color.White;
            hopeTextBox2.BackColor = passwordKosong ? Color.MistyRose : Color.White;

            if (usernameKosong || passwordKosong)
            {
                return;
            }

            if (hopeTextBox1.Text.Trim() == "noe" &&
                hopeTextBox2.Text == "rahasia123")
            {
                Store.CurrentUserName = hopeTextBox1.Text.Trim();

                FormDashboard dashboard = new FormDashboard();
                dashboard.FormClosed += (s, args) => this.Close();

                this.Hide();
                dashboard.Show();
            }
            else
            {
                MessageBox.Show(
                    "Username atau password salah!",
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }



        private void label4_Click(object sender, EventArgs e)
        {
            // ==========================================
            // WARNA STONEPOINT
            // ==========================================

            Color ungu = Color.FromArgb(72, 32, 232);
            Color unguMuda = Color.FromArgb(242, 239, 255);
            Color turquoise = Color.FromArgb(0, 190, 170);
            Color teksGelap = Color.FromArgb(35, 35, 50);
            Color teksAbu = Color.FromArgb(130, 130, 145);
            Color garis = Color.FromArgb(225, 225, 235);
            Color merah = Color.FromArgb(220, 53, 69);

            // ==========================================
            // BACKGROUND OVERLAY
            // ==========================================

            Panel overlay = new Panel();

            overlay.Name = "overlayForgotPassword";
            overlay.Size = this.ClientSize;
            overlay.Location = new Point(0, 0);
            overlay.Anchor = AnchorStyles.Top |
                             AnchorStyles.Bottom |
                             AnchorStyles.Left |
                             AnchorStyles.Right;

            overlay.BackColor = Color.FromArgb(110, 15, 15, 30);

            this.Controls.Add(overlay);
            overlay.BringToFront();

            // ==========================================
            // PANEL POPUP UTAMA
            // ==========================================

            Panel popup = new Panel();

            popup.Size = new Size(480, 380);
            popup.BackColor = Color.White;

            overlay.Controls.Add(popup);

            void AturPosisiPopup()
            {
                popup.Location = new Point(
                    Math.Max(0, (overlay.ClientSize.Width - popup.Width) / 2),
                    Math.Max(0, (overlay.ClientSize.Height - popup.Height) / 2)
                );
            }

            void AturSudut(Control kontrol, int radius)
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    int diameter = radius * 2;

                    path.AddArc(0, 0, diameter, diameter, 180, 90);
                    path.AddArc(kontrol.Width - diameter, 0,
                        diameter, diameter, 270, 90);
                    path.AddArc(kontrol.Width - diameter,
                        kontrol.Height - diameter,
                        diameter, diameter, 0, 90);
                    path.AddArc(0, kontrol.Height - diameter,
                        diameter, diameter, 90, 90);

                    path.CloseFigure();

                    kontrol.Region = new Region(path);
                }
            }

            popup.Resize += (s, ev) =>
            {
                AturSudut(popup, 18);
                AturPosisiPopup();
            };

            overlay.Resize += (s, ev) => AturPosisiPopup();

            AturPosisiPopup();
            AturSudut(popup, 18);

            // ==========================================
            // FUNGSI MEMBUAT LABEL
            // ==========================================

            Label BuatLabel(
                string tulisan,
                int x,
                int y,
                int lebar,
                int tinggi,
                int ukuran = 10,
                bool bold = false,
                Color? warna = null)
            {
                return new Label
                {
                    Text = tulisan,
                    Location = new Point(x, y),
                    Size = new Size(lebar, tinggi),
                    Font = new Font(
                        "Segoe UI",
                        ukuran,
                        bold ? FontStyle.Bold : FontStyle.Regular
                    ),
                    ForeColor = warna ?? teksGelap,
                    BackColor = Color.Transparent
                };
            }

            // ==========================================
            // FUNGSI MEMBUAT TOMBOL MODERN
            // ==========================================

            Button BuatTombol(
                string tulisan,
                int x,
                int y,
                int lebar,
                Color background,
                Color foreground)
            {
                Button tombol = new Button();

                tombol.Text = tulisan;
                tombol.Location = new Point(x, y);
                tombol.Size = new Size(lebar, 43);

                tombol.BackColor = background;
                tombol.ForeColor = foreground;

                tombol.Font = new Font(
                 "Segoe UI", 9, FontStyle.Bold);
                tombol.TextAlign = ContentAlignment.MiddleCenter;
                tombol.Padding = new Padding(0);
                tombol.UseVisualStyleBackColor = false;
                tombol.AutoSize = false;

                tombol.FlatStyle = FlatStyle.Flat;
                tombol.FlatAppearance.BorderSize = 0;
                tombol.Cursor = Cursors.Hand;

                AturSudut(tombol, 10);

                return tombol;
            }

            // ==========================================
            // FUNGSI MEMBUAT INPUT MODERN
            // ==========================================

            TextBox BuatInput(
                int x,
                int y,
                int lebar,
                string placeholder = "")
            {
                Panel pembungkus = new Panel();

                pembungkus.Location = new Point(x, y);
                pembungkus.Size = new Size(lebar, 48);
                pembungkus.BackColor = Color.White;

                Color warnaBorder = garis;

                pembungkus.Paint += (s, ev) =>
                {
                    ev.Graphics.SmoothingMode =
                        SmoothingMode.AntiAlias;

                    using (GraphicsPath path = new GraphicsPath())
                    using (Pen pen = new Pen(warnaBorder, 1.5f))
                    {
                        int radius = 9;
                        int d = radius * 2;

                        path.AddArc(0, 0, d, d, 180, 90);
                        path.AddArc(pembungkus.Width - d - 1,
                            0, d, d, 270, 90);
                        path.AddArc(pembungkus.Width - d - 1,
                            pembungkus.Height - d - 1,
                            d, d, 0, 90);
                        path.AddArc(0, pembungkus.Height - d - 1,
                            d, d, 90, 90);

                        path.CloseFigure();

                        ev.Graphics.DrawPath(pen, path);
                    }
                };

                TextBox input = new TextBox();

                input.BorderStyle = BorderStyle.None;
                input.Location = new Point(14, 15);
                input.Size = new Size(lebar - 28, 22);
                input.Font = new Font("Segoe UI", 10);
                input.ForeColor = teksGelap;
                input.BackColor = Color.White;

                pembungkus.Controls.Add(input);

                input.Enter += (s, ev) =>
                {
                    warnaBorder = ungu;
                    pembungkus.Invalidate();
                };

                input.Leave += (s, ev) =>
                {
                    warnaBorder = garis;
                    pembungkus.Invalidate();
                };

                popup.Controls.Add(pembungkus);

                return input;
            }

            // ==========================================
            // HEADER POPUP
            // ==========================================

            void BuatHeader(string judul, int tahap)
            {
                popup.Controls.Clear();

                Label title = BuatLabel(
                    judul, 28, 22, 370, 36, 17, true
                );

                popup.Controls.Add(title);

                Label step = BuatLabel(
                    "LANGKAH " + tahap + " DARI 3",
                    28, 63, 300, 22, 8, true, ungu
                );

                popup.Controls.Add(step);

                // Tombol Close

                Button tutup = BuatTombol(
                    "×", 423, 18, 35,
                    Color.White, teksAbu
                );

                tutup.Font = new Font("Segoe UI", 20);

                tutup.Click += (s, ev) =>
                {
                    overlay.Dispose();
                };

                popup.Controls.Add(tutup);

                // Progress bar 3 tahap

                for (int i = 0; i < 3; i++)
                {
                    Panel progress = new Panel();

                    progress.Location = new Point(
                        28 + (i * 142), 96
                    );

                    progress.Size = new Size(132, 4);

                    progress.BackColor = i < tahap
                        ? turquoise
                        : garis;

                    popup.Controls.Add(progress);
                }
            }

            // ==========================================
            // FOOTER POPUP
            // ==========================================

            void BuatFooter()
            {
                Panel garisFooter = new Panel();

                garisFooter.Location = new Point(0, popup.Height - 76);
                garisFooter.Size = new Size(popup.Width, 1);
                garisFooter.BackColor = garis;

                popup.Controls.Add(garisFooter);
            }

            // ==========================================
            // TAHAP 1 : MASUKKAN EMAIL
            // ==========================================

            void TahapEmail()
            {
                popup.Size = new Size(480, 380);
                AturPosisiPopup();

                BuatHeader("Lupa Password", 1);

                Label deskripsi = BuatLabel(
                    "Masukkan email akunmu. Kami akan mengirimkan kode verifikasi 6 digit untuk mengatur ulang password.",
                    28, 120, 420, 48, 9, false, teksAbu
                );

                popup.Controls.Add(deskripsi);

                popup.Controls.Add(BuatLabel(
                    "Alamat Email", 28, 180, 400, 25, 9, true
                ));

                TextBox inputEmail = BuatInput(
                    28, 208, 424
                );

                inputEmail.Text = "";
                inputEmail.Select();

                Label errorEmail = BuatLabel(
                    "Masukkan alamat email yang valid.",
                    28, 260, 420, 20, 8, false, merah
                );

                errorEmail.Visible = false;

                popup.Controls.Add(errorEmail);

                BuatFooter();

                Button batal = BuatTombol(
                "Batal", 110, 316, 95,
                 Color.White, teksAbu
);

                batal.FlatAppearance.BorderSize = 1;
                batal.FlatAppearance.BorderColor = garis;

                Button kirim = BuatTombol(
                "Kirim Kode  →", 215, 316, 115,
                 ungu, Color.White
                    );

                batal.Click += (s, ev) =>
                {
                    overlay.Dispose();
                };

                kirim.Click += (s, ev) =>
                {
                    string email = inputEmail.Text.Trim();

                    bool emailValid = false;

                    try
                    {
                        var alamat = new System.Net.Mail.MailAddress(email);
                        emailValid = alamat.Address == email;
                    }
                    catch
                    {
                        emailValid = false;
                    }

                    if (!emailValid)
                    {
                        errorEmail.Visible = true;
                        inputEmail.Focus();
                        return;
                    }

                    errorEmail.Visible = false;

                    TahapOTP();
                };

                popup.Controls.Add(batal);
                popup.Controls.Add(kirim);
            }

            // ==========================================
            // TAHAP 2 : VERIFIKASI KODE OTP
            // ==========================================

            void TahapOTP()
            {
                popup.Size = new Size(480, 380);
                AturPosisiPopup();

                BuatHeader("Verifikasi Kode", 2);

                Label deskripsi = BuatLabel(
                    "Masukkan kode verifikasi 6 digit yang dikirim ke emailmu.",
                    28, 120, 420, 42, 9, false, teksAbu
                );

                popup.Controls.Add(deskripsi);

                popup.Controls.Add(BuatLabel(
                    "Kode Verifikasi", 28, 178, 420, 25, 9, true
                ));

                TextBox inputOTP = BuatInput(
                    28, 207, 424
                );

                inputOTP.MaxLength = 6;
                inputOTP.TextAlign = HorizontalAlignment.Center;
                inputOTP.Font = new Font("Segoe UI", 15, FontStyle.Bold);

                inputOTP.KeyPress += (s, ev) =>
                {
                    if (!char.IsControl(ev.KeyChar) &&
                        !char.IsDigit(ev.KeyChar))
                    {
                        ev.Handled = true;
                    }
                };

                Label infoOTP = BuatLabel(
                    "Kode simulasi untuk pengujian: 123456",
                    28, 263, 420, 20, 8, false, turquoise
                );

                popup.Controls.Add(infoOTP);

                Label errorOTP = BuatLabel(
                    "Kode verifikasi salah. Silakan coba lagi.",
                    28, 282, 420, 20, 8, false, merah
                );

                errorOTP.Visible = false;

                popup.Controls.Add(errorOTP);

                BuatFooter();

                Button kembali = BuatTombol(
                "← Kembali", 135, 316, 95,
                Color.White, teksAbu
                );

                kembali.FlatAppearance.BorderSize = 1;
                kembali.FlatAppearance.BorderColor = garis;

                Button verifikasi = BuatTombol(
                "Verifikasi", 240, 316, 105,
                ungu, Color.White
                );

                kembali.Click += (s, ev) =>
                {
                    TahapEmail();
                };

                verifikasi.Click += (s, ev) =>
                {
                    if (inputOTP.Text != "123456")
                    {
                        errorOTP.Visible = true;
                        inputOTP.Focus();
                        return;
                    }

                    TahapPassword();
                };

                popup.Controls.Add(kembali);
                popup.Controls.Add(verifikasi);
            }

            // ==========================================
            // TAHAP 3 : PASSWORD BARU
            // ==========================================

            void TahapPassword()
            {
                popup.Size = new Size(480, 465);
                AturPosisiPopup();

                BuatHeader("Buat Password Baru", 3);

                Label deskripsi = BuatLabel(
                    "Buat password baru yang kuat untuk menjaga keamanan akun Stonepoint-mu.",
                    28, 120, 420, 42, 9, false, teksAbu
                );

                popup.Controls.Add(deskripsi);

                popup.Controls.Add(BuatLabel(
                    "Password Baru", 28, 173, 420, 24, 9, true
                ));

                TextBox passwordBaru = BuatInput(
                    28, 200, 424
                );

                passwordBaru.UseSystemPasswordChar = true;

                popup.Controls.Add(BuatLabel(
                    "Konfirmasi Password", 28, 263, 420, 24, 9, true
                ));

                TextBox konfirmasi = BuatInput(
                    28, 290, 424
                );

                konfirmasi.UseSystemPasswordChar = true;

                // Checkbox tampilkan password

                CheckBox tampilkan = new CheckBox();

                tampilkan.Text = "Tampilkan password";
                tampilkan.Location = new Point(28, 348);
                tampilkan.AutoSize = true;
                tampilkan.Font = new Font("Segoe UI", 8);
                tampilkan.ForeColor = teksAbu;

                tampilkan.CheckedChanged += (s, ev) =>
                {
                    passwordBaru.UseSystemPasswordChar =
                        !tampilkan.Checked;

                    konfirmasi.UseSystemPasswordChar =
                        !tampilkan.Checked;
                };

                popup.Controls.Add(tampilkan);

                Label errorPassword = BuatLabel(
                    "", 28, 371, 420, 20, 8, false, merah
                );

                errorPassword.Visible = false;

                popup.Controls.Add(errorPassword);

                BuatFooter();

                Button kembali = BuatTombol(
                "← Kembali", 135, 398, 95,
                Color.White, teksAbu
                );


                kembali.FlatAppearance.BorderSize = 1;
                kembali.FlatAppearance.BorderColor = garis;

                Button simpan = BuatTombol(
                "Simpan Password", 240, 398, 105,
                 ungu, Color.White
                    );

                kembali.Click += (s, ev) =>
                {
                    TahapOTP();
                };

                simpan.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(passwordBaru.Text) ||
                        string.IsNullOrWhiteSpace(konfirmasi.Text))
                    {
                        errorPassword.Text =
                            "Semua kolom password wajib diisi.";

                        errorPassword.Visible = true;
                        return;
                    }

                    if (passwordBaru.Text.Length < 8)
                    {
                        errorPassword.Text =
                            "Password minimal 8 karakter.";

                        errorPassword.Visible = true;
                        return;
                    }

                    if (passwordBaru.Text != konfirmasi.Text)
                    {
                        errorPassword.Text =
                            "Konfirmasi password tidak cocok.";

                        errorPassword.Visible = true;
                        return;
                    }

                    errorPassword.Visible = false;

                    // Tampilan berhasil

                    popup.Controls.Clear();

                    Label ikon = BuatLabel(
                        "✓", 185, 75, 110, 75, 42, true, turquoise
                    );

                    ikon.TextAlign = ContentAlignment.MiddleCenter;

                    popup.Controls.Add(ikon);

                    Label berhasil = BuatLabel(
                        "Password Berhasil Diperbarui!",
                        30, 170, 420, 35, 15, true
                    );

                    berhasil.TextAlign = ContentAlignment.MiddleCenter;

                    popup.Controls.Add(berhasil);

                    Label keterangan = BuatLabel(
                        "Sekarang kamu dapat masuk menggunakan password baru.",
                        35, 210, 410, 40, 9, false, teksAbu
                    );

                    keterangan.TextAlign = ContentAlignment.MiddleCenter;

                    popup.Controls.Add(keterangan);

                    Button selesai = BuatTombol(
                        "Kembali ke Login", 145, 280, 190,
                        ungu, Color.White
                    );

                    selesai.Click += (sender, args) =>
                    {
                        overlay.Dispose();
                    };

                    popup.Controls.Add(selesai);

                    // Password belum disimpan ke database.
                    // Ini masih simulasi frontend.
                };

                popup.Controls.Add(kembali);
                popup.Controls.Add(simpan);
            }

            // ==========================================
            // MULAI TAHAP PERTAMA
            // ==========================================

            TahapEmail();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void hopeTextBox2_Click(object sender, EventArgs e)
        {

        }

        private void hopeTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool tampilkan = checkBox1.Checked;

            hopeTextBox2.PasswordChar = checkBox1.Checked ? '\0' : '*';
        }
    }
}

