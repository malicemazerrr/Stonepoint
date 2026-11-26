namespace Project_Test
{
    partial class AccountSettingsform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountSettingsform));
            pnlHeader = new Panel();
            pictureBox1 = new PictureBox();
            hopeButton1 = new ReaLTaiizor.Controls.HopeButton();
            label1 = new Label();
            btnProfileAvatar = new ReaLTaiizor.Controls.HopeButton();
            lblGreeting = new Label();
            PicLogo = new ReaLTaiizor.Controls.HopePictureBox();
            btnBack = new MaterialSkin.Controls.MaterialButton();
            pnlProfileCard = new Panel();
            btnSaveProfile = new MaterialSkin.Controls.MaterialButton();
            txtEmail = new ReaLTaiizor.Controls.HopeTextBox();
            lblEmailError = new Label();
            lblProfileSuccess = new Label();
            lblEmailCaption = new Label();
            lblUsernameHint = new Label();
            txtUsername = new ReaLTaiizor.Controls.HopeTextBox();
            lblUsernameCaption = new Label();
            txtName = new ReaLTaiizor.Controls.HopeTextBox();
            lblNameCaption = new Label();
            lblProfileText = new Label();
            pnlPasswordCard = new Panel();
            btnChangePassword = new MaterialSkin.Controls.MaterialButton();
            chkShowPassword = new CheckBox();
            txtRepeatPassword = new ReaLTaiizor.Controls.HopeTextBox();
            txtNewPassword = new ReaLTaiizor.Controls.HopeTextBox();
            txtOldPassword = new ReaLTaiizor.Controls.HopeTextBox();
            lblPasswordSuccess = new Label();
            lblRepeatError = new Label();
            lblRepeatCaption = new Label();
            lblNewError = new Label();
            lblNewCaption = new Label();
            lblOldError = new Label();
            lblOldCaption = new Label();
            lblPasswordTitle = new Label();
            btnLogout = new Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            pnlProfileCard.SuspendLayout();
            pnlPasswordCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Controls.Add(hopeButton1);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnProfileAvatar);
            pnlHeader.Controls.Add(lblGreeting);
            pnlHeader.Controls.Add(PicLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1262, 73);
            pnlHeader.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Stonepoint;
            pictureBox1.Location = new Point(103, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(185, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // hopeButton1
            // 
            hopeButton1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            hopeButton1.BorderColor = Color.FromArgb(220, 223, 230);
            hopeButton1.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            hopeButton1.DangerColor = Color.FromArgb(245, 108, 108);
            hopeButton1.DefaultColor = Color.FromArgb(255, 255, 255);
            hopeButton1.Font = new Font("Segoe UI", 12F);
            hopeButton1.HoverTextColor = Color.FromArgb(48, 49, 51);
            hopeButton1.InfoColor = Color.FromArgb(144, 147, 153);
            hopeButton1.Location = new Point(1142, 17);
            hopeButton1.Margin = new Padding(3, 1, 3, 1);
            hopeButton1.Name = "hopeButton1";
            hopeButton1.PrimaryColor = Color.FromArgb(75, 31, 224);
            hopeButton1.Size = new Size(36, 36);
            hopeButton1.SuccessColor = Color.FromArgb(103, 194, 58);
            hopeButton1.TabIndex = 6;
            hopeButton1.Text = "N";
            hopeButton1.TextColor = Color.White;
            hopeButton1.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1047, 27);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 5;
            label1.Text = "Halo, Noe";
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
            btnProfileAvatar.Location = new Point(2361, 21);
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
            lblGreeting.Location = new Point(2268, 27);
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
            // btnBack
            // 
            btnBack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnBack.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnBack.Depth = 0;
            btnBack.HighEmphasis = true;
            btnBack.Icon = null;
            btnBack.Location = new Point(320, 82);
            btnBack.Margin = new Padding(4, 6, 4, 6);
            btnBack.MouseState = MaterialSkin.MouseState.HOVER;
            btnBack.Name = "btnBack";
            btnBack.NoAccentTextColor = Color.Empty;
            btnBack.Size = new Size(210, 36);
            btnBack.TabIndex = 4;
            btnBack.Text = " < Kembali ke Dashboard";
            btnBack.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnBack.UseAccentColor = false;
            btnBack.UseVisualStyleBackColor = true;
            // 
            // pnlProfileCard
            // 
            pnlProfileCard.Anchor = AnchorStyles.Top;
            pnlProfileCard.BackColor = Color.White;
            pnlProfileCard.BorderStyle = BorderStyle.FixedSingle;
            pnlProfileCard.Controls.Add(btnSaveProfile);
            pnlProfileCard.Controls.Add(txtEmail);
            pnlProfileCard.Controls.Add(lblEmailError);
            pnlProfileCard.Controls.Add(lblProfileSuccess);
            pnlProfileCard.Controls.Add(lblEmailCaption);
            pnlProfileCard.Controls.Add(lblUsernameHint);
            pnlProfileCard.Controls.Add(txtUsername);
            pnlProfileCard.Controls.Add(lblUsernameCaption);
            pnlProfileCard.Controls.Add(txtName);
            pnlProfileCard.Controls.Add(lblNameCaption);
            pnlProfileCard.Controls.Add(lblProfileText);
            pnlProfileCard.Location = new Point(320, 132);
            pnlProfileCard.Name = "pnlProfileCard";
            pnlProfileCard.Size = new Size(640, 290);
            pnlProfileCard.TabIndex = 5;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveProfile.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSaveProfile.Depth = 0;
            btnSaveProfile.HighEmphasis = true;
            btnSaveProfile.Icon = null;
            btnSaveProfile.Location = new Point(16, 238);
            btnSaveProfile.Margin = new Padding(4, 6, 4, 6);
            btnSaveProfile.MouseState = MaterialSkin.MouseState.HOVER;
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.NoAccentTextColor = Color.Empty;
            btnSaveProfile.Size = new Size(130, 36);
            btnSaveProfile.TabIndex = 10;
            btnSaveProfile.Text = "Simpan Profil";
            btnSaveProfile.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSaveProfile.UseAccentColor = false;
            btnSaveProfile.UseVisualStyleBackColor = true;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BaseColor = Color.White;
            txtEmail.BorderColorA = Color.FromArgb(64, 158, 255);
            txtEmail.BorderColorB = Color.FromArgb(220, 223, 230);
            txtEmail.Font = new Font("Segoe UI", 12F);
            txtEmail.ForeColor = Color.FromArgb(48, 49, 51);
            txtEmail.Hint = "";
            txtEmail.Location = new Point(16, 170);
            txtEmail.MaxLength = 32767;
            txtEmail.Multiline = false;
            txtEmail.Name = "txtEmail";
            txtEmail.PasswordChar = '\0';
            txtEmail.ScrollBars = ScrollBars.None;
            txtEmail.SelectedText = "";
            txtEmail.SelectionLength = 0;
            txtEmail.SelectionStart = 0;
            txtEmail.Size = new Size(608, 43);
            txtEmail.TabIndex = 9;
            txtEmail.TabStop = false;
            txtEmail.Text = "noe@mail.com";
            txtEmail.UseSystemPasswordChar = false;
            // 
            // lblEmailError
            // 
            lblEmailError.AutoSize = true;
            lblEmailError.ForeColor = Color.FromArgb(217, 50, 69);
            lblEmailError.Location = new Point(16, 212);
            lblEmailError.Name = "lblEmailError";
            lblEmailError.Size = new Size(170, 20);
            lblEmailError.TabIndex = 8;
            lblEmailError.Text = "Format email tidak valid";
            lblEmailError.Visible = false;
            // 
            // lblProfileSuccess
            // 
            lblProfileSuccess.AutoSize = true;
            lblProfileSuccess.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProfileSuccess.ForeColor = Color.FromArgb(75, 31, 224);
            lblProfileSuccess.Location = new Point(16, 212);
            lblProfileSuccess.Name = "lblProfileSuccess";
            lblProfileSuccess.Size = new Size(180, 23);
            lblProfileSuccess.TabIndex = 7;
            lblProfileSuccess.Text = "Perubahan tersimpan";
            lblProfileSuccess.Visible = false;
            // 
            // lblEmailCaption
            // 
            lblEmailCaption.AutoSize = true;
            lblEmailCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmailCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblEmailCaption.Location = new Point(16, 148);
            lblEmailCaption.Name = "lblEmailCaption";
            lblEmailCaption.Size = new Size(51, 23);
            lblEmailCaption.TabIndex = 6;
            lblEmailCaption.Text = "Email";
            // 
            // lblUsernameHint
            // 
            lblUsernameHint.AutoSize = true;
            lblUsernameHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblUsernameHint.Location = new Point(328, 118);
            lblUsernameHint.Name = "lblUsernameHint";
            lblUsernameHint.Size = new Size(193, 20);
            lblUsernameHint.TabIndex = 5;
            lblUsernameHint.Text = "Username tidak bisa diubah";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BaseColor = Color.White;
            txtUsername.BorderColorA = Color.FromArgb(64, 158, 255);
            txtUsername.BorderColorB = Color.FromArgb(220, 223, 230);
            txtUsername.Enabled = false;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.ForeColor = Color.FromArgb(48, 49, 51);
            txtUsername.Hint = "";
            txtUsername.Location = new Point(328, 74);
            txtUsername.MaxLength = 32767;
            txtUsername.Multiline = false;
            txtUsername.Name = "txtUsername";
            txtUsername.PasswordChar = '\0';
            txtUsername.ScrollBars = ScrollBars.None;
            txtUsername.SelectedText = "";
            txtUsername.SelectionLength = 0;
            txtUsername.SelectionStart = 0;
            txtUsername.Size = new Size(296, 43);
            txtUsername.TabIndex = 4;
            txtUsername.TabStop = false;
            txtUsername.Text = "noe";
            txtUsername.UseSystemPasswordChar = false;
            // 
            // lblUsernameCaption
            // 
            lblUsernameCaption.AutoSize = true;
            lblUsernameCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsernameCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblUsernameCaption.Location = new Point(328, 52);
            lblUsernameCaption.Name = "lblUsernameCaption";
            lblUsernameCaption.RightToLeft = RightToLeft.No;
            lblUsernameCaption.Size = new Size(87, 23);
            lblUsernameCaption.TabIndex = 3;
            lblUsernameCaption.Text = "Username";
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.BaseColor = Color.White;
            txtName.BorderColorA = Color.FromArgb(64, 158, 255);
            txtName.BorderColorB = Color.FromArgb(220, 223, 230);
            txtName.Font = new Font("Segoe UI", 12F);
            txtName.ForeColor = Color.FromArgb(48, 49, 51);
            txtName.Hint = "";
            txtName.Location = new Point(16, 74);
            txtName.MaxLength = 32767;
            txtName.Multiline = false;
            txtName.Name = "txtName";
            txtName.PasswordChar = '\0';
            txtName.ScrollBars = ScrollBars.None;
            txtName.SelectedText = "";
            txtName.SelectionLength = 0;
            txtName.SelectionStart = 0;
            txtName.Size = new Size(296, 43);
            txtName.TabIndex = 2;
            txtName.TabStop = false;
            txtName.Text = "Noe";
            txtName.UseSystemPasswordChar = false;
            // 
            // lblNameCaption
            // 
            lblNameCaption.AutoSize = true;
            lblNameCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNameCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblNameCaption.Location = new Point(16, 47);
            lblNameCaption.Name = "lblNameCaption";
            lblNameCaption.Size = new Size(56, 23);
            lblNameCaption.TabIndex = 1;
            lblNameCaption.Text = "Nama";
            // 
            // lblProfileText
            // 
            lblProfileText.AutoSize = true;
            lblProfileText.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProfileText.ForeColor = Color.FromArgb(17, 24, 39);
            lblProfileText.Location = new Point(16, 16);
            lblProfileText.Name = "lblProfileText";
            lblProfileText.Size = new Size(86, 31);
            lblProfileText.TabIndex = 0;
            lblProfileText.Text = "Profile";
            // 
            // pnlPasswordCard
            // 
            pnlPasswordCard.Anchor = AnchorStyles.Top;
            pnlPasswordCard.BackColor = Color.White;
            pnlPasswordCard.BorderStyle = BorderStyle.FixedSingle;
            pnlPasswordCard.Controls.Add(btnChangePassword);
            pnlPasswordCard.Controls.Add(chkShowPassword);
            pnlPasswordCard.Controls.Add(txtRepeatPassword);
            pnlPasswordCard.Controls.Add(txtNewPassword);
            pnlPasswordCard.Controls.Add(txtOldPassword);
            pnlPasswordCard.Controls.Add(lblPasswordSuccess);
            pnlPasswordCard.Controls.Add(lblRepeatError);
            pnlPasswordCard.Controls.Add(lblRepeatCaption);
            pnlPasswordCard.Controls.Add(lblNewError);
            pnlPasswordCard.Controls.Add(lblNewCaption);
            pnlPasswordCard.Controls.Add(lblOldError);
            pnlPasswordCard.Controls.Add(lblOldCaption);
            pnlPasswordCard.Controls.Add(lblPasswordTitle);
            pnlPasswordCard.Location = new Point(320, 435);
            pnlPasswordCard.Name = "pnlPasswordCard";
            pnlPasswordCard.Size = new Size(640, 220);
            pnlPasswordCard.TabIndex = 6;
            // 
            // btnChangePassword
            // 
            btnChangePassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnChangePassword.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnChangePassword.Depth = 0;
            btnChangePassword.HighEmphasis = true;
            btnChangePassword.Icon = null;
            btnChangePassword.Location = new Point(464, 144);
            btnChangePassword.Margin = new Padding(4, 6, 4, 6);
            btnChangePassword.MouseState = MaterialSkin.MouseState.HOVER;
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.NoAccentTextColor = Color.Empty;
            btnChangePassword.Size = new Size(143, 36);
            btnChangePassword.TabIndex = 12;
            btnChangePassword.Text = "Ubah Password";
            btnChangePassword.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnChangePassword.UseAccentColor = false;
            btnChangePassword.UseVisualStyleBackColor = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.Location = new Point(16, 150);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(183, 27);
            chkShowPassword.TabIndex = 11;
            chkShowPassword.Text = "Tampilkan Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtRepeatPassword
            // 
            txtRepeatPassword.BackColor = Color.White;
            txtRepeatPassword.BaseColor = Color.White;
            txtRepeatPassword.BorderColorA = Color.FromArgb(64, 158, 255);
            txtRepeatPassword.BorderColorB = Color.FromArgb(220, 223, 230);
            txtRepeatPassword.Font = new Font("Segoe UI", 12F);
            txtRepeatPassword.ForeColor = Color.FromArgb(48, 49, 51);
            txtRepeatPassword.Hint = "";
            txtRepeatPassword.Location = new Point(432, 74);
            txtRepeatPassword.MaxLength = 32767;
            txtRepeatPassword.Multiline = false;
            txtRepeatPassword.Name = "txtRepeatPassword";
            txtRepeatPassword.PasswordChar = '\0';
            txtRepeatPassword.ScrollBars = ScrollBars.None;
            txtRepeatPassword.SelectedText = "";
            txtRepeatPassword.SelectionLength = 0;
            txtRepeatPassword.SelectionStart = 0;
            txtRepeatPassword.Size = new Size(192, 43);
            txtRepeatPassword.TabIndex = 10;
            txtRepeatPassword.TabStop = false;
            txtRepeatPassword.UseSystemPasswordChar = true;
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.White;
            txtNewPassword.BaseColor = Color.White;
            txtNewPassword.BorderColorA = Color.FromArgb(64, 158, 255);
            txtNewPassword.BorderColorB = Color.FromArgb(220, 223, 230);
            txtNewPassword.Font = new Font("Segoe UI", 12F);
            txtNewPassword.ForeColor = Color.FromArgb(48, 49, 51);
            txtNewPassword.Hint = "";
            txtNewPassword.Location = new Point(224, 74);
            txtNewPassword.MaxLength = 32767;
            txtNewPassword.Multiline = false;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '\0';
            txtNewPassword.ScrollBars = ScrollBars.None;
            txtNewPassword.SelectedText = "";
            txtNewPassword.SelectionLength = 0;
            txtNewPassword.SelectionStart = 0;
            txtNewPassword.Size = new Size(192, 43);
            txtNewPassword.TabIndex = 9;
            txtNewPassword.TabStop = false;
            txtNewPassword.UseSystemPasswordChar = true;
            // 
            // txtOldPassword
            // 
            txtOldPassword.BackColor = Color.White;
            txtOldPassword.BaseColor = Color.White;
            txtOldPassword.BorderColorA = Color.FromArgb(64, 158, 255);
            txtOldPassword.BorderColorB = Color.FromArgb(220, 223, 230);
            txtOldPassword.Font = new Font("Segoe UI", 12F);
            txtOldPassword.ForeColor = Color.FromArgb(48, 49, 51);
            txtOldPassword.Hint = "";
            txtOldPassword.Location = new Point(16, 74);
            txtOldPassword.MaxLength = 32767;
            txtOldPassword.Multiline = false;
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.PasswordChar = '\0';
            txtOldPassword.ScrollBars = ScrollBars.None;
            txtOldPassword.SelectedText = "";
            txtOldPassword.SelectionLength = 0;
            txtOldPassword.SelectionStart = 0;
            txtOldPassword.Size = new Size(192, 43);
            txtOldPassword.TabIndex = 8;
            txtOldPassword.TabStop = false;
            txtOldPassword.UseSystemPasswordChar = true;
            // 
            // lblPasswordSuccess
            // 
            lblPasswordSuccess.AutoSize = true;
            lblPasswordSuccess.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasswordSuccess.ForeColor = Color.FromArgb(75, 31, 224);
            lblPasswordSuccess.Location = new Point(260, 156);
            lblPasswordSuccess.Name = "lblPasswordSuccess";
            lblPasswordSuccess.Size = new Size(180, 23);
            lblPasswordSuccess.TabIndex = 7;
            lblPasswordSuccess.Text = "Perubahan tersimpan";
            lblPasswordSuccess.Visible = false;
            // 
            // lblRepeatError
            // 
            lblRepeatError.AutoSize = true;
            lblRepeatError.ForeColor = Color.FromArgb(217, 50, 69);
            lblRepeatError.Location = new Point(432, 116);
            lblRepeatError.Name = "lblRepeatError";
            lblRepeatError.Size = new Size(195, 20);
            lblRepeatError.TabIndex = 6;
            lblRepeatError.Text = "Ulangi password tidak sama";
            lblRepeatError.Visible = false;
            // 
            // lblRepeatCaption
            // 
            lblRepeatCaption.AutoSize = true;
            lblRepeatCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepeatCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblRepeatCaption.Location = new Point(432, 52);
            lblRepeatCaption.Name = "lblRepeatCaption";
            lblRepeatCaption.Size = new Size(174, 23);
            lblRepeatCaption.TabIndex = 5;
            lblRepeatCaption.Text = "Ulangi Password baru";
            // 
            // lblNewError
            // 
            lblNewError.AutoSize = true;
            lblNewError.ForeColor = Color.FromArgb(217, 50, 69);
            lblNewError.Location = new Point(224, 116);
            lblNewError.Name = "lblNewError";
            lblNewError.Size = new Size(231, 20);
            lblNewError.TabIndex = 4;
            lblNewError.Text = "Password baru minimal 8 karakter";
            lblNewError.Visible = false;
            // 
            // lblNewCaption
            // 
            lblNewCaption.AutoSize = true;
            lblNewCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNewCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblNewCaption.Location = new Point(224, 52);
            lblNewCaption.Name = "lblNewCaption";
            lblNewCaption.Size = new Size(120, 23);
            lblNewCaption.TabIndex = 3;
            lblNewCaption.Text = "Password baru";
            // 
            // lblOldError
            // 
            lblOldError.AutoSize = true;
            lblOldError.ForeColor = Color.FromArgb(217, 50, 69);
            lblOldError.Location = new Point(16, 116);
            lblOldError.Name = "lblOldError";
            lblOldError.Size = new Size(145, 20);
            lblOldError.TabIndex = 2;
            lblOldError.Text = "Password lama salah";
            lblOldError.Visible = false;
            // 
            // lblOldCaption
            // 
            lblOldCaption.AutoSize = true;
            lblOldCaption.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOldCaption.ForeColor = Color.FromArgb(107, 114, 128);
            lblOldCaption.Location = new Point(16, 52);
            lblOldCaption.Name = "lblOldCaption";
            lblOldCaption.Size = new Size(126, 23);
            lblOldCaption.TabIndex = 1;
            lblOldCaption.Text = "Password Lama";
            // 
            // lblPasswordTitle
            // 
            lblPasswordTitle.AutoSize = true;
            lblPasswordTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPasswordTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPasswordTitle.Location = new Point(16, 16);
            lblPasswordTitle.Name = "lblPasswordTitle";
            lblPasswordTitle.Size = new Size(178, 31);
            lblPasswordTitle.TabIndex = 0;
            lblPasswordTitle.Text = "Ganti Password";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top;
            btnLogout.BackColor = Color.White;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(217, 50, 69);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.FromArgb(217, 50, 69);
            btnLogout.Location = new Point(860, 661);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 36);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Keluar";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += button1_Click;
            // 
            // AccountSettingsform
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 246, 251);
            ClientSize = new Size(1262, 728);
            Controls.Add(btnLogout);
            Controls.Add(pnlPasswordCard);
            Controls.Add(pnlProfileCard);
            Controls.Add(btnBack);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AccountSettingsform";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stonepoint - Account Settings";
            WindowState = FormWindowState.Maximized;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            pnlProfileCard.ResumeLayout(false);
            pnlProfileCard.PerformLayout();
            pnlPasswordCard.ResumeLayout(false);
            pnlPasswordCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private ReaLTaiizor.Controls.HopeButton btnProfileAvatar;
        private Label lblGreeting;
        private ReaLTaiizor.Controls.HopePictureBox PicLogo;
        private ReaLTaiizor.Controls.HopeButton hopeButton1;
        private Label label1;
        private MaterialSkin.Controls.MaterialButton btnBack;
        private Panel pnlProfileCard;
        private Label lblProfileText;
        private Label lblUsernameCaption;
        private ReaLTaiizor.Controls.HopeTextBox txtName;
        private Label lblNameCaption;
        private Label lblUsernameHint;
        private ReaLTaiizor.Controls.HopeTextBox txtUsername;
        private Label lblEmailError;
        private Label lblProfileSuccess;
        private Label lblEmailCaption;
        private MaterialSkin.Controls.MaterialButton btnSaveProfile;
        private ReaLTaiizor.Controls.HopeTextBox txtEmail;
        private Panel pnlPasswordCard;
        private Label lblPasswordTitle;
        private Label lblNewCaption;
        private Label lblOldError;
        private Label lblOldCaption;
        private Label lblNewError;
        private Label lblRepeatError;
        public Label lblRepeatCaption;
        private ReaLTaiizor.Controls.HopeTextBox txtOldPassword;
        private Label lblPasswordSuccess;
        private MaterialSkin.Controls.MaterialButton btnChangePassword;
        private CheckBox chkShowPassword;
        private ReaLTaiizor.Controls.HopeTextBox txtRepeatPassword;
        private ReaLTaiizor.Controls.HopeTextBox txtNewPassword;
        private Button btnLogout;
        private PictureBox pictureBox1;
    }
}