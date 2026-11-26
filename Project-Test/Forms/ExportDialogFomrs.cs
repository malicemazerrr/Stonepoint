
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Project_Test.Forms
{
    public partial class ExportDialogFomrs : Form
    {
        public string SelectedFormat { get; private set; } = "CSV";

        public List<string> SelectedSections { get; private set; }
            = new List<string>();

        private CheckBox chkRingkasan;
        private CheckBox chkProgres;
        private CheckBox chkPembayaran;
        private CheckBox chkKomentar;

        private RadioButton rbCSV;
        private RadioButton rbExcel;

        public ExportDialogFomrs()
        {
            InitializeComponent();
            BuildExportUI();
        }

        public ExportDialogFomrs(Form owner) : this()
        {
            if (owner == null) return;

            Bitmap screenshot = new Bitmap(
                owner.ClientSize.Width,
                owner.ClientSize.Height
            );

            owner.DrawToBitmap(
                screenshot,
                new Rectangle(Point.Empty, owner.ClientSize)
            );

            using (Graphics g = Graphics.FromImage(screenshot))
            {
                using (SolidBrush brush = new SolidBrush(
                    Color.FromArgb(130, 20, 20, 30)))
                {
                    g.FillRectangle(
                        brush,
                        new Rectangle(Point.Empty, screenshot.Size)
                    );
                }
            }

            this.BackgroundImage = screenshot;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = owner.PointToScreen(Point.Empty);
            this.Size = owner.ClientSize;
        }

        private void BuildExportUI()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 245, 250);
            this.Size = new Size(900, 600);
            this.DoubleBuffered = true;

            Panel card = new Panel
            {
                Size = new Size(520, 470),
                BackColor = Color.White,
                Location = new Point(
                    (this.ClientSize.Width - 520) / 2,
                    (this.ClientSize.Height - 470) / 2
                ),
                Anchor = AnchorStyles.None
            };

            this.Controls.Add(card);

            Label lblTitle = new Label
            {
                Text = "Export Data Proyek",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 40),
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Pilih informasi dan format file yang ingin diekspor.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(32, 62),
                AutoSize = true
            };

            Button btnClose = new Button
            {
                Text = "×",
                Font = new Font("Segoe UI", 18),
                ForeColor = Color.Gray,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(35, 35),
                Location = new Point(455, 20),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            Label lblData = new Label
            {
                Text = "Pilih Data yang Diekspor",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(32, 115),
                AutoSize = true
            };

            chkRingkasan = CreateCheckBox(
                "Ringkasan Proyek", 155);

            chkProgres = CreateCheckBox(
                "Tahapan Progres", 200);

            chkPembayaran = CreateCheckBox(
                "Informasi Pembayaran", 245);

            chkKomentar = CreateCheckBox(
                "Komentar Proyek", 290);

            Label lblFormat = new Label
            {
                Text = "Format File",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(32, 345),
                AutoSize = true
            };

            rbCSV = new RadioButton
            {
                Text = "CSV (.csv)",
                Font = new Font("Segoe UI", 10),
                Location = new Point(35, 380),
                AutoSize = true,
                Checked = true
            };

            rbExcel = new RadioButton
            {
                Text = "Excel (.xlsx)",
                Font = new Font("Segoe UI", 10),
                Location = new Point(180, 380),
                AutoSize = true
            };

            Button btnCancel = new Button
            {
                Text = "Batal",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(100, 40),
                Location = new Point(285, 410),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(70, 70, 80),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(220, 220, 230);

            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            Button btnExport = new Button
            {
                Text = "Export",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(100, 40),
                Location = new Point(395, 410),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnExport.FlatAppearance.BorderSize = 0;

            btnExport.Click += (s, e) =>
            {
                SelectedSections.Clear();

                if (chkRingkasan.Checked)
                    SelectedSections.Add("Ringkasan Proyek");

                if (chkProgres.Checked)
                    SelectedSections.Add("Tahapan Progres");

                if (chkPembayaran.Checked)
                    SelectedSections.Add("Informasi Pembayaran");

                if (chkKomentar.Checked)
                    SelectedSections.Add("Komentar Proyek");

                if (SelectedSections.Count == 0)
                {
                    MessageBox.Show(
                        "Pilih minimal satu data yang ingin diekspor.",
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                SelectedFormat = rbExcel.Checked ? "Excel" : "CSV";

                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSubtitle,
                btnClose,
                lblData,
                chkRingkasan,
                chkProgres,
                chkPembayaran,
                chkKomentar,
                lblFormat,
                rbCSV,
                rbExcel,
                btnCancel,
                btnExport
            });
        }

        private CheckBox CreateCheckBox(string text, int y)
        {
            return new CheckBox
            {
                Text = text,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(60, 60, 70),
                Location = new Point(35, y),
                AutoSize = true,
                Checked = true
            };
        }
        private void ExportDialogFomrs_Load(object sender, EventArgs e)
        {

        }
    }
}
