namespace Project_Test
{
    partial class AddPaymentForm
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
            txtAmount = new ReaLTaiizor.Controls.HopeTextBox();
            rbPelunasan = new RadioButton();
            rbDP = new RadioButton();
            dtDate = new DateTimePicker();
            lblDateCaption = new Label();
            lblAmountError = new Label();
            lblAmountCaption = new Label();
            lblTypeCaption = new Label();
            lblDataTitle = new Label();
            pnlRightCard = new Panel();
            pnlRemainingBar = new Panel();
            lblRemainingCaption = new Label();
            lblRemainingValue = new Label();
            lblPhoto = new Label();
            pnlPreview = new Panel();
            lblPreview = new Label();
            btnPhoto = new MaterialSkin.Controls.MaterialButton();
            lblPhotoCaption = new Label();
            lblProofTitle = new Label();
            pnlFooter = new Panel();
            btnSave = new MaterialSkin.Controls.MaterialButton();
            btnCancel = new Button();
            pnlDivider = new Panel();
            pnlLeftCard.SuspendLayout();
            pnlRightCard.SuspendLayout();
            pnlRemainingBar.SuspendLayout();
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
            lblHeaderTitle.Size = new Size(207, 31);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Catat Pembayaran";
            // 
            // btnClose
            // 
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(227, 225, 236);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(704, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(32, 32);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCard.Controls.Add(txtAmount);
            pnlLeftCard.Controls.Add(rbPelunasan);
            pnlLeftCard.Controls.Add(rbDP);
            pnlLeftCard.Controls.Add(dtDate);
            pnlLeftCard.Controls.Add(lblDateCaption);
            pnlLeftCard.Controls.Add(lblAmountError);
            pnlLeftCard.Controls.Add(lblAmountCaption);
            pnlLeftCard.Controls.Add(lblTypeCaption);
            pnlLeftCard.Controls.Add(lblDataTitle);
            pnlLeftCard.Location = new Point(24, 64);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Size = new Size(344, 320);
            pnlLeftCard.TabIndex = 2;
            // 
            // txtAmount
            // 
            txtAmount.BackColor = Color.White;
            txtAmount.BaseColor = Color.White;
            txtAmount.BorderColorA = Color.FromArgb(64, 158, 255);
            txtAmount.BorderColorB = Color.FromArgb(220, 223, 230);
            txtAmount.Font = new Font("Segoe UI", 12F);
            txtAmount.ForeColor = Color.FromArgb(48, 49, 51);
            txtAmount.Hint = "";
            txtAmount.Location = new Point(16, 134);
            txtAmount.MaxLength = 32767;
            txtAmount.Multiline = false;
            txtAmount.Name = "txtAmount";
            txtAmount.PasswordChar = '\0';
            txtAmount.ScrollBars = ScrollBars.None;
            txtAmount.SelectedText = "";
            txtAmount.SelectionLength = 0;
            txtAmount.SelectionStart = 0;
            txtAmount.Size = new Size(312, 43);
            txtAmount.TabIndex = 8;
            txtAmount.TabStop = false;
            txtAmount.UseSystemPasswordChar = false;
            // 
            // rbPelunasan
            // 
            rbPelunasan.AutoSize = true;
            rbPelunasan.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbPelunasan.Location = new Point(100, 74);
            rbPelunasan.Name = "rbPelunasan";
            rbPelunasan.Size = new Size(108, 27);
            rbPelunasan.TabIndex = 7;
            rbPelunasan.TabStop = true;
            rbPelunasan.Text = "Pelunasan";
            rbPelunasan.UseVisualStyleBackColor = true;
            // 
            // rbDP
            // 
            rbDP.AutoSize = true;
            rbDP.Checked = true;
            rbDP.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbDP.Location = new Point(16, 74);
            rbDP.Name = "rbDP";
            rbDP.Size = new Size(53, 27);
            rbDP.TabIndex = 6;
            rbDP.TabStop = true;
            rbDP.Text = "DP";
            rbDP.UseVisualStyleBackColor = true;
            // 
            // dtDate
            // 
            dtDate.Format = DateTimePickerFormat.Short;
            dtDate.Location = new Point(16, 230);
            dtDate.Name = "dtDate";
            dtDate.Size = new Size(312, 27);
            dtDate.TabIndex = 5;
            // 
            // lblDateCaption
            // 
            lblDateCaption.AutoSize = true;
            lblDateCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblDateCaption.Location = new Point(16, 208);
            lblDateCaption.Name = "lblDateCaption";
            lblDateCaption.Size = new Size(69, 23);
            lblDateCaption.TabIndex = 4;
            lblDateCaption.Text = "Tanggal";
            // 
            // lblAmountError
            // 
            lblAmountError.AutoSize = true;
            lblAmountError.ForeColor = Color.FromArgb(217, 50, 69);
            lblAmountError.Location = new Point(16, 176);
            lblAmountError.Name = "lblAmountError";
            lblAmountError.Size = new Size(126, 20);
            lblAmountError.TabIndex = 3;
            lblAmountError.Text = "Jumlah wajib diisi";
            lblAmountError.Visible = false;
            // 
            // lblAmountCaption
            // 
            lblAmountCaption.AutoSize = true;
            lblAmountCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmountCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblAmountCaption.Location = new Point(16, 112);
            lblAmountCaption.Name = "lblAmountCaption";
            lblAmountCaption.Size = new Size(99, 23);
            lblAmountCaption.TabIndex = 2;
            lblAmountCaption.Text = "Jumlah (Rp)";
            // 
            // lblTypeCaption
            // 
            lblTypeCaption.AutoSize = true;
            lblTypeCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTypeCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTypeCaption.Location = new Point(16, 52);
            lblTypeCaption.Name = "lblTypeCaption";
            lblTypeCaption.Size = new Size(42, 23);
            lblTypeCaption.TabIndex = 1;
            lblTypeCaption.Text = "Tipe";
            // 
            // lblDataTitle
            // 
            lblDataTitle.AutoSize = true;
            lblDataTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataTitle.Location = new Point(16, 16);
            lblDataTitle.Name = "lblDataTitle";
            lblDataTitle.Size = new Size(179, 28);
            lblDataTitle.TabIndex = 0;
            lblDataTitle.Text = "Data Pembayaran";
            // 
            // pnlRightCard
            // 
            pnlRightCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRightCard.Controls.Add(pnlRemainingBar);
            pnlRightCard.Controls.Add(lblPhoto);
            pnlRightCard.Controls.Add(pnlPreview);
            pnlRightCard.Controls.Add(btnPhoto);
            pnlRightCard.Controls.Add(lblPhotoCaption);
            pnlRightCard.Controls.Add(lblProofTitle);
            pnlRightCard.Location = new Point(392, 64);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(344, 320);
            pnlRightCard.TabIndex = 3;
            // 
            // pnlRemainingBar
            // 
            pnlRemainingBar.BackColor = Color.FromArgb(247, 246, 251);
            pnlRemainingBar.Controls.Add(lblRemainingCaption);
            pnlRemainingBar.Controls.Add(lblRemainingValue);
            pnlRemainingBar.Location = new Point(16, 248);
            pnlRemainingBar.Name = "pnlRemainingBar";
            pnlRemainingBar.Size = new Size(312, 56);
            pnlRemainingBar.TabIndex = 5;
            // 
            // lblRemainingCaption
            // 
            lblRemainingCaption.AutoSize = true;
            lblRemainingCaption.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRemainingCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblRemainingCaption.Location = new Point(12, 18);
            lblRemainingCaption.Name = "lblRemainingCaption";
            lblRemainingCaption.Size = new Size(200, 17);
            lblRemainingCaption.TabIndex = 0;
            lblRemainingCaption.Text = "Sisa tagihan setelah pembayaran";
            // 
            // lblRemainingValue
            // 
            lblRemainingValue.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemainingValue.Location = new Point(196, 16);
            lblRemainingValue.Name = "lblRemainingValue";
            lblRemainingValue.Size = new Size(104, 24);
            lblRemainingValue.TabIndex = 1;
            lblRemainingValue.Text = "Rp3.000.000";
            lblRemainingValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPhoto
            // 
            lblPhoto.AutoSize = true;
            lblPhoto.ForeColor = Color.FromArgb(107, 114, 128);
            lblPhoto.Location = new Point(16, 118);
            lblPhoto.Name = "lblPhoto";
            lblPhoto.Size = new Size(121, 20);
            lblPhoto.TabIndex = 4;
            lblPhoto.Text = "Belum ada foto...";
            // 
            // pnlPreview
            // 
            pnlPreview.BackColor = Color.FromArgb(247, 246, 251);
            pnlPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlPreview.Controls.Add(lblPreview);
            pnlPreview.Location = new Point(158, 74);
            pnlPreview.Name = "pnlPreview";
            pnlPreview.Size = new Size(154, 80);
            pnlPreview.TabIndex = 3;
            // 
            // lblPreview
            // 
            lblPreview.Dock = DockStyle.Fill;
            lblPreview.ForeColor = Color.FromArgb(107, 114, 128);
            lblPreview.Location = new Point(0, 0);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new Size(152, 78);
            lblPreview.TabIndex = 0;
            lblPreview.Text = "Belum ada preview";
            lblPreview.TextAlign = ContentAlignment.MiddleCenter;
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
            btnPhoto.TabIndex = 2;
            btnPhoto.Text = "pilih foto";
            btnPhoto.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnPhoto.UseAccentColor = false;
            btnPhoto.UseVisualStyleBackColor = true;
            // 
            // lblPhotoCaption
            // 
            lblPhotoCaption.AutoSize = true;
            lblPhotoCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhotoCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblPhotoCaption.Location = new Point(16, 52);
            lblPhotoCaption.Name = "lblPhotoCaption";
            lblPhotoCaption.Size = new Size(190, 23);
            lblPhotoCaption.TabIndex = 1;
            lblPhotoCaption.Text = "Bukti transfer (opsional)";
            // 
            // lblProofTitle
            // 
            lblProofTitle.AutoSize = true;
            lblProofTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProofTitle.Location = new Point(16, 16);
            lblProofTitle.Name = "lblProofTitle";
            lblProofTitle.Size = new Size(184, 28);
            lblProofTitle.TabIndex = 0;
            lblProofTitle.Text = "Bukti Pembayaran";
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(pnlDivider);
            pnlFooter.Location = new Point(0, 396);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(760, 64);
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
            btnSave.Location = new Point(640, 14);
            btnSave.Margin = new Padding(4, 6, 4, 6);
            btnSave.MouseState = MaterialSkin.MouseState.HOVER;
            btnSave.Name = "btnSave";
            btnSave.NoAccentTextColor = Color.Empty;
            btnSave.Size = new Size(96, 36);
            btnSave.TabIndex = 2;
            btnSave.Text = "simpan";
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
            btnCancel.Location = new Point(532, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 36);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Batal";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(227, 225, 236);
            pnlDivider.Location = new Point(0, 0);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(760, 1);
            pnlDivider.TabIndex = 0;
            // 
            // AddPaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(760, 460);
            Controls.Add(pnlFooter);
            Controls.Add(pnlRightCard);
            Controls.Add(pnlLeftCard);
            Controls.Add(btnClose);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddPaymentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stonepoint - Catat Pembayaran";
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            pnlRemainingBar.ResumeLayout(false);
            pnlRemainingBar.PerformLayout();
            pnlPreview.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeaderTitle;
        private Button btnClose;
        private Panel pnlLeftCard;
        private Label lblDataTitle;
        private Label lblDateCaption;
        private Label lblAmountError;
        private Label lblAmountCaption;
        private Label lblTypeCaption;
        private RadioButton rbPelunasan;
        private RadioButton rbDP;
        private DateTimePicker dtDate;
        private ReaLTaiizor.Controls.HopeTextBox txtAmount;
        private Panel pnlRightCard;
        private Label lblProofTitle;
        private Panel pnlPreview;
        private Label lblPreview;
        private MaterialSkin.Controls.MaterialButton btnPhoto;
        private Label lblPhotoCaption;
        private Panel pnlRemainingBar;
        private Label lblRemainingValue;
        private Label lblRemainingCaption;
        private Label lblPhoto;
        private Panel pnlFooter;
        private Panel pnlDivider;
        private Button btnCancel;
        private MaterialSkin.Controls.MaterialButton btnSave;
    }
}