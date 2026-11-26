namespace Project_Test
{
    partial class ProjectDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectDetailForm));
            pnlHeader = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            lblAppName = new Label();
            btnProfileAvatar = new ReaLTaiizor.Controls.HopeButton();
            PicLogo = new ReaLTaiizor.Controls.HopePictureBox();
            lblGreeting = new Label();
            btnBack = new MaterialSkin.Controls.MaterialButton();
            pnlHeaderCard = new Panel();
            btnDelete = new Button();
            btnEdit = new MaterialSkin.Controls.MaterialButton();
            btnExport = new MaterialSkin.Controls.MaterialButton();
            btnCopyCode = new MaterialSkin.Controls.MaterialButton();
            lblCode = new Label();
            lblDeadlineCaption = new Label();
            lblStatus = new Label();
            lblDeadline = new Label();
            lblOwner = new Label();
            lblRole = new Label();
            lblTitle = new Label();
            panelSummary = new Panel();
            panel3 = new Panel();
            lblPill = new Label();
            lblRemaining = new Label();
            label5 = new Label();
            panel2 = new Panel();
            lblPaid = new Label();
            label3 = new Label();
            panel1 = new Panel();
            lblTotal = new Label();
            lblJudul = new Label();
            panelSumm = new Panel();
            pnlTabIndicatorDetail = new Panel();
            lblTabComment = new Label();
            lblTabPayment = new Label();
            lblTabProgress = new Label();
            panelComments = new Panel();
            btnSendComment = new MaterialSkin.Controls.MaterialButton();
            txtComment = new ReaLTaiizor.Controls.HopeTextBox();
            flowComments = new FlowLayoutPanel();
            panelProgress = new Panel();
            flowProgress = new FlowLayoutPanel();
            btnAddProgress = new MaterialSkin.Controls.MaterialButton();
            panelPayment = new Panel();
            btnAddPayment = new MaterialSkin.Controls.MaterialButton();
            gridPayments = new DataGridView();
            Tipe = new DataGridViewTextBoxColumn();
            Jumlah = new DataGridViewTextBoxColumn();
            Tanggal = new DataGridViewTextBoxColumn();
            Bukti = new DataGridViewLinkColumn();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            pnlHeaderCard.SuspendLayout();
            panelSummary.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panelSumm.SuspendLayout();
            panelComments.SuspendLayout();
            panelProgress.SuspendLayout();
            panelPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPayments).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblAppName);
            pnlHeader.Controls.Add(btnProfileAvatar);
            pnlHeader.Controls.Add(PicLogo);
            pnlHeader.Controls.Add(lblGreeting);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1307, 64);
            pnlHeader.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Stonepoint;
            pictureBox1.Location = new Point(97, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(185, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 184, 160);
            label1.Location = new Point(164, 20);
            label1.Name = "label1";
            label1.Size = new Size(72, 31);
            label1.TabIndex = 5;
            label1.Text = "point";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.FromArgb(75, 31, 224);
            lblAppName.Location = new Point(97, 21);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(75, 31);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Stone";
            lblAppName.Click += label1_Click;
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
            btnProfileAvatar.Location = new Point(1219, 16);
            btnProfileAvatar.Margin = new Padding(3, 1, 3, 1);
            btnProfileAvatar.Name = "btnProfileAvatar";
            btnProfileAvatar.PrimaryColor = Color.FromArgb(75, 31, 224);
            btnProfileAvatar.Size = new Size(36, 36);
            btnProfileAvatar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnProfileAvatar.TabIndex = 4;
            btnProfileAvatar.Text = "N";
            btnProfileAvatar.TextColor = Color.White;
            btnProfileAvatar.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // PicLogo
            // 
            PicLogo.BackColor = Color.FromArgb(192, 196, 204);
            PicLogo.BackgroundImageLayout = ImageLayout.Center;
            PicLogo.ErrorImage = null;
            PicLogo.Image = Properties.Resources.logo;
            PicLogo.ImageLocation = "";
            PicLogo.InitialImage = null;
            PicLogo.Location = new Point(55, 15);
            PicLogo.Name = "PicLogo";
            PicLogo.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            PicLogo.Size = new Size(36, 36);
            PicLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            PicLogo.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            PicLogo.TabIndex = 2;
            PicLogo.TabStop = false;
            PicLogo.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // lblGreeting
            // 
            lblGreeting.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGreeting.AutoSize = true;
            lblGreeting.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGreeting.Location = new Point(1126, 26);
            lblGreeting.Name = "lblGreeting";
            lblGreeting.Size = new Size(87, 23);
            lblGreeting.TabIndex = 1;
            lblGreeting.Text = "Halo, Noe";
            // 
            // btnBack
            // 
            btnBack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnBack.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnBack.Depth = 0;
            btnBack.HighEmphasis = true;
            btnBack.Icon = null;
            btnBack.Location = new Point(24, 76);
            btnBack.Margin = new Padding(4, 6, 4, 6);
            btnBack.MouseState = MaterialSkin.MouseState.HOVER;
            btnBack.Name = "btnBack";
            btnBack.NoAccentTextColor = Color.Empty;
            btnBack.Size = new Size(210, 36);
            btnBack.TabIndex = 1;
            btnBack.Text = " < Kembali ke Dashboard";
            btnBack.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnBack.UseAccentColor = false;
            btnBack.UseVisualStyleBackColor = true;
            // 
            // pnlHeaderCard
            // 
            pnlHeaderCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderCard.BackColor = Color.White;
            pnlHeaderCard.Controls.Add(btnDelete);
            pnlHeaderCard.Controls.Add(btnEdit);
            pnlHeaderCard.Controls.Add(btnExport);
            pnlHeaderCard.Controls.Add(btnCopyCode);
            pnlHeaderCard.Controls.Add(lblCode);
            pnlHeaderCard.Controls.Add(lblDeadlineCaption);
            pnlHeaderCard.Controls.Add(lblStatus);
            pnlHeaderCard.Controls.Add(lblDeadline);
            pnlHeaderCard.Controls.Add(lblOwner);
            pnlHeaderCard.Controls.Add(lblRole);
            pnlHeaderCard.Controls.Add(lblTitle);
            pnlHeaderCard.Location = new Point(24, 120);
            pnlHeaderCard.Name = "pnlHeaderCard";
            pnlHeaderCard.Size = new Size(1253, 110);
            pnlHeaderCard.TabIndex = 2;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(217, 50, 69);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.FromArgb(217, 50, 69);
            btnDelete.Location = new Point(1171, 55);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(78, 36);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "HAPUS";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnEdit.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnEdit.Depth = 0;
            btnEdit.HighEmphasis = true;
            btnEdit.Icon = null;
            btnEdit.Location = new Point(1101, 55);
            btnEdit.Margin = new Padding(4, 6, 4, 6);
            btnEdit.MouseState = MaterialSkin.MouseState.HOVER;
            btnEdit.Name = "btnEdit";
            btnEdit.NoAccentTextColor = Color.Empty;
            btnEdit.Size = new Size(64, 36);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "Ubah";
            btnEdit.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnEdit.UseAccentColor = false;
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExport.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnExport.Depth = 0;
            btnExport.HighEmphasis = true;
            btnExport.Icon = null;
            btnExport.Location = new Point(1016, 55);
            btnExport.Margin = new Padding(4, 6, 4, 6);
            btnExport.MouseState = MaterialSkin.MouseState.HOVER;
            btnExport.Name = "btnExport";
            btnExport.NoAccentTextColor = Color.Empty;
            btnExport.Size = new Size(77, 36);
            btnExport.TabIndex = 8;
            btnExport.Text = "Ekspor";
            btnExport.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnExport.UseAccentColor = false;
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnCopyCode
            // 
            btnCopyCode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopyCode.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCopyCode.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCopyCode.Depth = 0;
            btnCopyCode.HighEmphasis = true;
            btnCopyCode.Icon = null;
            btnCopyCode.Location = new Point(944, 55);
            btnCopyCode.Margin = new Padding(4, 6, 4, 6);
            btnCopyCode.MouseState = MaterialSkin.MouseState.HOVER;
            btnCopyCode.Name = "btnCopyCode";
            btnCopyCode.NoAccentTextColor = Color.Empty;
            btnCopyCode.Size = new Size(64, 36);
            btnCopyCode.TabIndex = 7;
            btnCopyCode.Text = "Salin";
            btnCopyCode.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnCopyCode.UseAccentColor = false;
            btnCopyCode.UseVisualStyleBackColor = true;
            btnCopyCode.Click += materialButton1_Click;
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.ForeColor = Color.FromArgb(107, 114, 128);
            lblCode.Location = new Point(799, 62);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(138, 23);
            lblCode.TabIndex = 6;
            lblCode.Text = "Kode: AB12CD34";
            // 
            // lblDeadlineCaption
            // 
            lblDeadlineCaption.AutoSize = true;
            lblDeadlineCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeadlineCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblDeadlineCaption.Location = new Point(585, 38);
            lblDeadlineCaption.Name = "lblDeadlineCaption";
            lblDeadlineCaption.Size = new Size(72, 20);
            lblDeadlineCaption.TabIndex = 5;
            lblDeadlineCaption.Text = "Deadline:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(75, 31, 224);
            lblStatus.Location = new Point(703, 62);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(90, 23);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "● Berjalan";
            lblStatus.Click += lblStatus_Click;
            // 
            // lblDeadline
            // 
            lblDeadline.AutoSize = true;
            lblDeadline.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeadline.Location = new Point(585, 62);
            lblDeadline.Name = "lblDeadline";
            lblDeadline.Size = new Size(112, 23);
            lblDeadline.TabIndex = 3;
            lblDeadline.Text = "20 Nov 2026";
            lblDeadline.Click += label1_Click_2;
            // 
            // lblOwner
            // 
            lblOwner.AutoSize = true;
            lblOwner.BackColor = Color.White;
            lblOwner.ForeColor = Color.FromArgb(107, 114, 128);
            lblOwner.Location = new Point(140, 62);
            lblOwner.Name = "lblOwner";
            lblOwner.Size = new Size(280, 23);
            lblOwner.TabIndex = 2;
            lblOwner.Text = "Pemilik: Noe · Diterima 12 Sep 2026";
            lblOwner.Click += label2_Click;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.BackColor = Color.FromArgb(247, 246, 251);
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRole.ForeColor = Color.FromArgb(75, 31, 224);
            lblRole.Location = new Point(32, 62);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(51, 20);
            lblRole.TabIndex = 1;
            lblRole.Text = "label1";
            lblRole.Click += label1_Click_1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(354, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Website Toko Nusa";
            // 
            // panelSummary
            // 
            panelSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelSummary.Controls.Add(panel3);
            panelSummary.Controls.Add(panel2);
            panelSummary.Controls.Add(panel1);
            panelSummary.Location = new Point(24, 242);
            panelSummary.Name = "panelSummary";
            panelSummary.Size = new Size(1253, 84);
            panelSummary.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblPill);
            panel3.Controls.Add(lblRemaining);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(867, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(386, 84);
            panel3.TabIndex = 2;
            // 
            // lblPill
            // 
            lblPill.AutoSize = true;
            lblPill.BorderStyle = BorderStyle.FixedSingle;
            lblPill.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPill.ForeColor = Color.FromArgb(0, 184, 160);
            lblPill.Location = new Point(124, 33);
            lblPill.Name = "lblPill";
            lblPill.Padding = new Padding(4, 2, 4, 2);
            lblPill.Size = new Size(76, 26);
            lblPill.TabIndex = 2;
            lblPill.Text = "✓ Lunas";
            // 
            // lblRemaining
            // 
            lblRemaining.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.Location = new Point(257, 33);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(59, 23);
            lblRemaining.TabIndex = 1;
            lblRemaining.Text = "label6";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(107, 114, 128);
            label5.Location = new Point(15, 33);
            label5.Name = "label5";
            label5.Size = new Size(103, 23);
            label5.TabIndex = 0;
            label5.Text = "Sisa Tagihan";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.White;
            panel2.Controls.Add(lblPaid);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(419, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(428, 84);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // lblPaid
            // 
            lblPaid.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPaid.AutoSize = true;
            lblPaid.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaid.Location = new Point(294, 31);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(59, 23);
            lblPaid.TabIndex = 1;
            lblPaid.Text = "label4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(13, 33);
            label3.Name = "label3";
            label3.Size = new Size(121, 23);
            label3.TabIndex = 0;
            label3.Text = "Sudah Dibayar";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(lblJudul);
            panel1.Location = new Point(3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(397, 84);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint_1;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(266, 31);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(69, 23);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "lbltotal";
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = Color.FromArgb(107, 114, 128);
            lblJudul.Location = new Point(29, 33);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(91, 23);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Total Biaya";
            // 
            // panelSumm
            // 
            panelSumm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelSumm.Controls.Add(pnlTabIndicatorDetail);
            panelSumm.Controls.Add(lblTabComment);
            panelSumm.Controls.Add(lblTabPayment);
            panelSumm.Controls.Add(lblTabProgress);
            panelSumm.Location = new Point(24, 343);
            panelSumm.Name = "panelSumm";
            panelSumm.Size = new Size(1253, 534);
            panelSumm.TabIndex = 4;
            panelSumm.Paint += panel4_Paint;
            // 
            // pnlTabIndicatorDetail
            // 
            pnlTabIndicatorDetail.BackColor = Color.FromArgb(75, 31, 224);
            pnlTabIndicatorDetail.Location = new Point(37, 39);
            pnlTabIndicatorDetail.Name = "pnlTabIndicatorDetail";
            pnlTabIndicatorDetail.Size = new Size(75, 2);
            pnlTabIndicatorDetail.TabIndex = 3;
            // 
            // lblTabComment
            // 
            lblTabComment.AutoSize = true;
            lblTabComment.Cursor = Cursors.Hand;
            lblTabComment.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTabComment.ForeColor = Color.FromArgb(107, 114, 128);
            lblTabComment.Location = new Point(318, 11);
            lblTabComment.Name = "lblTabComment";
            lblTabComment.Size = new Size(89, 25);
            lblTabComment.TabIndex = 2;
            lblTabComment.Text = "Komentar";
            // 
            // lblTabPayment
            // 
            lblTabPayment.AutoSize = true;
            lblTabPayment.Cursor = Cursors.Hand;
            lblTabPayment.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTabPayment.ForeColor = Color.FromArgb(107, 114, 128);
            lblTabPayment.Location = new Point(158, 11);
            lblTabPayment.Name = "lblTabPayment";
            lblTabPayment.Size = new Size(109, 25);
            lblTabPayment.TabIndex = 1;
            lblTabPayment.Text = "Pembayaran";
            // 
            // lblTabProgress
            // 
            lblTabProgress.AutoSize = true;
            lblTabProgress.Cursor = Cursors.Hand;
            lblTabProgress.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTabProgress.ForeColor = Color.FromArgb(75, 31, 224);
            lblTabProgress.Location = new Point(32, 11);
            lblTabProgress.Name = "lblTabProgress";
            lblTabProgress.Size = new Size(85, 25);
            lblTabProgress.TabIndex = 0;
            lblTabProgress.Text = "Progress";
            // 
            // panelComments
            // 
            panelComments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelComments.Controls.Add(btnSendComment);
            panelComments.Controls.Add(txtComment);
            panelComments.Controls.Add(flowComments);
            panelComments.ForeColor = Color.FromArgb(247, 246, 251);
            panelComments.Location = new Point(24, 385);
            panelComments.Name = "panelComments";
            panelComments.Size = new Size(1253, 489);
            panelComments.TabIndex = 0;
            panelComments.Visible = false;
            panelComments.Paint += panelComment_Paint;
            // 
            // btnSendComment
            // 
            btnSendComment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSendComment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSendComment.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSendComment.Depth = 0;
            btnSendComment.HighEmphasis = true;
            btnSendComment.Icon = null;
            btnSendComment.Location = new Point(1167, 426);
            btnSendComment.Margin = new Padding(4, 6, 4, 6);
            btnSendComment.MouseState = MaterialSkin.MouseState.HOVER;
            btnSendComment.Name = "btnSendComment";
            btnSendComment.NoAccentTextColor = Color.Empty;
            btnSendComment.Size = new Size(64, 36);
            btnSendComment.TabIndex = 1;
            btnSendComment.Text = "Kirim";
            btnSendComment.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSendComment.UseAccentColor = false;
            btnSendComment.UseVisualStyleBackColor = true;
            // 
            // txtComment
            // 
            txtComment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtComment.BackColor = Color.White;
            txtComment.BaseColor = Color.FromArgb(44, 55, 66);
            txtComment.BorderColorA = Color.FromArgb(64, 158, 255);
            txtComment.BorderColorB = Color.FromArgb(220, 223, 230);
            txtComment.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtComment.ForeColor = Color.FromArgb(48, 49, 51);
            txtComment.Hint = "";
            txtComment.Location = new Point(20, 423);
            txtComment.MaxLength = 32767;
            txtComment.Multiline = false;
            txtComment.Name = "txtComment";
            txtComment.PasswordChar = '\0';
            txtComment.ScrollBars = ScrollBars.None;
            txtComment.SelectedText = "";
            txtComment.SelectionLength = 0;
            txtComment.SelectionStart = 0;
            txtComment.Size = new Size(1121, 39);
            txtComment.TabIndex = 0;
            txtComment.TabStop = false;
            txtComment.UseSystemPasswordChar = false;
            // 
            // flowComments
            // 
            flowComments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowComments.AutoScroll = true;
            flowComments.FlowDirection = FlowDirection.TopDown;
            flowComments.Location = new Point(0, 0);
            flowComments.Name = "flowComments";
            flowComments.Size = new Size(1253, 492);
            flowComments.TabIndex = 2;
            flowComments.WrapContents = false;
            // 
            // panelProgress
            // 
            panelProgress.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelProgress.BackColor = Color.White;
            panelProgress.Controls.Add(flowProgress);
            panelProgress.Controls.Add(btnAddProgress);
            panelProgress.ForeColor = Color.FromArgb(247, 246, 251);
            panelProgress.Location = new Point(24, 385);
            panelProgress.Name = "panelProgress";
            panelProgress.Size = new Size(1253, 492);
            panelProgress.TabIndex = 4;
            panelProgress.Paint += panelProgress_Paint;
            // 
            // flowProgress
            // 
            flowProgress.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowProgress.AutoScroll = true;
            flowProgress.BackColor = Color.FromArgb(247, 246, 251);
            flowProgress.FlowDirection = FlowDirection.TopDown;
            flowProgress.Location = new Point(3, 54);
            flowProgress.Name = "flowProgress";
            flowProgress.Size = new Size(1246, 432);
            flowProgress.TabIndex = 1;
            flowProgress.WrapContents = false;
            flowProgress.Paint += flowLayoutPanel1_Paint;
            // 
            // btnAddProgress
            // 
            btnAddProgress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddProgress.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddProgress.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAddProgress.Depth = 0;
            btnAddProgress.HighEmphasis = true;
            btnAddProgress.Icon = null;
            btnAddProgress.Location = new Point(1087, 9);
            btnAddProgress.Margin = new Padding(4, 6, 4, 6);
            btnAddProgress.MouseState = MaterialSkin.MouseState.HOVER;
            btnAddProgress.Name = "btnAddProgress";
            btnAddProgress.NoAccentTextColor = Color.Empty;
            btnAddProgress.Size = new Size(162, 36);
            btnAddProgress.TabIndex = 0;
            btnAddProgress.Text = " + Update Progres";
            btnAddProgress.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAddProgress.UseAccentColor = false;
            btnAddProgress.UseVisualStyleBackColor = true;
            // 
            // panelPayment
            // 
            panelPayment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelPayment.BackColor = Color.White;
            panelPayment.Controls.Add(btnAddPayment);
            panelPayment.Controls.Add(gridPayments);
            panelPayment.Location = new Point(24, 388);
            panelPayment.Name = "panelPayment";
            panelPayment.Size = new Size(1253, 489);
            panelPayment.TabIndex = 0;
            panelPayment.Visible = false;
            panelPayment.Paint += panelPayment_Paint;
            // 
            // btnAddPayment
            // 
            btnAddPayment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddPayment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddPayment.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnAddPayment.Depth = 0;
            btnAddPayment.HighEmphasis = true;
            btnAddPayment.Icon = null;
            btnAddPayment.Location = new Point(1064, 12);
            btnAddPayment.Margin = new Padding(4, 6, 4, 6);
            btnAddPayment.MouseState = MaterialSkin.MouseState.HOVER;
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.NoAccentTextColor = Color.Empty;
            btnAddPayment.Size = new Size(185, 36);
            btnAddPayment.TabIndex = 5;
            btnAddPayment.Text = " + Catat Pembayaran";
            btnAddPayment.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnAddPayment.UseAccentColor = false;
            btnAddPayment.UseVisualStyleBackColor = true;
            // 
            // gridPayments
            // 
            gridPayments.AllowUserToAddRows = false;
            gridPayments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPayments.BackgroundColor = Color.White;
            gridPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridPayments.Columns.AddRange(new DataGridViewColumn[] { Tipe, Jumlah, Tanggal, Bukti });
            gridPayments.Location = new Point(0, 57);
            gridPayments.Name = "gridPayments";
            gridPayments.ReadOnly = true;
            gridPayments.RowHeadersVisible = false;
            gridPayments.RowHeadersWidth = 51;
            gridPayments.Size = new Size(1253, 432);
            gridPayments.TabIndex = 0;
            gridPayments.CellContentClick += gridPayment_CellContentClick;
            // 
            // Tipe
            // 
            Tipe.HeaderText = "Tipe";
            Tipe.MinimumWidth = 6;
            Tipe.Name = "Tipe";
            Tipe.ReadOnly = true;
            // 
            // Jumlah
            // 
            Jumlah.HeaderText = "Jumlah";
            Jumlah.MinimumWidth = 6;
            Jumlah.Name = "Jumlah";
            Jumlah.ReadOnly = true;
            // 
            // Tanggal
            // 
            Tanggal.HeaderText = "Tanggal";
            Tanggal.MinimumWidth = 6;
            Tanggal.Name = "Tanggal";
            Tanggal.ReadOnly = true;
            // 
            // Bukti
            // 
            Bukti.ActiveLinkColor = Color.FromArgb(75, 31, 224);
            Bukti.HeaderText = "Bukti";
            Bukti.LinkColor = Color.FromArgb(75, 31, 224);
            Bukti.MinimumWidth = 6;
            Bukti.Name = "Bukti";
            Bukti.ReadOnly = true;
            Bukti.Text = "Lihat bukti";
            Bukti.TrackVisitedState = false;
            Bukti.UseColumnTextForLinkValue = true;
            Bukti.VisitedLinkColor = Color.FromArgb(75, 31, 224);
            // 
            // ProjectDetailForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(247, 246, 251);
            ClientSize = new Size(1307, 889);
            Controls.Add(panelComments);
            Controls.Add(panelPayment);
            Controls.Add(panelProgress);
            Controls.Add(panelSumm);
            Controls.Add(panelSummary);
            Controls.Add(pnlHeaderCard);
            Controls.Add(btnBack);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProjectDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stonepoint - Detail Proyek";
            WindowState = FormWindowState.Maximized;
            Load += ProjectDetailForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            pnlHeaderCard.ResumeLayout(false);
            pnlHeaderCard.PerformLayout();
            panelSummary.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelSumm.ResumeLayout(false);
            panelSumm.PerformLayout();
            panelComments.ResumeLayout(false);
            panelComments.PerformLayout();
            panelProgress.ResumeLayout(false);
            panelProgress.PerformLayout();
            panelPayment.ResumeLayout(false);
            panelPayment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblAppName;
        private Label lblGreeting;
        private MaterialSkin.Controls.MaterialButton btnBack;
        private Panel pnlHeaderCard;
        private Label lblOwner;
        private Label lblRole;
        private Label lblTitle;
        private Label lblDeadline;
        private Label lblStatus;
        private Label lblDeadlineCaption;
        private MaterialSkin.Controls.MaterialButton btnCopyCode;
        private Label lblCode;
        private MaterialSkin.Controls.MaterialButton btnEdit;
        private MaterialSkin.Controls.MaterialButton btnExport;
        private Button btnDelete;
        private Panel panelSummary;
        private Panel panel2;
        private Panel panel1;
        private Panel panel3;
        private Label label6;
        private Label label5;
        private System.Windows.Forms.Label lblRemaining;

        private Label lblPaid;
        private Label label3;
        private Label lblTotal;
        private Label lblJudul;
        private Label lblPill;
        private Panel panel4;
        private Label lblTabComment;
        private Label lblTabPayment;
        private Label lblTabProgress;
        private Panel pnlTabIndicatorDetail;
        private Panel panelProgress;
        private Panel panelPayment;
        private Panel panelComments;
        private DataGridView gridPayments;
        private DataGridViewTextBoxColumn Tipe;
        private DataGridViewTextBoxColumn Jumlah;
        private DataGridViewTextBoxColumn Tanggal;
        private DataGridViewLinkColumn Bukti;
        private ReaLTaiizor.Controls.HopePictureBox PicLogo;
        private ReaLTaiizor.Controls.HopeButton btnProfileAvatar;
        private Label label1;
        private MaterialSkin.Controls.MaterialButton btnAddPayment;
        private MaterialSkin.Controls.MaterialButton btnSendComment;
        private ReaLTaiizor.Controls.HopeTextBox txtComment;
        private MaterialSkin.Controls.MaterialButton btnAddProgress;
        private FlowLayoutPanel flowProgress;
        private FlowLayoutPanel flowComments;
        private System.Windows.Forms.Panel panelSumm;
        private PictureBox pictureBox1;
    }
}