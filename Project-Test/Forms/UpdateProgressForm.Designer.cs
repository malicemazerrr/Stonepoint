namespace Project_Test
{
    partial class UpdateProgressForm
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
            lblHeaderTitle = new Label();
            btnClose = new Button();
            pnlLeftCard = new Panel();
            txtDetail = new ReaLTaiizor.Controls.HopeTextBox();
            txtTitle = new ReaLTaiizor.Controls.HopeTextBox();
            dtDate = new DateTimePicker();
            lblDateCaption = new Label();
            lblDetailError = new Label();
            lblDetailCaption = new Label();
            lblTitleError = new Label();
            lblTitleCaption = new Label();
            lblDetailTitle = new Label();
            pnlRightCard = new Panel();
            txtLink = new ReaLTaiizor.Controls.HopeTextBox();
            btnPhoto = new MaterialSkin.Controls.MaterialButton();
            lblLinkError = new Label();
            lblLinkHelper = new Label();
            lblLinkCaption = new Label();
            pnlPreview = new Panel();
            lblPreview = new Label();
            lblPhoto = new Label();
            lblPhotoCaption = new Label();
            lblProofTitle = new Label();
            pnlFooter = new Panel();
            btnSave = new MaterialSkin.Controls.MaterialButton();
            btnCancel = new Button();
            pnlDivider = new Panel();
            pnlLeftCard.SuspendLayout();
            pnlRightCard.SuspendLayout();
            pnlPreview.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.Location = new Point(24, 16);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(190, 31);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Update Progress";
            // 
            // btnClose
            // 
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(227, 225, 236);
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(784, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(32, 32);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCard.Controls.Add(txtDetail);
            pnlLeftCard.Controls.Add(txtTitle);
            pnlLeftCard.Controls.Add(dtDate);
            pnlLeftCard.Controls.Add(lblDateCaption);
            pnlLeftCard.Controls.Add(lblDetailError);
            pnlLeftCard.Controls.Add(lblDetailCaption);
            pnlLeftCard.Controls.Add(lblTitleError);
            pnlLeftCard.Controls.Add(lblTitleCaption);
            pnlLeftCard.Controls.Add(lblDetailTitle);
            pnlLeftCard.Location = new Point(24, 64);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Size = new Size(386, 380);
            pnlLeftCard.TabIndex = 2;
            // 
            // txtDetail
            // 
            txtDetail.BackColor = Color.White;
            txtDetail.BaseColor = Color.White;
            txtDetail.BorderColorA = Color.FromArgb(64, 158, 255);
            txtDetail.BorderColorB = Color.FromArgb(220, 223, 230);
            txtDetail.Font = new Font("Segoe UI", 12F);
            txtDetail.ForeColor = Color.FromArgb(48, 49, 51);
            txtDetail.Hint = "";
            txtDetail.Location = new Point(16, 170);
            txtDetail.MaxLength = 32767;
            txtDetail.Multiline = true;
            txtDetail.Name = "txtDetail";
            txtDetail.PasswordChar = '\0';
            txtDetail.ScrollBars = ScrollBars.None;
            txtDetail.SelectedText = "";
            txtDetail.SelectionLength = 0;
            txtDetail.SelectionStart = 0;
            txtDetail.Size = new Size(354, 110);
            txtDetail.TabIndex = 8;
            txtDetail.TabStop = false;
            txtDetail.UseSystemPasswordChar = false;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.White;
            txtTitle.BaseColor = Color.White;
            txtTitle.BorderColorA = Color.FromArgb(64, 158, 255);
            txtTitle.BorderColorB = Color.FromArgb(220, 223, 230);
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.ForeColor = Color.FromArgb(48, 49, 51);
            txtTitle.Hint = "";
            txtTitle.Location = new Point(16, 74);
            txtTitle.MaxLength = 32767;
            txtTitle.Multiline = false;
            txtTitle.Name = "txtTitle";
            txtTitle.PasswordChar = '\0';
            txtTitle.ScrollBars = ScrollBars.None;
            txtTitle.SelectedText = "";
            txtTitle.SelectionLength = 0;
            txtTitle.SelectionStart = 0;
            txtTitle.Size = new Size(354, 43);
            txtTitle.TabIndex = 7;
            txtTitle.TabStop = false;
            txtTitle.UseSystemPasswordChar = false;
            // 
            // dtDate
            // 
            dtDate.Format = DateTimePickerFormat.Short;
            dtDate.Location = new Point(16, 338);
            dtDate.Name = "dtDate";
            dtDate.Size = new Size(354, 27);
            dtDate.TabIndex = 6;
            // 
            // lblDateCaption
            // 
            lblDateCaption.AutoSize = true;
            lblDateCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblDateCaption.Location = new Point(16, 316);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Size = new Size(128, 23);
            lblDateCaption.TabIndex = 5;
            lblDateCaption.Text = "Tanggal update";
            // 
            // lblDetailError
            // 
            lblDetailError.AutoSize = true;
            lblDetailError.ForeColor = Color.FromArgb(217, 50, 69);
            lblDetailError.Location = new Point(16, 284);
            lblDetailError.Name = "lblDetailError";
            lblDetailError.Size = new Size(120, 20);
            lblDetailError.TabIndex = 4;
            lblDetailError.Text = "Detail wajib diisi";
            lblDetailError.Visible = false;
            // 
            // lblDetailCaption
            // 
            lblDetailCaption.AutoSize = true;
            lblDetailCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDetailCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetailCaption.Location = new Point(16, 148);
            lblDetailCaption.Name = "lblDetailCaption";
            lblDetailCaption.Size = new Size(54, 23);
            lblDetailCaption.TabIndex = 3;
            lblDetailCaption.Text = "Detail";
            // 
            // lblTitleError
            // 
            lblTitleError.AutoSize = true;
            lblTitleError.ForeColor = Color.FromArgb(217, 50, 69);
            lblTitleError.Location = new Point(16, 116);
            lblTitleError.Name = "lblTitleError";
            lblTitleError.Size = new Size(156, 20);
            lblTitleError.TabIndex = 2;
            lblTitleError.Text = "Judul tahap wajib diisi";
            lblTitleError.Visible = false;
            // 
            // lblTitleCaption
            // 
            lblTitleCaption.AutoSize = true;
            lblTitleCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleCaption.Location = new Point(16, 52);
            lblTitleCaption.Name = "lblTitleCaption";
            lblTitleCaption.Size = new Size(99, 23);
            lblTitleCaption.TabIndex = 1;
            lblTitleCaption.Text = "Judul tahap";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailTitle.Location = new Point(16, 15);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(131, 28);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "Detail Tahap";
            // 
            // pnlRightCard
            // 
            pnlRightCard.Controls.Add(txtLink);
            pnlRightCard.Controls.Add(btnPhoto);
            pnlRightCard.Controls.Add(lblLinkError);
            pnlRightCard.Controls.Add(lblLinkHelper);
            pnlRightCard.Controls.Add(lblLinkCaption);
            pnlRightCard.Controls.Add(pnlPreview);
            pnlRightCard.Controls.Add(lblPhoto);
            pnlRightCard.Controls.Add(lblPhotoCaption);
            pnlRightCard.Controls.Add(lblProofTitle);
            pnlRightCard.Location = new Point(430, 64);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(386, 380);
            pnlRightCard.TabIndex = 3;
            // 
            // txtLink
            // 
            txtLink.BackColor = Color.White;
            txtLink.BaseColor = Color.White;
            txtLink.BorderColorA = Color.FromArgb(64, 158, 255);
            txtLink.BorderColorB = Color.FromArgb(220, 223, 230);
            txtLink.Font = new Font("Segoe UI", 12F);
            txtLink.ForeColor = Color.FromArgb(48, 49, 51);
            txtLink.Hint = "";
            txtLink.Location = new Point(16, 192);
            txtLink.MaxLength = 32767;
            txtLink.Multiline = false;
            txtLink.Name = "txtLink";
            txtLink.PasswordChar = '\0';
            txtLink.ScrollBars = ScrollBars.None;
            txtLink.SelectedText = "";
            txtLink.SelectionLength = 0;
            txtLink.SelectionStart = 0;
            txtLink.Size = new Size(354, 43);
            txtLink.TabIndex = 8;
            txtLink.TabStop = false;
            txtLink.UseSystemPasswordChar = false;
            // 
            // btnPhoto
            // 
            btnPhoto.AutoSize = false;
            btnPhoto.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPhoto.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnPhoto.Depth = 0;
            btnPhoto.HighEmphasis = true;
            btnPhoto.Icon = null;
            btnPhoto.Location = new Point(16, 74);
            btnPhoto.Margin = new Padding(4, 6, 4, 6);
            btnPhoto.MouseState = MaterialSkin.MouseState.HOVER;
            btnPhoto.Name = "btnPhoto";
            btnPhoto.NoAccentTextColor = Color.Empty;
            btnPhoto.Size = new Size(130, 36);
            btnPhoto.TabIndex = 7;
            btnPhoto.Text = "pilih photo";
            btnPhoto.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnPhoto.UseAccentColor = false;
            btnPhoto.UseVisualStyleBackColor = true;
            // 
            // lblLinkError
            // 
            lblLinkError.AutoSize = true;
            lblLinkError.ForeColor = Color.FromArgb(217, 50, 69);
            lblLinkError.Location = new Point(16, 258);
            lblLinkError.Name = "lblLinkError";
            lblLinkError.Size = new Size(257, 20);
            lblLinkError.TabIndex = 6;
            lblLinkError.Text = "Link harus diawali http:// atau https://";
            lblLinkError.Visible = false;
            // 
            // lblLinkHelper
            // 
            lblLinkHelper.AutoSize = true;
            lblLinkHelper.ForeColor = Color.FromArgb(107, 114, 128);
            lblLinkHelper.Location = new Point(16, 234);
            lblLinkHelper.Name = "lblLinkHelper";
            lblLinkHelper.Size = new Size(310, 20);
            lblLinkHelper.TabIndex = 5;
            lblLinkHelper.Text = "Untuk video atau file besar, tempel link di sini";
            // 
            // lblLinkCaption
            // 
            lblLinkCaption.AutoSize = true;
            lblLinkCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLinkCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblLinkCaption.Location = new Point(16, 170);
            lblLinkCaption.Name = "lblLinkCaption";
            lblLinkCaption.Size = new Size(162, 23);
            lblLinkCaption.TabIndex = 4;
            lblLinkCaption.Text = "Link bukti (opsional)";
            // 
            // pnlPreview
            // 
            pnlPreview.BackColor = Color.FromArgb(247, 246, 251);
            pnlPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlPreview.Controls.Add(lblPreview);
            pnlPreview.Location = new Point(200, 74);
            pnlPreview.Name = "pnlPreview";
            pnlPreview.Size = new Size(170, 80);
            pnlPreview.TabIndex = 3;
            // 
            // lblPreview
            // 
            lblPreview.Dock = DockStyle.Fill;
            lblPreview.ForeColor = Color.FromArgb(107, 114, 128);
            lblPreview.Location = new Point(0, 0);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new Size(168, 78);
            lblPreview.TabIndex = 0;
            lblPreview.Text = "Belum ada preview";
            lblPreview.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhoto
            // 
            lblPhoto.AutoSize = true;
            lblPhoto.ForeColor = Color.FromArgb(107, 114, 128);
            lblPhoto.Location = new Point(16, 118);
            lblPhoto.Name = "lblPhoto";
            lblPhoto.Size = new Size(121, 20);
            lblPhoto.TabIndex = 2;
            lblPhoto.Text = "Belum ada foto...";
            // 
            // lblPhotoCaption
            // 
            lblPhotoCaption.AutoSize = true;
            lblPhotoCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhotoCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblPhotoCaption.Location = new Point(16, 52);
            lblPhotoCaption.Name = "lblPhotoCaption";
            lblPhotoCaption.Size = new Size(166, 23);
            lblPhotoCaption.TabIndex = 1;
            lblPhotoCaption.Text = "Foto bukti (opsional)";
            // 
            // lblProofTitle
            // 
            lblProofTitle.AutoSize = true;
            lblProofTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProofTitle.Location = new Point(16, 16);
            lblProofTitle.Name = "lblProofTitle";
            lblProofTitle.Size = new Size(62, 28);
            lblProofTitle.TabIndex = 0;
            lblProofTitle.Text = "Bukti";
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(pnlDivider);
            pnlFooter.Location = new Point(0, 456);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(840, 64);
            pnlFooter.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.AutoSize = false;
            btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSave.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSave.Depth = 0;
            btnSave.HighEmphasis = true;
            btnSave.Icon = null;
            btnSave.Location = new Point(720, 14);
            btnSave.Margin = new Padding(4, 6, 4, 6);
            btnSave.MouseState = MaterialSkin.MouseState.HOVER;
            btnSave.Name = "btnSave";
            btnSave.NoAccentTextColor = Color.Empty;
            btnSave.Size = new Size(96, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "Simpan";
            btnSave.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSave.UseAccentColor = false;
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(207, 203, 221);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(55, 65, 81);
            btnCancel.Location = new Point(612, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 36);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Batal";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(227, 225, 236);
            pnlDivider.ForeColor = SystemColors.Control;
            pnlDivider.Location = new Point(0, 0);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(840, 1);
            pnlDivider.TabIndex = 0;
            // 
            // UpdateProgressForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(840, 520);
            Controls.Add(pnlFooter);
            Controls.Add(pnlRightCard);
            Controls.Add(pnlLeftCard);
            Controls.Add(btnClose);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UpdateProgressForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stonepoint - Update Progress";
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            pnlPreview.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeaderTitle;
        private Button btnClose;
        private Panel pnlLeftCard;
        private Label lblTitleCaption;
        private Label lblDetailTitle;
        private Label lblDetailCaption;
        private Label lblTitleError;
        private Label lblDateCaption;
        private Label lblDetailError;
        private ReaLTaiizor.Controls.HopeTextBox txtDetail;
        private ReaLTaiizor.Controls.HopeTextBox txtTitle;
        private DateTimePicker dtDate;
        private Panel pnlRightCard;
        private Label lblPhoto;
        private Label lblPhotoCaption;
        private Label lblProofTitle;
        private Label lblLinkHelper;
        private Label lblLinkCaption;
        private Panel pnlPreview;
        private Label lblPreview;
        private MaterialSkin.Controls.MaterialButton btnPhoto;
        private Label lblLinkError;
        private ReaLTaiizor.Controls.HopeTextBox txtLink;
        private Panel pnlFooter;
        private MaterialSkin.Controls.MaterialButton btnSave;
        private Button btnCancel;
        private Panel pnlDivider;
    }
}