using MaterialSkin.Controls;

namespace Project_Test
{
    partial class FormDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDashboard));
            pnlEmptyState = new ReaLTaiizor.Controls.PoisonPanel();
            btnJoinProjectEmpty = new MaterialButton();
            btnNewProjectEmpty = new MaterialButton();
            lblEmptyDesc = new Label();
            lblEmptyTitle = new Label();
            flpProjectContainer = new FlowLayoutPanel();
            btnNewProjectTop = new MaterialButton();
            pnlHeader = new Panel();
            pictureBox1 = new PictureBox();
            btnProfileAvatar = new ReaLTaiizor.Controls.HopeButton();
            lblGreeting = new Label();
            PicLogo = new ReaLTaiizor.Controls.HopePictureBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            akunPengaturanToolStripMenuItem = new ToolStripMenuItem();
            keluarToolStripMenuItem = new ToolStripMenuItem();
            lblTittle = new Label();
            btnGabungProyek = new MaterialButton();
            btnExport = new MaterialButton();
            pnlMainCard = new ReaLTaiizor.Controls.PoisonPanel();
            pnlTabIndicator = new Panel();
            panel2 = new Panel();
            lblTabMyProjects = new Label();
            lblTabShared = new Label();
            pnlEmptyState.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            contextMenuStrip1.SuspendLayout();
            pnlMainCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEmptyState
            // 
            pnlEmptyState.BackColor = Color.White;
            pnlEmptyState.Controls.Add(btnJoinProjectEmpty);
            pnlEmptyState.Controls.Add(btnNewProjectEmpty);
            pnlEmptyState.Controls.Add(lblEmptyDesc);
            pnlEmptyState.Controls.Add(lblEmptyTitle);
            pnlEmptyState.HorizontalScrollbarBarColor = true;
            pnlEmptyState.HorizontalScrollbarHighlightOnWheel = false;
            pnlEmptyState.HorizontalScrollbarSize = 10;
            pnlEmptyState.Location = new Point(0, 56);
            pnlEmptyState.Name = "pnlEmptyState";
            pnlEmptyState.Size = new Size(1275, 526);
            pnlEmptyState.TabIndex = 1;
            pnlEmptyState.VerticalScrollbarBarColor = true;
            pnlEmptyState.VerticalScrollbarHighlightOnWheel = false;
            pnlEmptyState.VerticalScrollbarSize = 10;
            pnlEmptyState.Visible = false;
            // 
            // btnJoinProjectEmpty
            // 
            btnJoinProjectEmpty.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnJoinProjectEmpty.Density = MaterialButton.MaterialButtonDensity.Default;
            btnJoinProjectEmpty.Depth = 0;
            btnJoinProjectEmpty.HighEmphasis = true;
            btnJoinProjectEmpty.Icon = null;
            btnJoinProjectEmpty.Location = new Point(580, 335);
            btnJoinProjectEmpty.Margin = new Padding(4, 6, 4, 6);
            btnJoinProjectEmpty.MouseState = MaterialSkin.MouseState.HOVER;
            btnJoinProjectEmpty.Name = "btnJoinProjectEmpty";
            btnJoinProjectEmpty.NoAccentTextColor = Color.Empty;
            btnJoinProjectEmpty.Size = new Size(140, 36);
            btnJoinProjectEmpty.TabIndex = 6;
            btnJoinProjectEmpty.Text = "Gabung proyek";
            btnJoinProjectEmpty.Type = MaterialButton.MaterialButtonType.Outlined;
            btnJoinProjectEmpty.UseAccentColor = false;
            btnJoinProjectEmpty.UseVisualStyleBackColor = true;
            btnJoinProjectEmpty.Visible = false;
            // 
            // btnNewProjectEmpty
            // 
            btnNewProjectEmpty.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNewProjectEmpty.Density = MaterialButton.MaterialButtonDensity.Default;
            btnNewProjectEmpty.Depth = 0;
            btnNewProjectEmpty.HighEmphasis = true;
            btnNewProjectEmpty.Icon = null;
            btnNewProjectEmpty.Location = new Point(590, 287);
            btnNewProjectEmpty.Margin = new Padding(4, 6, 4, 6);
            btnNewProjectEmpty.MouseState = MaterialSkin.MouseState.HOVER;
            btnNewProjectEmpty.Name = "btnNewProjectEmpty";
            btnNewProjectEmpty.NoAccentTextColor = Color.Empty;
            btnNewProjectEmpty.Size = new Size(130, 36);
            btnNewProjectEmpty.TabIndex = 5;
            btnNewProjectEmpty.Text = "+ Proyek Baru";
            btnNewProjectEmpty.Type = MaterialButton.MaterialButtonType.Contained;
            btnNewProjectEmpty.UseAccentColor = false;
            btnNewProjectEmpty.UseVisualStyleBackColor = true;
            // 
            // lblEmptyDesc
            // 
            lblEmptyDesc.AutoSize = true;
            lblEmptyDesc.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmptyDesc.Location = new Point(380, 248);
            lblEmptyDesc.Name = "lblEmptyDesc";
            lblEmptyDesc.Size = new Size(554, 23);
            lblEmptyDesc.TabIndex = 4;
            lblEmptyDesc.Text = "Mulai catat progres dan pendanaan dengan membuat proyek pertama.";
            // 
            // lblEmptyTitle
            // 
            lblEmptyTitle.AutoSize = true;
            lblEmptyTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmptyTitle.Location = new Point(542, 205);
            lblEmptyTitle.Name = "lblEmptyTitle";
            lblEmptyTitle.Size = new Size(211, 31);
            lblEmptyTitle.TabIndex = 3;
            lblEmptyTitle.Text = "Belum Ada Proyek";
            // 
            // flpProjectContainer
            // 
            flpProjectContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flpProjectContainer.AutoScroll = true;
            flpProjectContainer.Location = new Point(24, 60);
            flpProjectContainer.Name = "flpProjectContainer";
            flpProjectContainer.Size = new Size(1240, 460);
            flpProjectContainer.TabIndex = 7;
            flpProjectContainer.Paint += flpProjectContainer_Paint;
            // 
            // btnNewProjectTop
            // 
            btnNewProjectTop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewProjectTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnNewProjectTop.BackColor = Color.FromArgb(75, 31, 224);
            btnNewProjectTop.Density = MaterialButton.MaterialButtonDensity.Default;
            btnNewProjectTop.Depth = 0;
            btnNewProjectTop.HighEmphasis = true;
            btnNewProjectTop.Icon = null;
            btnNewProjectTop.Location = new Point(1205, 115);
            btnNewProjectTop.Margin = new Padding(4, 6, 4, 6);
            btnNewProjectTop.MouseState = MaterialSkin.MouseState.HOVER;
            btnNewProjectTop.Name = "btnNewProjectTop";
            btnNewProjectTop.NoAccentTextColor = Color.Empty;
            btnNewProjectTop.Size = new Size(130, 36);
            btnNewProjectTop.TabIndex = 2;
            btnNewProjectTop.Text = "+ Proyek Baru";
            btnNewProjectTop.Type = MaterialButton.MaterialButtonType.Contained;
            btnNewProjectTop.UseAccentColor = false;
            btnNewProjectTop.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Controls.Add(btnProfileAvatar);
            pnlHeader.Controls.Add(lblGreeting);
            pnlHeader.Controls.Add(PicLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1420, 73);
            pnlHeader.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Stonepoint;
            pictureBox1.Location = new Point(103, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(185, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnProfileAvatar
            // 
            btnProfileAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProfileAvatar.BorderColor = Color.FromArgb(220, 223, 230);
            btnProfileAvatar.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnProfileAvatar.DangerColor = Color.FromArgb(245, 108, 108);
            btnProfileAvatar.DefaultColor = Color.FromArgb(255, 255, 255);
            btnProfileAvatar.Font = new Font("Segoe UI", 12F);
            btnProfileAvatar.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnProfileAvatar.InfoColor = Color.FromArgb(144, 147, 153);
            btnProfileAvatar.Location = new Point(1299, 21);
            btnProfileAvatar.Margin = new Padding(3, 1, 3, 1);
            btnProfileAvatar.Name = "btnProfileAvatar";
            btnProfileAvatar.PrimaryColor = Color.FromArgb(75, 31, 224);
            btnProfileAvatar.Size = new Size(36, 36);
            btnProfileAvatar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnProfileAvatar.TabIndex = 3;
            btnProfileAvatar.Text = "N";
            btnProfileAvatar.TextColor = Color.White;
            btnProfileAvatar.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // lblGreeting
            // 
            lblGreeting.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGreeting.AutoSize = true;
            lblGreeting.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGreeting.Location = new Point(1206, 27);
            lblGreeting.Name = "lblGreeting";
            lblGreeting.Size = new Size(87, 23);
            lblGreeting.TabIndex = 2;
            lblGreeting.Text = "Halo, Noe";
            // 
            // PicLogo
            // 
            PicLogo.BackColor = Color.FromArgb(192, 196, 204);
            PicLogo.BackgroundImageLayout = ImageLayout.Center;
            PicLogo.ErrorImage = null;
            PicLogo.Image = Properties.Resources.logo;
            PicLogo.ImageLocation = "";
            PicLogo.InitialImage = null;
            PicLogo.Location = new Point(61, 21);
            PicLogo.Name = "PicLogo";
            PicLogo.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            PicLogo.Size = new Size(36, 36);
            PicLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            PicLogo.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            PicLogo.TabIndex = 0;
            PicLogo.TabStop = false;
            PicLogo.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { akunPengaturanToolStripMenuItem, keluarToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(219, 52);
            // 
            // akunPengaturanToolStripMenuItem
            // 
            akunPengaturanToolStripMenuItem.Name = "akunPengaturanToolStripMenuItem";
            akunPengaturanToolStripMenuItem.Size = new Size(218, 24);
            akunPengaturanToolStripMenuItem.Text = "Akun dan Pengaturan";
            akunPengaturanToolStripMenuItem.Click += akunPengaturanToolStripMenuItem_Click;
            // 
            // keluarToolStripMenuItem
            // 
            keluarToolStripMenuItem.ForeColor = Color.Red;
            keluarToolStripMenuItem.Name = "keluarToolStripMenuItem";
            keluarToolStripMenuItem.Size = new Size(218, 24);
            keluarToolStripMenuItem.Text = "Keluar";
            // 
            // lblTittle
            // 
            lblTittle.AutoSize = true;
            lblTittle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTittle.Location = new Point(61, 113);
            lblTittle.Name = "lblTittle";
            lblTittle.Size = new Size(159, 38);
            lblTittle.TabIndex = 4;
            lblTittle.Text = "Dashboard";
            // 
            // btnGabungProyek
            // 
            btnGabungProyek.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGabungProyek.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGabungProyek.Density = MaterialButton.MaterialButtonDensity.Default;
            btnGabungProyek.Depth = 0;
            btnGabungProyek.ForeColor = Color.White;
            btnGabungProyek.HighEmphasis = true;
            btnGabungProyek.Icon = null;
            btnGabungProyek.Location = new Point(1058, 115);
            btnGabungProyek.Margin = new Padding(4, 6, 4, 6);
            btnGabungProyek.MouseState = MaterialSkin.MouseState.HOVER;
            btnGabungProyek.Name = "btnGabungProyek";
            btnGabungProyek.NoAccentTextColor = Color.Empty;
            btnGabungProyek.Size = new Size(140, 36);
            btnGabungProyek.TabIndex = 5;
            btnGabungProyek.Text = "Gabung Proyek";
            btnGabungProyek.Type = MaterialButton.MaterialButtonType.Outlined;
            btnGabungProyek.UseAccentColor = false;
            btnGabungProyek.UseVisualStyleBackColor = true;
            btnGabungProyek.Click += btnGabungProyek_Click;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExport.Density = MaterialButton.MaterialButtonDensity.Default;
            btnExport.Depth = 0;
            btnExport.ForeColor = Color.White;
            btnExport.HighEmphasis = true;
            btnExport.Icon = null;
            btnExport.Location = new Point(973, 115);
            btnExport.Margin = new Padding(4, 6, 4, 6);
            btnExport.MouseState = MaterialSkin.MouseState.HOVER;
            btnExport.Name = "btnExport";
            btnExport.NoAccentTextColor = Color.Empty;
            btnExport.Size = new Size(77, 36);
            btnExport.TabIndex = 6;
            btnExport.Text = "Export";
            btnExport.Type = MaterialButton.MaterialButtonType.Outlined;
            btnExport.UseAccentColor = false;
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.Controls.Add(pnlTabIndicator);
            pnlMainCard.Controls.Add(panel2);
            pnlMainCard.Controls.Add(flpProjectContainer);
            pnlMainCard.Controls.Add(lblTabMyProjects);
            pnlMainCard.Controls.Add(lblTabShared);
            pnlMainCard.Controls.Add(pnlEmptyState);
            pnlMainCard.HorizontalScrollbarBarColor = true;
            pnlMainCard.HorizontalScrollbarHighlightOnWheel = false;
            pnlMainCard.HorizontalScrollbarSize = 10;
            pnlMainCard.Location = new Point(61, 160);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1275, 540);
            pnlMainCard.TabIndex = 7;
            pnlMainCard.VerticalScrollbarBarColor = true;
            pnlMainCard.VerticalScrollbarHighlightOnWheel = false;
            pnlMainCard.VerticalScrollbarSize = 10;
            // 
            // pnlTabIndicator
            // 
            pnlTabIndicator.BackColor = Color.FromArgb(75, 31, 224);
            pnlTabIndicator.Location = new Point(24, 48);
            pnlTabIndicator.Name = "pnlTabIndicator";
            pnlTabIndicator.Size = new Size(110, 2);
            pnlTabIndicator.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(226, 232, 240);
            panel2.Location = new Point(164, 49);
            panel2.Name = "panel2";
            panel2.Size = new Size(180, 1);
            panel2.TabIndex = 4;
            // 
            // lblTabMyProjects
            // 
            lblTabMyProjects.AutoSize = true;
            lblTabMyProjects.BackColor = Color.White;
            lblTabMyProjects.Cursor = Cursors.Hand;
            lblTabMyProjects.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTabMyProjects.ForeColor = Color.FromArgb(75, 31, 224);
            lblTabMyProjects.Location = new Point(24, 18);
            lblTabMyProjects.Name = "lblTabMyProjects";
            lblTabMyProjects.Size = new Size(116, 25);
            lblTabMyProjects.TabIndex = 5;
            lblTabMyProjects.Text = "Proyek Saya";
            // 
            // lblTabShared
            // 
            lblTabShared.AutoSize = true;
            lblTabShared.BackColor = Color.White;
            lblTabShared.Cursor = Cursors.Hand;
            lblTabShared.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTabShared.ForeColor = Color.FromArgb(107, 114, 128);
            lblTabShared.Location = new Point(150, 16);
            lblTabShared.Name = "lblTabShared";
            lblTabShared.Size = new Size(194, 25);
            lblTabShared.TabIndex = 3;
            lblTabShared.Text = "Proyek Yang Dibagikan";
            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 246, 251);
            ClientSize = new Size(1420, 774);
            Controls.Add(btnExport);
            Controls.Add(btnGabungProyek);
            Controls.Add(btnNewProjectTop);
            Controls.Add(lblTittle);
            Controls.Add(pnlHeader);
            Controls.Add(pnlMainCard);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stonepoint - Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += FormDashboard_Load;
            pnlEmptyState.ResumeLayout(false);
            pnlEmptyState.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ReaLTaiizor.Controls.PoisonPanel pnlEmptyState;
        private Panel pnlHeader;
        private ReaLTaiizor.Controls.HopePictureBox PicLogo;
        private MaterialSkin.Controls.MaterialButton btnTambahProyek;
        private Label lblGreeting;
        private ReaLTaiizor.Controls.HopeButton btnProfileAvatar;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem akunPengaturanToolStripMenuItem;
        private ToolStripMenuItem keluarToolStripMenuItem;
        private Label lblTittle;
        private MaterialSkin.Controls.MaterialButton btnGabungProyek;
        private MaterialSkin.Controls.MaterialButton btnExport;
        private ReaLTaiizor.Controls.PoisonPanel pnlMainCard;
        private Label lblMyProjects;
        private Label lblTabProjectShared;
        private Panel pnlTabIndicator;
        private MaterialButton btnNewProjectTop;
        private Panel panel2;
        private Label lblTabShared;
        private MaterialSkin.Controls.MaterialButton btnNewProjectEmpty;
        private Label lblEmptyDesc;
        private Label lblEmptyTitle;
        private MaterialSkin.Controls.MaterialButton btnJoinProjectEmpty;
        private FlowLayoutPanel flpProjectContainer;
        private Label lblTabMyProjects;
        private PictureBox pictureBox1;
    }
}
