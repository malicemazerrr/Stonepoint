namespace Project_Test
{
    partial class ViewProofForm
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
            lblTitle = new Label();
            lblDate = new Label();
            btnClose = new Button();
            pnlPhoto = new Panel();
            lblPhoto = new Label();
            pnlLinkRow = new Panel();
            lnkUrl = new LinkLabel();
            btnCopyLink = new MaterialSkin.Controls.MaterialButton();
            lblLinkCaption = new Label();
            pnlFooter = new Panel();
            btnTutup = new Button();
            pnlDivider = new Panel();
            pnlPhoto.SuspendLayout();
            pnlLinkRow.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(314, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Finalisasi halaman checkout";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.ForeColor = Color.FromArgb(107, 114, 128);
            lblDate.Location = new Point(24, 50);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(159, 23);
            lblDate.TabIndex = 1;
            lblDate.Text = "18 Nov 2026, 14.30 ";
            // 
            // btnClose
            // 
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(207, 203, 221);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.FromArgb(17, 24, 39);
            btnClose.Location = new Point(660, 20);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(36, 36);
            btnClose.TabIndex = 2;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // pnlPhoto
            // 
            pnlPhoto.BackColor = Color.FromArgb(242, 241, 246);
            pnlPhoto.BorderStyle = BorderStyle.FixedSingle;
            pnlPhoto.Controls.Add(lblPhoto);
            pnlPhoto.Location = new Point(24, 100);
            pnlPhoto.Name = "pnlPhoto";
            pnlPhoto.Size = new Size(672, 420);
            pnlPhoto.TabIndex = 3;
            // 
            // lblPhoto
            // 
            lblPhoto.Dock = DockStyle.Fill;
            lblPhoto.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhoto.ForeColor = Color.FromArgb(107, 114, 128);
            lblPhoto.Location = new Point(0, 0);
            lblPhoto.Name = "lblPhoto";
            lblPhoto.Size = new Size(670, 418);
            lblPhoto.TabIndex = 0;
            lblPhoto.Text = "Foto Progress";
            lblPhoto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLinkRow
            // 
            pnlLinkRow.BackColor = Color.White;
            pnlLinkRow.Controls.Add(lnkUrl);
            pnlLinkRow.Controls.Add(btnCopyLink);
            pnlLinkRow.Controls.Add(lblLinkCaption);
            pnlLinkRow.Location = new Point(24, 536);
            pnlLinkRow.Name = "pnlLinkRow";
            pnlLinkRow.Size = new Size(672, 36);
            pnlLinkRow.TabIndex = 4;
            // 
            // lnkUrl
            // 
            lnkUrl.AutoSize = true;
            lnkUrl.Cursor = Cursors.Hand;
            lnkUrl.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkUrl.LinkColor = Color.FromArgb(75, 31, 224);
            lnkUrl.Location = new Point(90, 8);
            lnkUrl.Name = "lnkUrl";
            lnkUrl.Size = new Size(303, 23);
            lnkUrl.TabIndex = 3;
            lnkUrl.TabStop = true;
            lnkUrl.Text = "https://stonepoint.app/bukti/checkout";
            // 
            // btnCopyLink
            // 
            btnCopyLink.AutoSize = false;
            btnCopyLink.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCopyLink.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCopyLink.Depth = 0;
            btnCopyLink.HighEmphasis = true;
            btnCopyLink.Icon = null;
            btnCopyLink.Location = new Point(589, 0);
            btnCopyLink.Margin = new Padding(4, 6, 4, 6);
            btnCopyLink.MouseState = MaterialSkin.MouseState.HOVER;
            btnCopyLink.Name = "btnCopyLink";
            btnCopyLink.NoAccentTextColor = Color.Empty;
            btnCopyLink.Size = new Size(83, 36);
            btnCopyLink.TabIndex = 2;
            btnCopyLink.Text = "salin link";
            btnCopyLink.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnCopyLink.UseAccentColor = false;
            btnCopyLink.UseVisualStyleBackColor = true;
            // 
            // lblLinkCaption
            // 
            lblLinkCaption.AutoSize = true;
            lblLinkCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLinkCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblLinkCaption.Location = new Point(1, 8);
            lblLinkCaption.Name = "lblLinkCaption";
            lblLinkCaption.Size = new Size(87, 23);
            lblLinkCaption.TabIndex = 0;
            lblLinkCaption.Text = "Link Bukti:";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnTutup);
            pnlFooter.Controls.Add(pnlDivider);
            pnlFooter.Location = new Point(0, 578);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(720, 69);
            pnlFooter.TabIndex = 5;
            // 
            // btnTutup
            // 
            btnTutup.FlatAppearance.BorderColor = Color.FromArgb(75, 31, 224);
            btnTutup.FlatStyle = FlatStyle.Flat;
            btnTutup.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTutup.ForeColor = Color.FromArgb(75, 31, 224);
            btnTutup.Location = new Point(617, 16);
            btnTutup.Name = "btnTutup";
            btnTutup.Size = new Size(79, 36);
            btnTutup.TabIndex = 1;
            btnTutup.Text = "TUTUP";
            btnTutup.UseVisualStyleBackColor = true;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(227, 225, 236);
            pnlDivider.Location = new Point(0, 0);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(720, 1);
            pnlDivider.TabIndex = 0;
            // 
            // ViewProofForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(720, 647);
            Controls.Add(pnlFooter);
            Controls.Add(pnlLinkRow);
            Controls.Add(pnlPhoto);
            Controls.Add(btnClose);
            Controls.Add(lblDate);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ViewProofForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stonepoint - Lihat Bukti";
            pnlPhoto.ResumeLayout(false);
            pnlLinkRow.ResumeLayout(false);
            pnlLinkRow.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDate;
        private Button btnClose;
        private Panel pnlPhoto;
        private Label lblPhoto;
        private Panel pnlLinkRow;
        private Label lblLinkCaption;
        private MaterialSkin.Controls.MaterialButton btnCopyLink;
        private Panel pnlFooter;
        private Button btnTutup;
        private Panel pnlDivider;
        private LinkLabel lnkUrl;
    }
}