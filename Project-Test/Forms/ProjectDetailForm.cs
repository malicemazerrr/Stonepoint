using Project_Test.Data;
using Project_Test.Forms;
using Project_Test.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Project_Test
{
    public partial class ProjectDetailForm : Form
    {
        public ProjectDetailForm()
        {
            InitializeComponent();
        }
        private readonly Project _p;
        private readonly bool _isOwner;

        public ProjectDetailForm(Project project)
        {
            _p = project;
            _isOwner = !project.IsShared; // proyek dibagikan = penonton
            InitializeComponent();
            var skin = MaterialSkin.MaterialSkinManager.Instance;
            // Catatan: AddFormToManage tidak dipakai di sini karena
            // form ini : Form biasa (bukan MaterialForm), seperti Dashboard.
            skin.Theme = MaterialSkin.MaterialSkinManager.Themes.LIGHT;
            skin.ColorScheme = new MaterialSkin.ColorScheme(
                MaterialSkin.Primary.Indigo500,
                MaterialSkin.Primary.Indigo700,
                MaterialSkin.Primary.Indigo100,
                MaterialSkin.Accent.Teal400,
                MaterialSkin.TextShade.WHITE);

            Text = "Stonepoint — " + project.Title;
            lblGreeting.Text = "Halo, " + Store.CurrentUserName; // Revisi Poin 3

            // Paksa arah daftar ke bawah (kalau di Designer masih LeftToRight,
            // kartu komentar/progres akan berjejer ke samping dan terpotong).
            flowProgress.FlowDirection = FlowDirection.TopDown;
            flowProgress.WrapContents = false;
            flowComments.FlowDirection = FlowDirection.TopDown;
            flowComments.WrapContents = false;

            btnBack.Click += (_, _) => Close();
            // Revisi: klik profil di Detail memunculkan menu yang sama seperti Dashboard
            // (Akun dan Pengaturan / Keluar), bukan langsung ke Account Settings.
            var menuProfil = new ContextMenuStrip();
            var miPengaturan = new ToolStripMenuItem("Akun dan Pengaturan");
            miPengaturan.Click += (_, _) =>
            {
                Hide();
                using var f = new AccountSettingsform();
                f.ShowDialog(this);
                Show();
                lblGreeting.Text = "Halo, " + Store.CurrentUserName; // nama bisa berubah
            };
            var miKeluar = new ToolStripMenuItem("Keluar") { ForeColor = Color.Red };
            miKeluar.Click += (_, _) =>
            {
                // Revisi: "Keluar" beneran menutup aplikasi.
                if (MessageBox.Show("Keluar dari akun " + Store.CurrentUserName + "?", "Stonepoint",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Application.Exit();
            };
            menuProfil.Items.AddRange(new ToolStripItem[] { miPengaturan, miKeluar });
            btnProfileAvatar.Click += (_, _) =>
                menuProfil.Show(btnProfileAvatar, new Point(0, btnProfileAvatar.Height));
            lblTabProgress.Click += (_, _) => ShowTab(0);
            lblTabPayment.Click += (_, _) => ShowTab(1);
            lblTabComment.Click += (_, _) => ShowTab(2);
            btnCopyCode.Click += (_, _) =>
            {
                Clipboard.SetText(_p.Code);
                MessageBox.Show("Kode " + _p.Code + " disalin.", "Stonepoint");
            };
            // Form tujuan belum dibuat — sementara pesan, diganti di panduan masing-masing:
            btnExport.Click += (_, _) => MessageBox.Show("Form Ekspor — dikerjakan setelah Detail Proyek.", "Stonepoint");
            btnEdit.Click += (_, _) =>
            {
                using var f = new EditProjectForm(_p);
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            };
            btnAddProgress.Click += (_, _) =>
            {
                using var f = new UpdateProgressForm(_p);
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            };
            btnAddPayment.Click += (_, _) =>
            {
                using var f = new AddPaymentForm(_p);
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            };
            btnDelete.Click += (_, _) =>
            {
                if (MessageBox.Show("Hapus proyek \"" + _p.Title + "\"?", "Stonepoint",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                Store.MyProjects.Remove(_p);
                Store.SharedProjects.Remove(_p);
                Close();
            };
            btnSendComment.Click += (_, _) => SendComment();

            LoadData();
            ShowTab(0); // tab awal: Progres

            // Revisi: paksa layout menyesuaikan ukuran form (fullscreen).
            Resize += (_, _) => LayoutFullscreen();
            LayoutFullscreen();
        }

        private void LoadData()
        {
            lblTitle.Text = _p.Title;
            lblRole.Text = _isOwner ? "Pemilik" : "Penonton";
            lblOwner.Text = "Pemilik: " + _p.Owner + " · Diterima " +
                _p.ReceivedDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("id-ID"));
            lblDeadline.Text =
                _p.Deadline.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("id-ID"));




            lblStatus.Text = _p.IsCompleted ? "✓ Selesai" : "● Berjalan";
            lblTotal.Text = Store.FormatRupiah(_p.TotalCost);
            lblPaid.Text = Store.FormatRupiah(_p.PaidAmount);
            lblRemaining.Text = Store.FormatRupiah(_p.Remaining);

            if (_p.Remaining <= 0)
            {
                lblPill.Text = "✓ Lunas";
                lblPill.ForeColor = ColorTranslator.FromHtml("#00B8A0");
            }
            else
            {
                lblPill.Text = "Belum lunas";
                lblPill.ForeColor = ColorTranslator.FromHtml("#D93245");
            }
            lblCode.Text = "Kode: " + _p.Code;

            // Aturan pemilik vs penonton:
            panelSummary.Visible = _isOwner;
            SetOwnerOnly(btnAddPayment, _isOwner);
            SetOwnerOnly(btnEdit, _isOwner);
            SetOwnerOnly(btnDelete, _isOwner);
            SetOwnerOnly(btnExport, _isOwner); // penonton tidak bisa Ekspor
            SetOwnerOnly(btnAddProgress, _isOwner); // penonton tidak bisa Update Progres
            SetOwnerOnly(lblCode, _isOwner); // penonton tidak melihat Kode
            SetOwnerOnly(btnCopyCode, _isOwner); // penonton tidak bisa Salin Kode

            // Progres — kartu bernomor, besar ke kecil (4 di atas, 1 di bawah)
            flowProgress.Controls.Clear();
            foreach (var s in _p.ProgressSteps.OrderByDescending(x => x.Number))
            {
                var card = new Panel
                {
                    Width = 1220,
                    Height = 110,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 0, 12)
                };
                var num = new Label
                {
                    Text = s.Number.ToString(),
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = s.Number % 2 == 0
                        ? ColorTranslator.FromHtml("#00B8A0")
                        : ColorTranslator.FromHtml("#4B1FE0"),
                    Size = new Size(40, 40),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(16, 16)
                };
                var t = new Label
                {
                    Text = s.Title,
                    Font = new Font("Segoe UI", 13, FontStyle.Bold),
                    ForeColor = ColorTranslator.FromHtml("#111827"),
                    AutoSize = true,
                    Location = new Point(72, 14)
                };
                var d = new Label
                {
                    Text = s.Date.ToString("dd MMM yyyy, HH.mm", new System.Globalization.CultureInfo("id-ID"))
                        + "  ·  " + s.Description,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = ColorTranslator.FromHtml("#6B7280"),
                    AutoSize = true,
                    MaximumSize = new Size(650, 0),
                    Location = new Point(72, 42)
                };
                var photo = new Label
                {
                    Text = "Foto progres",
                    Font = new Font("Segoe UI", 9),
                    ForeColor = ColorTranslator.FromHtml("#6B7280"),
                    BackColor = ColorTranslator.FromHtml("#F7F6FB"),
                    Size = new Size(110, 60),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(740, 16)
                };
                var btn = new LinkLabel
                {
                    Text = "Lihat bukti",
                    AutoSize = true,
                    LinkColor = ColorTranslator.FromHtml("#4B1FE0"),
                    Location = new Point(740, 82),
                    Cursor = Cursors.Hand
                };
                var step = s;
                btn.Click += (_, _) =>
                {
                    using var f = new ViewProofForm(step);
                    f.ShowDialog(this);
                };

                card.Controls.AddRange(new Control[] { num, t, d, photo, btn });
                flowProgress.Controls.Add(card);
            }

            // Pembayaran — isi tabel
            gridPayments.Rows.Clear();
            foreach (var pay in _p.Payments)
            {
                int idx = gridPayments.Rows.Add(pay.Type, Store.FormatRupiah(pay.Amount),
                    pay.Date.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("id-ID")),
                    pay.ProofFile);
                gridPayments.Rows[idx].Tag = pay;
            }

            // Komentar — kartu per komentar
            flowComments.Controls.Clear();
            foreach (var c in _p.Comments)
            {
                var card = new Panel
                {
                    Width = 1220,
                    Height = 84,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 0, 12)
                };
                var head = new Label
                {
                    Text = c.Author + " (" + c.Role + ")  ·  " +
                        c.Date.ToString("dd MMM yyyy, HH.mm", new System.Globalization.CultureInfo("id-ID")),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = ColorTranslator.FromHtml("#111827"), // HITAM — jangan putih
                    AutoSize = true,
                    Location = new Point(16, 12)
                };
                var body = new Label
                {
                    Text = c.Text,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = ColorTranslator.FromHtml("#374151"), // abu gelap — jangan putih
                    AutoSize = true,
                    MaximumSize = new Size(980, 0),
                    Location = new Point(16, 38)
                };
                card.Controls.AddRange(new Control[] { head, body });
                flowComments.Controls.Add(card);
            }
            LayoutFullscreen(); // kartu yang baru dibuat ikut menyesuaikan lebar
        }

        // Revisi: paksa layout menyesuaikan ukuran form saat ini (fullscreen),
        // tidak hanya mengandalkan Anchor. Semua jarak dihitung dari posisi
        // desain, jadi di ukuran desain hasilnya sama persis seperti semula.
        // Sembunyikan kontrol khusus pemilik. Visible = false saja tidak cukup
        // untuk MaterialButton Contained (SALIN, + UPDATE PROGRES, + CATAT
        // PEMBAYARAN): dia tetap meninggalkan kotak abu-abu. Size = (0,0) juga
        // ditolak tombol karena dia punya ukuran minimum — buktinya di v4 kotak
        // SALIN cuma bergeser (x 1587 -> 1665) karena btnDelete yang standar
        // ikut mengecil. Jadi lepas saja dari parent supaya tidak ada yang terlukis.
        private void SetOwnerOnly(Control c, bool isOwner)
        {
            if (isOwner) { c.Visible = true; return; }
            c.Visible = false;
            c.Parent?.Controls.Remove(c);
        }

        private void LayoutFullscreen()
        {
            int w = ClientSize.Width - 48; // margin kiri-kanan 24
            if (w < 400) return;

            pnlHeaderCard.Width = w;
            panelSummary.Width = w;
            panelSumm.Width = w;

            int tabH = ClientSize.Height - panelProgress.Top - 12;
            if (tabH < 200) tabH = 200;
            panelProgress.Size = new Size(w, tabH);
            panelPayment.Size = new Size(w, tabH);
            panelComments.Size = new Size(w, tabH);
            panelSumm.Size = new Size(w, tabH + 42);

            // Tombol header card nempel kanan (jarak dari tepi kanan dipertahankan).
            btnDelete.Left = w - 3 - btnDelete.Width;
            btnEdit.Left = btnDelete.Left - 7 - btnEdit.Width;
            btnExport.Left = btnEdit.Left - 8 - btnExport.Width;
            btnCopyCode.Left = btnExport.Left - 8 - btnCopyCode.Width;
            lblCode.Left = btnCopyCode.Left - 7 - lblCode.Width;

            // Summary: kotak kiri tetap, tengah melebar, kanan nempel kanan.
            panel3.Left = w - panel3.Width;
            panel2.Width = panel3.Left - 20 - panel2.Left;
            lblPaid.Left = panel2.Width - 75 - lblPaid.Width;

            // Tab Progres: tombol kanan atas, daftar mengisi sisanya.
            btnAddProgress.Left = w - 4 - btnAddProgress.Width;
            flowProgress.Size = new Size(w - 7, tabH - 60);
            ResizeFlowCards(flowProgress);

            // Tab Pembayaran: tombol kanan atas, grid mengisi sisanya.
            btnAddPayment.Left = w - 4 - btnAddPayment.Width;
            gridPayments.Size = new Size(w, tabH - 57);

            // Tab Komentar: daftar penuh, textbox + KIRIM nempel bawah-kanan.
            flowComments.Size = new Size(w, tabH);
            txtComment.Top = tabH - 27 - txtComment.Height;
            btnSendComment.Top = tabH - 27 - btnSendComment.Height;
            btnSendComment.Left = w - 22 - btnSendComment.Width;
            txtComment.Width = btnSendComment.Left - 26 - txtComment.Left;
            ResizeFlowCards(flowComments);
        }

        // Lebarkan kartu-kartu di FlowLayoutPanel mengikuti lebar panel,
        // dan geser foto + link "Lihat bukti" ke tepi kanan kartu.
        private void ResizeFlowCards(FlowLayoutPanel flow)
        {
            int w = flow.ClientSize.Width - 25; // ruang untuk scrollbar
            if (w < 200) return;
            foreach (Control card in flow.Controls)
            {
                card.Width = w;
                foreach (Control inner in card.Controls)
                {
                    if (inner is Label l && l.Text == "Foto progres")
                        l.Left = w - 16 - l.Width;
                    else if (inner is LinkLabel ll && ll.Text == "Lihat bukti")
                        ll.Left = w - 16 - ll.Width;
                }
            }
        }

        private void ShowTab(int i)
        {
            panelProgress.Visible = i == 0;
            panelPayment.Visible = i == 1;
            panelComments.Visible = i == 2;
            // Tab aktif: tebal + ungu + garis indikator di bawahnya.
            // Tab tidak aktif: biasa + abu-abu. (Bukan tombol.)
            lblTabProgress.Font = new Font("Segoe UI", 11, i == 0 ? FontStyle.Bold : FontStyle.Regular);
            lblTabProgress.ForeColor = i == 0
                ? ColorTranslator.FromHtml("#4B1FE0")
                : ColorTranslator.FromHtml("#6B7280");
            lblTabPayment.Font = new Font("Segoe UI", 11, i == 1 ? FontStyle.Bold : FontStyle.Regular);
            lblTabPayment.ForeColor = i == 1
                ? ColorTranslator.FromHtml("#4B1FE0")
                : ColorTranslator.FromHtml("#6B7280");
            lblTabComment.Font = new Font("Segoe UI", 11, i == 2 ? FontStyle.Bold : FontStyle.Regular);
            lblTabComment.ForeColor = i == 2
                ? ColorTranslator.FromHtml("#4B1FE0")
                : ColorTranslator.FromHtml("#6B7280");

            var active = i == 0 ? lblTabProgress : i == 1 ? lblTabPayment : lblTabComment;
            pnlTabIndicatorDetail.Left = active.Left;
            pnlTabIndicatorDetail.Width = active.Width;
        }

        private void SendComment()
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Komentar tidak boleh kosong", "Stonepoint",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _p.Comments.Add(new Comment
            {
                Author = Store.CurrentUserName,
                Role = _isOwner ? "Pemilik" : "Penonton",
                Date = DateTime.Now,
                Text = txtComment.Text.Trim()
            });
            txtComment.Text = string.Empty;
            LoadData();
        }
        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        private void ProjectDetailForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void materialButton1_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TampilkanKonfirmasiHapus()
        {
            // Overlay gelap
            Panel overlay = new Panel
            {
                Name = "overlayHapusProyek",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(110, 15, 15, 30)
            };

            Controls.Add(overlay);
            overlay.BringToFront();

            // Popup utama
            Panel popup = new Panel
            {
                Size = new Size(430, 250),
                BackColor = Color.White
            };

            overlay.Controls.Add(popup);

            // Posisi popup selalu di tengah
            void AturPosisiPopup()
            {
                popup.Location = new Point(
                    Math.Max(0, (overlay.ClientSize.Width - popup.Width) / 2),
                    Math.Max(0, (overlay.ClientSize.Height - popup.Height) / 2)
                );
            }

            overlay.Resize += (_, _) => AturPosisiPopup();
            AturPosisiPopup();

            // Sudut popup membulat
            void AturSudut(Panel panel, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                int diameter = radius * 2;

                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(panel.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(panel.Width - diameter, panel.Height - diameter,
                    diameter, diameter, 0, 90);
                path.AddArc(0, panel.Height - diameter,
                    diameter, diameter, 90, 90);
                path.CloseFigure();

                panel.Region = new Region(path);
                path.Dispose();
            }

            popup.Resize += (_, _) => AturSudut(popup, 16);
            AturSudut(popup, 16);

            // Ikon peringatan
            Label ikon = new Label
            {
                Text = "!",
                Location = new Point(28, 24),
                Size = new Size(42, 42),
                BackColor = Color.FromArgb(255, 240, 235),
                ForeColor = Color.FromArgb(220, 53, 69),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Tombol tutup
            Button btnTutup = new Button
            {
                Text = "×",
                Location = new Point(382, 15),
                Size = new Size(30, 30),
                Font = new Font("Segoe UI", 17),
                ForeColor = Color.FromArgb(130, 130, 145),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTutup.FlatAppearance.BorderSize = 0;
            btnTutup.Click += (_, _) => overlay.Dispose();

            // Judul
            Label lblJudul = new Label
            {
                Text = "Hapus Proyek?",
                Location = new Point(28, 83),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 35, 50)
            };

            // Deskripsi
            Label lblDeskripsi = new Label
            {
                Text = "Apakah kamu yakin ingin menghapus proyek \"" +
                       _p.Title + "\"? Tindakan ini tidak dapat dibatalkan.",
                Location = new Point(28, 119),
                Size = new Size(370, 52),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(110, 110, 125)
            };

            // Garis pemisah
            Panel garis = new Panel
            {
                Location = new Point(0, 187),
                Size = new Size(430, 1),
                BackColor = Color.FromArgb(235, 235, 240)
            };

            // Tombol batal
            Button btnBatal = new Button
            {
                Text = "Batal",
                Location = new Point(208, 201),
                Size = new Size(90, 36),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 90, 105),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBatal.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 230);
            btnBatal.Click += (_, _) => overlay.Dispose();

            // Tombol hapus
            Button btnHapus = new Button
            {
                Text = "Hapus Proyek",
                Location = new Point(306, 201),
                Size = new Size(105, 36),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnHapus.FlatAppearance.BorderSize = 0;

            btnHapus.Click += (_, _) =>
            {
                Store.MyProjects.Remove(_p);
                Store.SharedProjects.Remove(_p);

                overlay.Dispose();
                Close();
            };

            popup.Controls.AddRange(new Control[]
            {
        ikon,
        btnTutup,
        lblJudul,
        lblDeskripsi,
        garis,
        btnBatal,
        btnHapus
            });
        }


        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            btnDelete.Click += (_, _) => TampilkanKonfirmasiHapus();
            {
                DialogResult hasil = MessageBox.Show(
        "Apakah kamu yakin ingin menghapus proyek \"" +
        _p.Title + "\"?\n\nProyek yang dihapus tidak dapat dikembalikan.",
        "Hapus Proyek?",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    );

                if (hasil != DialogResult.Yes) return;

                Store.MyProjects.Remove(_p);
                Store.SharedProjects.Remove(_p);
                Close();
            }
            ;

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelProgress_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelPayment_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelComment_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gridPayment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Revisi: kolom Bukti sekarang link "Lihat bukti" — klik buka modal Lihat Bukti.
            if (e.RowIndex < 0 || e.ColumnIndex != gridPayments.Columns["Bukti"].Index) return;
            if (gridPayments.Rows[e.RowIndex].Tag is not Payment pay) return;
            using var f = new ViewProofForm(new ProgressStep
            {
                Title = pay.Type + " — " + Store.FormatRupiah(pay.Amount),
                Date = pay.Date,
                PhotoName = pay.ProofFile
            });
            f.ShowDialog(this);
        }

        private void lblRemaining2_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (ExportDialogFomrs exportDialog =
                   new ExportDialogFomrs(this))
            {
                exportDialog.ShowDialog(this);

                if (exportDialog.DialogResult == DialogResult.OK)
                {
                    MessageBox.Show(
                        "Format: " + exportDialog.SelectedFormat +
                        "\nData dipilih: " +
                        string.Join(", ", exportDialog.SelectedSections),
                        "Pilihan Export"
                    );
                }
            }
        }
    }
}
