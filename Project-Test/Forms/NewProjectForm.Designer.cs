namespace Project_Test
{
    partial class NewProjectForm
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
            dtDeadline = new DateTimePicker();
            dtReceived = new DateTimePicker();
            txtNotes = new ReaLTaiizor.Controls.HopeTextBox();
            txtClient = new ReaLTaiizor.Controls.HopeTextBox();
            txtTitle = new ReaLTaiizor.Controls.HopeTextBox();
            lblDeadlineError = new Label();
            lblDeadlineCaption = new Label();
            lblReceivedCaption = new Label();
            lblNotesCaption = new Label();
            lblClientError = new Label();
            lblClientCaption = new Label();
            lblTitleError = new Label();
            lblTitleCaption = new Label();
            lblInfoTitle = new Label();
            pnlRightCard = new Panel();
            pnlRemainingBar = new Panel();
            lblRemaining = new Label();
            lblRemainingCaption = new Label();
            btnPhoto = new MaterialSkin.Controls.MaterialButton();
            txtDP = new ReaLTaiizor.Controls.HopeTextBox();
            txtTotal = new ReaLTaiizor.Controls.HopeTextBox();
            pnlPreview = new Panel();
            lblPreview = new Label();
            lblPhoto = new Label();
            lblProofCaption = new Label();
            lblDpCaption = new Label();
            lblTotalError = new Label();
            lblTotalCaption = new Label();
            lblCostTitle = new Label();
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
            lblHeaderTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblHeaderTitle.Location = new Point(24, 16);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(144, 31);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Proyek Baru";
            lblHeaderTitle.Click += label1_Click;
            // 
            // btnClose
            // 
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(227, 225, 236);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.FromArgb(17, 24, 39);
            btnClose.Location = new Point(904, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(32, 32);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCard.Controls.Add(dtDeadline);
            pnlLeftCard.Controls.Add(dtReceived);
            pnlLeftCard.Controls.Add(txtNotes);
            pnlLeftCard.Controls.Add(txtClient);
            pnlLeftCard.Controls.Add(txtTitle);
            pnlLeftCard.Controls.Add(lblDeadlineError);
            pnlLeftCard.Controls.Add(lblDeadlineCaption);
            pnlLeftCard.Controls.Add(lblReceivedCaption);
            pnlLeftCard.Controls.Add(lblNotesCaption);
            pnlLeftCard.Controls.Add(lblClientError);
            pnlLeftCard.Controls.Add(lblClientCaption);
            pnlLeftCard.Controls.Add(lblTitleError);
            pnlLeftCard.Controls.Add(lblTitleCaption);
            pnlLeftCard.Controls.Add(lblInfoTitle);
            pnlLeftCard.Location = new Point(24, 64);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Size = new Size(445, 420);
            pnlLeftCard.TabIndex = 2;
            // 
            // dtDeadline
            // 
            dtDeadline.Format = DateTimePickerFormat.Short;
            dtDeadline.Location = new Point(232, 312);
            dtDeadline.Name = "dtDeadline";
            dtDeadline.Size = new Size(197, 27);
            dtDeadline.TabIndex = 13;
            dtDeadline.Value = new DateTime(2026, 11, 18, 0, 0, 0, 0);
            // 
            // dtReceived
            // 
            dtReceived.Format = DateTimePickerFormat.Short;
            dtReceived.Location = new Point(16, 312);
            dtReceived.Name = "dtReceived";
            dtReceived.Size = new Size(197, 27);
            dtReceived.TabIndex = 12;
            dtReceived.Value = new DateTime(2026, 11, 18, 4, 1, 27, 0);
            // 
            // txtNotes
            // 
            txtNotes.BackColor = Color.White;
            txtNotes.BaseColor = Color.White;
            txtNotes.BorderColorA = Color.FromArgb(64, 158, 255);
            txtNotes.BorderColorB = Color.FromArgb(220, 223, 230);
            txtNotes.Font = new Font("Segoe UI", 12F);
            txtNotes.ForeColor = Color.FromArgb(48, 49, 51);
            txtNotes.Hint = "";
            txtNotes.Location = new Point(16, 170);
            txtNotes.MaxLength = 32767;
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PasswordChar = '\0';
            txtNotes.ScrollBars = ScrollBars.None;
            txtNotes.SelectedText = "";
            txtNotes.SelectionLength = 0;
            txtNotes.SelectionStart = 0;
            txtNotes.Size = new Size(413, 100);
            txtNotes.TabIndex = 11;
            txtNotes.TabStop = false;
            txtNotes.UseSystemPasswordChar = false;
            // 
            // txtClient
            // 
            txtClient.BackColor = Color.White;
            txtClient.BaseColor = Color.White;
            txtClient.BorderColorA = Color.FromArgb(64, 158, 255);
            txtClient.BorderColorB = Color.FromArgb(220, 223, 230);
            txtClient.Font = new Font("Segoe UI", 12F);
            txtClient.ForeColor = Color.FromArgb(48, 49, 51);
            txtClient.Hint = "";
            txtClient.Location = new Point(232, 74);
            txtClient.MaxLength = 32767;
            txtClient.Multiline = false;
            txtClient.Name = "txtClient";
            txtClient.PasswordChar = '\0';
            txtClient.ScrollBars = ScrollBars.None;
            txtClient.SelectedText = "";
            txtClient.SelectionLength = 0;
            txtClient.SelectionStart = 0;
            txtClient.Size = new Size(197, 43);
            txtClient.TabIndex = 10;
            txtClient.TabStop = false;
            txtClient.UseSystemPasswordChar = false;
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
            txtTitle.Size = new Size(197, 43);
            txtTitle.TabIndex = 9;
            txtTitle.TabStop = false;
            txtTitle.UseSystemPasswordChar = false;
            // 
            // lblDeadlineError
            // 
            lblDeadlineError.AutoSize = true;
            lblDeadlineError.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeadlineError.ForeColor = Color.FromArgb(217, 50, 69);
            lblDeadlineError.Location = new Point(232, 354);
            lblDeadlineError.Name = "lblDeadlineError";
            lblDeadlineError.Size = new Size(140, 20);
            lblDeadlineError.TabIndex = 8;
            lblDeadlineError.Text = "Deadline wajib diisi";
            lblDeadlineError.Visible = false;
            // 
            // lblDeadlineCaption
            // 
            lblDeadlineCaption.AutoSize = true;
            lblDeadlineCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeadlineCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblDeadlineCaption.Location = new Point(232, 290);
            lblDeadlineCaption.Name = "lblDeadlineCaption";
            lblDeadlineCaption.Size = new Size(77, 23);
            lblDeadlineCaption.TabIndex = 7;
            lblDeadlineCaption.Text = "Deadline";
            // 
            // lblReceivedCaption
            // 
            lblReceivedCaption.AutoSize = true;
            lblReceivedCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReceivedCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblReceivedCaption.Location = new Point(16, 290);
            lblReceivedCaption.Name = "lblReceivedCaption";
            lblReceivedCaption.Size = new Size(137, 23);
            lblReceivedCaption.TabIndex = 6;
            lblReceivedCaption.Text = "Tanggal diterima";
            // 
            // lblNotesCaption
            // 
            lblNotesCaption.AutoSize = true;
            lblNotesCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNotesCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblNotesCaption.Location = new Point(16, 148);
            lblNotesCaption.Name = "lblNotesCaption";
            lblNotesCaption.Size = new Size(117, 23);
            lblNotesCaption.TabIndex = 5;
            lblNotesCaption.Text = "Catatan detail";
            // 
            // lblClientError
            // 
            lblClientError.AutoSize = true;
            lblClientError.ForeColor = Color.FromArgb(217, 50, 69);
            lblClientError.Location = new Point(232, 116);
            lblClientError.Name = "lblClientError";
            lblClientError.Size = new Size(155, 20);
            lblClientError.TabIndex = 4;
            lblClientError.Text = "Nama klien wajib diisi";
            lblClientError.Visible = false;
            // 
            // lblClientCaption
            // 
            lblClientCaption.AutoSize = true;
            lblClientCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClientCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblClientCaption.Location = new Point(232, 52);
            lblClientCaption.Name = "lblClientCaption";
            lblClientCaption.Size = new Size(96, 23);
            lblClientCaption.TabIndex = 3;
            lblClientCaption.Text = "Nama klien";
            // 
            // lblTitleError
            // 
            lblTitleError.AutoSize = true;
            lblTitleError.ForeColor = Color.FromArgb(217, 50, 69);
            lblTitleError.Location = new Point(16, 116);
            lblTitleError.Name = "lblTitleError";
            lblTitleError.Size = new Size(114, 20);
            lblTitleError.TabIndex = 2;
            lblTitleError.Text = "Judul wajib diisi";
            lblTitleError.Visible = false;
            // 
            // lblTitleCaption
            // 
            lblTitleCaption.AutoSize = true;
            lblTitleCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitleCaption.Location = new Point(16, 52);
            lblTitleCaption.Name = "lblTitleCaption";
            lblTitleCaption.Size = new Size(106, 23);
            lblTitleCaption.TabIndex = 1;
            lblTitleCaption.Text = "Judul Proyek";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInfoTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblInfoTitle.Location = new Point(16, 16);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(173, 28);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "Informasi Proyek";
            // 
            // pnlRightCard
            // 
            pnlRightCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRightCard.Controls.Add(pnlRemainingBar);
            pnlRightCard.Controls.Add(btnPhoto);
            pnlRightCard.Controls.Add(txtDP);
            pnlRightCard.Controls.Add(txtTotal);
            pnlRightCard.Controls.Add(pnlPreview);
            pnlRightCard.Controls.Add(lblPhoto);
            pnlRightCard.Controls.Add(lblProofCaption);
            pnlRightCard.Controls.Add(lblDpCaption);
            pnlRightCard.Controls.Add(lblTotalError);
            pnlRightCard.Controls.Add(lblTotalCaption);
            pnlRightCard.Controls.Add(lblCostTitle);
            pnlRightCard.Location = new Point(489, 64);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(445, 420);
            pnlRightCard.TabIndex = 3;
            // 
            // pnlRemainingBar
            // 
            pnlRemainingBar.BackColor = Color.FromArgb(247, 246, 251);
            pnlRemainingBar.Controls.Add(lblRemaining);
            pnlRemainingBar.Controls.Add(lblRemainingCaption);
            pnlRemainingBar.Location = new Point(16, 352);
            pnlRemainingBar.Name = "pnlRemainingBar";
            pnlRemainingBar.Size = new Size(413, 44);
            pnlRemainingBar.TabIndex = 10;
            // 
            // lblRemaining
            // 
            lblRemaining.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.ForeColor = Color.FromArgb(17, 24, 39);
            lblRemaining.Location = new Point(283, 11);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(118, 22);
            lblRemaining.TabIndex = 1;
            lblRemaining.Text = "Rp 0";
            lblRemaining.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRemainingCaption
            // 
            lblRemainingCaption.AutoSize = true;
            lblRemainingCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRemainingCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblRemainingCaption.Location = new Point(12, 12);
            lblRemainingCaption.Name = "lblRemainingCaption";
            lblRemainingCaption.Size = new Size(103, 23);
            lblRemainingCaption.TabIndex = 0;
            lblRemainingCaption.Text = "Sisa Tagihan";
            // 
            // btnPhoto
            // 
            btnPhoto.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPhoto.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnPhoto.Depth = 0;
            btnPhoto.HighEmphasis = true;
            btnPhoto.Icon = null;
            btnPhoto.Location = new Point(16, 244);
            btnPhoto.Margin = new Padding(4, 6, 4, 6);
            btnPhoto.MouseState = MaterialSkin.MouseState.HOVER;
            btnPhoto.Name = "btnPhoto";
            btnPhoto.NoAccentTextColor = Color.Empty;
            btnPhoto.Size = new Size(110, 36);
            btnPhoto.TabIndex = 9;
            btnPhoto.Text = "pilih photo";
            btnPhoto.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnPhoto.UseAccentColor = false;
            btnPhoto.UseVisualStyleBackColor = true;
            // 
            // txtDP
            // 
            txtDP.BackColor = Color.White;
            txtDP.BaseColor = Color.White;
            txtDP.BorderColorA = Color.FromArgb(64, 158, 255);
            txtDP.BorderColorB = Color.FromArgb(220, 223, 230);
            txtDP.Font = new Font("Segoe UI", 12F);
            txtDP.ForeColor = Color.FromArgb(48, 49, 51);
            txtDP.Hint = "";
            txtDP.Location = new Point(16, 170);
            txtDP.MaxLength = 32767;
            txtDP.Multiline = false;
            txtDP.Name = "txtDP";
            txtDP.PasswordChar = '\0';
            txtDP.ScrollBars = ScrollBars.None;
            txtDP.SelectedText = "";
            txtDP.SelectionLength = 0;
            txtDP.SelectionStart = 0;
            txtDP.Size = new Size(413, 43);
            txtDP.TabIndex = 8;
            txtDP.TabStop = false;
            txtDP.UseSystemPasswordChar = false;
            // 
            // txtTotal
            // 
            txtTotal.BackColor = Color.White;
            txtTotal.BaseColor = Color.White;
            txtTotal.BorderColorA = Color.FromArgb(64, 158, 255);
            txtTotal.BorderColorB = Color.FromArgb(220, 223, 230);
            txtTotal.Font = new Font("Segoe UI", 12F);
            txtTotal.ForeColor = Color.FromArgb(48, 49, 51);
            txtTotal.Hint = "";
            txtTotal.Location = new Point(16, 74);
            txtTotal.MaxLength = 32767;
            txtTotal.Multiline = false;
            txtTotal.Name = "txtTotal";
            txtTotal.PasswordChar = '\0';
            txtTotal.ScrollBars = ScrollBars.None;
            txtTotal.SelectedText = "";
            txtTotal.SelectionLength = 0;
            txtTotal.SelectionStart = 0;
            txtTotal.Size = new Size(413, 43);
            txtTotal.TabIndex = 7;
            txtTotal.TabStop = false;
            txtTotal.UseSystemPasswordChar = false;
            // 
            // pnlPreview
            // 
            pnlPreview.BackColor = Color.FromArgb(247, 246, 251);
            pnlPreview.BorderStyle = BorderStyle.FixedSingle;
            pnlPreview.Controls.Add(lblPreview);
            pnlPreview.ForeColor = Color.Black;
            pnlPreview.Location = new Point(230, 244);
            pnlPreview.Name = "pnlPreview";
            pnlPreview.Size = new Size(199, 80);
            pnlPreview.TabIndex = 6;
            // 
            // lblPreview
            // 
            lblPreview.AllowDrop = true;
            lblPreview.Dock = DockStyle.Fill;
            lblPreview.ForeColor = Color.FromArgb(107, 114, 128);
            lblPreview.Location = new Point(0, 0);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new Size(197, 78);
            lblPreview.TabIndex = 0;
            lblPreview.Text = "Belum ada preview";
            lblPreview.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhoto
            // 
            lblPhoto.AutoSize = true;
            lblPhoto.ForeColor = Color.FromArgb(107, 114, 128);
            lblPhoto.Location = new Point(16, 288);
            lblPhoto.Name = "lblPhoto";
            lblPhoto.Size = new Size(158, 20);
            lblPhoto.TabIndex = 5;
            lblPhoto.Text = "Belum ada foto dipilih";
            // 
            // lblProofCaption
            // 
            lblProofCaption.AutoSize = true;
            lblProofCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProofCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblProofCaption.Location = new Point(16, 220);
            lblProofCaption.Name = "lblProofCaption";
            lblProofCaption.Size = new Size(113, 23);
            lblProofCaption.TabIndex = 4;
            lblProofCaption.Text = "Bukti Transfer";
            // 
            // lblDpCaption
            // 
            lblDpCaption.AutoSize = true;
            lblDpCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDpCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblDpCaption.Location = new Point(16, 148);
            lblDpCaption.Name = "lblDpCaption";
            lblDpCaption.Size = new Size(126, 23);
            lblDpCaption.TabIndex = 3;
            lblDpCaption.Text = "Jumlah DP (Rp)";
            // 
            // lblTotalError
            // 
            lblTotalError.AutoSize = true;
            lblTotalError.ForeColor = Color.FromArgb(217, 50, 69);
            lblTotalError.Location = new Point(16, 116);
            lblTotalError.Name = "lblTotalError";
            lblTotalError.Size = new Size(153, 20);
            lblTotalError.TabIndex = 2;
            lblTotalError.Text = "Total biaya wajib diisi";
            lblTotalError.Visible = false;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblTotalCaption.Location = new Point(16, 52);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(126, 23);
            lblTotalCaption.TabIndex = 1;
            lblTotalCaption.Text = "Total biaya (Rp)";
            // 
            // lblCostTitle
            // 
            lblCostTitle.AutoSize = true;
            lblCostTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCostTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblCostTitle.Location = new Point(16, 16);
            lblCostTitle.Name = "lblCostTitle";
            lblCostTitle.Size = new Size(219, 28);
            lblCostTitle.TabIndex = 0;
            lblCostTitle.Text = "Biaya dan Uang Muka";
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(pnlDivider);
            pnlFooter.Location = new Point(0, 496);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(960, 64);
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
            btnSave.Location = new Point(840, 14);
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
            btnCancel.Location = new Point(732, 14);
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
            pnlDivider.Size = new Size(960, 1);
            pnlDivider.TabIndex = 0;
            // 
            // NewProjectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(942, 560);
            Controls.Add(pnlFooter);
            Controls.Add(pnlRightCard);
            Controls.Add(pnlLeftCard);
            Controls.Add(btnClose);
            Controls.Add(lblHeaderTitle);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewProjectForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stonepoint - Projek Baru";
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
        private Label lblTitleCaption;
        private Label lblInfoTitle;
        private Label lblClientError;
        private Label lblClientCaption;
        private Label lblTitleError;
        private Label lblDeadlineError;
        private Label lblDeadlineCaption;
        private Label lblReceivedCaption;
        private Label lblNotesCaption;
        private ReaLTaiizor.Controls.HopeTextBox txtNotes;
        private ReaLTaiizor.Controls.HopeTextBox txtClient;
        private ReaLTaiizor.Controls.HopeTextBox txtTitle;
        private DateTimePicker dtDeadline;
        private DateTimePicker dtReceived;
        private Panel pnlRightCard;
        private Label lblTotalError;
        private Label lblTotalCaption;
        private Label lblCostTitle;
        private Panel pnlPreview;
        private Label lblPhoto;
        private Label lblProofCaption;
        private Label lblDpCaption;
        private ReaLTaiizor.Controls.HopeTextBox txtTotal;
        private Label lblPreview;
        private Panel pnlRemainingBar;
        private MaterialSkin.Controls.MaterialButton btnPhoto;
        private ReaLTaiizor.Controls.HopeTextBox txtDP;
        private Label lblRemaining;
        private Label lblRemainingCaption;
        private Panel pnlFooter;
        private Panel pnlDivider;
        private MaterialSkin.Controls.MaterialButton btnSave;
        private Button btnCancel;
    }
}