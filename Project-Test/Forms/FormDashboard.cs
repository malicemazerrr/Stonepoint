using Project_Test.Data;
using Project_Test.Forms;

namespace Project_Test
{
    public partial class FormDashboard : Form
    {
        private bool _showShared;

        public FormDashboard()
        {
            InitializeComponent();
            DoubleBuffered = true;
            RefreshHeader(); // Revisi Poin 3: sapaan dibaca dari Store.

            btnProfileAvatar.Click += (_, _) =>
                contextMenuStrip1.Show(btnProfileAvatar, new Point(0, btnProfileAvatar.Height));
            keluarToolStripMenuItem.Click += (_, _) =>
            {
                // Revisi: "Keluar" beneran menutup aplikasi (sebelumnya tidak ada fungsinya).
                if (MessageBox.Show("Keluar dari akun " + Store.CurrentUserName + "?", "Stonepoint",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Application.Exit();
            };

            lblTabMyProjects.Click += (_, _) => SelectTab(false);
            lblTabShared.Click += (_, _) => SelectTab(true);

            // Tombol-tombol lain belum ada form tujuannya
            // (di luar scope Dashboard), jadi sementara
            // tampilkan pesan saja:
            btnNewProjectTop.Click += (_, _) =>
            {
                using var f = new NewProjectForm();
                if (f.ShowDialog(this) == DialogResult.OK)
                    RefreshProjects();
            };

            btnNewProjectEmpty.Click += (_, _) =>
            {
                using var f = new NewProjectForm();
                if (f.ShowDialog(this) == DialogResult.OK)
                    RefreshProjects();
            };

            

            RefreshProjects();
            SelectTab(false); // tab awal: Proyek Saya

            // Revisi: paksa layout menyesuaikan ukuran form (fullscreen).
            Resize += (_, _) => LayoutDashboard();
            LayoutDashboard();
        }

        // Revisi Poin 3: sapaan header selalu dibaca dari Store.
        // Revisi: paksa layout menyesuaikan ukuran form (fullscreen), seperti Detail.
        // Kartu putih mengisi jendela; grid 4 kolom, kartunya memanjang;
        // tingginya ikut kartu; 3 tombol kanan atas nempel tepi kanan.
        // Kartu proyek memanjang mengikuti lebar grid (4 kolom, rata kanan).
        // -20 untuk jaga-jaga kalau scrollbar vertikal muncul.
        private void ResizeProjectCards()
        {
            int cw = (flpProjectContainer.ClientSize.Width - 96 - 20) / 4;
            if (cw < 320) cw = 320;
            foreach (Control c in flpProjectContainer.Controls)
                if (c is ProjectCard card) card.SetCardWidth(cw);
        }

        private void LayoutDashboard()
        {
            int w = ClientSize.Width - 61 - 84; // kartu: kiri 61, kanan 84
            int h = ClientSize.Height - 160 - 74; // kartu: atas 160, bawah 74
            if (w < 400 || h < 200) return;
            pnlMainCard.Size = new Size(w, h);

            btnNewProjectTop.Left = ClientSize.Width - 85 - btnNewProjectTop.Width;
            btnGabungProyek.Left = btnNewProjectTop.Left - 7 - btnGabungProyek.Width;
            btnExport.Left = btnGabungProyek.Left - 8 - btnExport.Width;

            flpProjectContainer.Width = w - 35; // kiri 24, kanan 11
            flpProjectContainer.Height = h - 80;
            ResizeProjectCards();

            // Empty state (kalau tidak ada proyek) ikut ukuran kartu.
            pnlEmptyState.Size = new Size(w, h - 56);
            int dx = (w - 1275) / 2; // geser isi yang tadinya di tengah
            lblEmptyTitle.Left = 542 + dx;
            lblEmptyDesc.Left = 380 + dx;
            btnNewProjectEmpty.Left = 590 + dx;
            btnJoinProjectEmpty.Left = 580 + dx;
        }

        private void RefreshHeader()
        {
            lblGreeting.Text = "Halo, " + Store.CurrentUserName;
        }

        private void SelectTab(bool shared)
        {
            _showShared = shared;
            lblTabMyProjects.Font = new Font("Segoe UI", 11, !shared ? FontStyle.Bold : FontStyle.Regular);
            lblTabMyProjects.ForeColor = shared
                ? ColorTranslator.FromHtml("#6B7280")
                : ColorTranslator.FromHtml("#4B1FE0");
            lblTabShared.Font = new Font("Segoe UI", 11, shared ? FontStyle.Bold : FontStyle.Regular);
            lblTabShared.ForeColor = shared
                ? ColorTranslator.FromHtml("#4B1FE0")
                : ColorTranslator.FromHtml("#6B7280");

            // Pindahkan garis indikator ke bawah tab aktif
            var active = shared ? lblTabShared : lblTabMyProjects;
            pnlTabIndicator.Left = active.Left;
            pnlTabIndicator.Width = active.Width;

            RefreshProjects();
        }

        public void RefreshProjects()
        {
            var list = _showShared ? Store.SharedProjects : Store.MyProjects;

            flpProjectContainer.Controls.Clear();
            foreach (var p in list)
            {
                var card = new ProjectCard();
                card.Margin = new Padding(12);
                card.Bind(p, _showShared);
                card.OpenClicked += (_, _) =>
                {
                    // Revisi Poin 2: Dashboard tertutup saat Detail dibuka,
                    // muncul lagi saat Detail ditutup.
                    Hide();
                    using var detail = new ProjectDetailForm(p);
                    detail.ShowDialog(this);
                    Show();
                    RefreshProjects(); // segarkan grid — Detail bisa mengubah/hapus proyek
                };
                flpProjectContainer.Controls.Add(card);

            }

            // Empty vs Filled State otomatis
            bool empty = list.Count == 0;
            pnlEmptyState.Visible = empty;
            flpProjectContainer.Visible = !empty;
            if (empty)
            {
                if (_showShared)
                {
                    lblEmptyTitle.Text = "Belum ada proyek yang dibagikan";
                    lblEmptyDesc.Text = "Minta kode unik 8 karakter dari pemilik proyek, lalu gabung untuk melihat progresnya.";
                    btnNewProjectEmpty.Visible = false;
                    btnJoinProjectEmpty.Visible = true;
                }
                else
                {
                    lblEmptyTitle.Text = "Belum ada proyek";
                    lblEmptyDesc.Text = "Mulai catat progres dan pendanaan dengan membuat proyek pertama.";
                    btnNewProjectEmpty.Visible = true;
                    btnJoinProjectEmpty.Visible = false;
                }
            }

            // Ekspor hanya di tab "Proyek Saya" dan bila ada proyek
            btnExport.Visible = !_showShared && list.Count > 0;
            ResizeProjectCards(); // kartu baru ikut lebar grid saat ini
        }

        private void pengaturanToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void flpProjectContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void akunPengaturanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Revisi Poin 2: Dashboard tertutup saat Account Settings dibuka.
            Hide();
            using var f = new AccountSettingsform();
            f.ShowDialog(this);
            Show();
            RefreshHeader(); // Revisi Poin 3: nama bisa berubah di Account Settings.

        }

        private void btnGabungProyek_Click(object sender, EventArgs e)
        {
            Form dialog = new Form();
            dialog.FormBorderStyle = FormBorderStyle.None;
            dialog.StartPosition = FormStartPosition.Manual;
            dialog.Bounds = this.RectangleToScreen(this.ClientRectangle);
            dialog.ShowInTaskbar = false;

            // Ambil gambar Dashboard saat ini
            Bitmap background = new Bitmap(
                this.ClientSize.Width,
                this.ClientSize.Height
            );

            this.DrawToBitmap(
                background,
                new Rectangle(Point.Empty, this.ClientSize)
            );

            // Berikan efek gelap transparan
            using (Graphics g = Graphics.FromImage(background))
            {
                using (SolidBrush brush = new SolidBrush(
                    Color.FromArgb(110, 15, 15, 30)))
                {
                    g.FillRectangle(
                        brush,
                        0,
                        0,
                        background.Width,
                        background.Height
                    );
                }
            }

            // Jadikan gambar Dashboard sebagai background popup
            dialog.BackgroundImage = background;
            dialog.BackgroundImageLayout = ImageLayout.Stretch;

            // Panel utama popup
            Panel popup = new Panel();
            popup.Size = new Size(360, 190);
            popup.BackColor = Color.White;
            popup.Location = new Point(
                (dialog.ClientSize.Width - popup.Width) / 2,
                (dialog.ClientSize.Height - popup.Height) / 2
            );

            dialog.Controls.Add(popup);

            // Judul
            Label lblJudul = new Label();
            lblJudul.Text = "Gabung Proyek";
            lblJudul.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(45, 45, 60);
            lblJudul.Location = new Point(20, 15);
            lblJudul.Size = new Size(230, 25);

            popup.Controls.Add(lblJudul);

            // Tombol X
            Button btnTutup = new Button();
            btnTutup.Text = "×";
            btnTutup.Font = new Font("Segoe UI", 12);
            btnTutup.Size = new Size(28, 28);
            btnTutup.Location = new Point(315, 10);
            btnTutup.FlatStyle = FlatStyle.Flat;
            btnTutup.FlatAppearance.BorderSize = 0;
            btnTutup.BackColor = Color.White;
            btnTutup.ForeColor = Color.Gray;
            btnTutup.Cursor = Cursors.Hand;
            btnTutup.Click += (s, ev) => dialog.Close();

            popup.Controls.Add(btnTutup);

            // Label kode
            Label lblKode = new Label();
            lblKode.Text = "Kode unik 8 karakter";
            lblKode.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblKode.ForeColor = Color.FromArgb(70, 70, 85);
            lblKode.Location = new Point(20, 65);
            lblKode.Size = new Size(250, 20);

            popup.Controls.Add(lblKode);

            // TextBox kode
            TextBox txtKode = new TextBox();
            txtKode.Font = new Font("Segoe UI", 10);
            txtKode.Location = new Point(20, 90);
            txtKode.Size = new Size(320, 27);
            txtKode.MaxLength = 8;
            txtKode.CharacterCasing = CharacterCasing.Upper;

            popup.Controls.Add(txtKode);

            // Pesan error
            Label lblError = new Label();
            lblError.Font = new Font("Segoe UI", 8);
            lblError.ForeColor = Color.FromArgb(235, 70, 90);
            lblError.Location = new Point(20, 120);
            lblError.Size = new Size(320, 20);

            popup.Controls.Add(lblError);

            // Tombol Batal
            Button btnBatal = new Button();
            btnBatal.Text = "Batal";
            btnBatal.Font = new Font("Segoe UI", 8, FontStyle.Regular);
            btnBatal.Size = new Size(65, 32);
            btnBatal.Location = new Point(215, 145);
            btnBatal.FlatStyle = FlatStyle.Flat;
            btnBatal.FlatAppearance.BorderColor = Color.LightGray;
            btnBatal.BackColor = Color.White;
            btnBatal.ForeColor = Color.Gray;
            btnBatal.Cursor = Cursors.Hand;
            btnBatal.Click += (s, ev) => dialog.Close();

            popup.Controls.Add(btnBatal);

            // Tombol Gabung
            Button btnGabung = new Button();
            btnGabung.Text = "Gabung";
            btnGabung.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnGabung.Size = new Size(70, 32);
            btnGabung.Location = new Point(285, 145);
            btnGabung.FlatStyle = FlatStyle.Flat;
            btnGabung.FlatAppearance.BorderSize = 0;
            btnGabung.BackColor = Color.FromArgb(92, 45, 230);
            btnGabung.ForeColor = Color.White;
            btnGabung.Cursor = Cursors.Hand;

            btnGabung.Click += (s, ev) =>
            {
                string kode = txtKode.Text.Trim();

                if (string.IsNullOrWhiteSpace(kode))
                {
                    lblError.Text = "Kode wajib diisi";
                    txtKode.Focus();
                    return;
                }

                if (kode.Length != 8)
                {
                    lblError.Text = "Kode harus terdiri dari 8 karakter";
                    txtKode.Focus();
                    return;
                }

                lblError.Text = "";

                MessageBox.Show(
                    "Format kode sudah benar.\n\nPengecekan kode proyek perlu dihubungkan ke database.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            popup.Controls.Add(btnGabung);

            // Tampilkan popup
            dialog.ShowDialog(this);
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

        private void FormDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
