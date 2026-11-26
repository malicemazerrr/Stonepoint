namespace Project_Test.Forms
{
    partial class LoginForm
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
            pictureBox1 = new PictureBox();
            PicLogo = new ReaLTaiizor.Controls.HopePictureBox();
            panel1 = new Panel();
            label8 = new Label();
            label7 = new Label();
            hopeTextBox2 = new ReaLTaiizor.Controls.HopeTextBox();
            hopeTextBox1 = new ReaLTaiizor.Controls.HopeTextBox();
            label6 = new Label();
            label5 = new Label();
            button1 = new Button();
            label4 = new Label();
            checkBox1 = new CheckBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            materialLabel1 = new MaterialSkin.Controls.MaterialLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Stonepoint;
            pictureBox1.Location = new Point(216, 84);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(185, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // PicLogo
            // 
            PicLogo.BackColor = Color.FromArgb(192, 196, 204);
            PicLogo.BackgroundImageLayout = ImageLayout.Center;
            PicLogo.ErrorImage = null;
            PicLogo.Image = Properties.Resources.logo;
            PicLogo.ImageLocation = "";
            PicLogo.InitialImage = null;
            PicLogo.Location = new Point(285, 42);
            PicLogo.Name = "PicLogo";
            PicLogo.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            PicLogo.Size = new Size(36, 36);
            PicLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            PicLogo.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            PicLogo.TabIndex = 5;
            PicLogo.TabStop = false;
            PicLogo.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            PicLogo.Click += PicLogo_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(hopeTextBox2);
            panel1.Controls.Add(hopeTextBox1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(PicLogo);
            panel1.Location = new Point(86, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(625, 602);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.Blue;
            label8.Location = new Point(319, 494);
            label8.Name = "label8";
            label8.Size = new Size(51, 20);
            label8.TabIndex = 20;
            label8.Text = "Daftar";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(188, 494);
            label7.Name = "label7";
            label7.Size = new Size(137, 20);
            label7.TabIndex = 19;
            label7.Text = "Belum punya akun?";
            // 
            // hopeTextBox2
            // 
            hopeTextBox2.BackColor = Color.White;
            hopeTextBox2.BaseColor = Color.White;
            hopeTextBox2.BorderColorA = Color.FromArgb(64, 158, 255);
            hopeTextBox2.BorderColorB = Color.FromArgb(220, 223, 230);
            hopeTextBox2.Font = new Font("Segoe UI", 12F);
            hopeTextBox2.ForeColor = Color.FromArgb(48, 49, 51);
            hopeTextBox2.Hint = "Password : rahasia123";
            hopeTextBox2.Location = new Point(82, 323);
            hopeTextBox2.MaxLength = 32767;
            hopeTextBox2.Multiline = false;
            hopeTextBox2.Name = "hopeTextBox2";
            hopeTextBox2.PasswordChar = '\0';
            hopeTextBox2.ScrollBars = ScrollBars.None;
            hopeTextBox2.SelectedText = "";
            hopeTextBox2.SelectionLength = 0;
            hopeTextBox2.SelectionStart = 0;
            hopeTextBox2.Size = new Size(444, 43);
            hopeTextBox2.TabIndex = 18;
            hopeTextBox2.TabStop = false;
            hopeTextBox2.UseSystemPasswordChar = false;
            hopeTextBox2.Click += hopeTextBox2_Click;
            // 
            // hopeTextBox1
            // 
            hopeTextBox1.BackColor = Color.White;
            hopeTextBox1.BaseColor = Color.White;
            hopeTextBox1.BorderColorA = Color.FromArgb(64, 158, 255);
            hopeTextBox1.BorderColorB = Color.FromArgb(220, 223, 230);
            hopeTextBox1.Font = new Font("Segoe UI", 12F);
            hopeTextBox1.ForeColor = Color.FromArgb(48, 49, 51);
            hopeTextBox1.Hint = "Username : noe";
            hopeTextBox1.Location = new Point(82, 209);
            hopeTextBox1.MaxLength = 32767;
            hopeTextBox1.Multiline = false;
            hopeTextBox1.Name = "hopeTextBox1";
            hopeTextBox1.PasswordChar = '\0';
            hopeTextBox1.ScrollBars = ScrollBars.None;
            hopeTextBox1.SelectedText = "";
            hopeTextBox1.SelectionLength = 0;
            hopeTextBox1.SelectionStart = 0;
            hopeTextBox1.Size = new Size(444, 43);
            hopeTextBox1.TabIndex = 17;
            hopeTextBox1.TabStop = false;
            hopeTextBox1.UseSystemPasswordChar = false;
            hopeTextBox1.Click += hopeTextBox1_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.Red;
            label6.Location = new Point(82, 369);
            label6.Name = "label6";
            label6.Size = new Size(141, 20);
            label6.TabIndex = 16;
            label6.Text = "Password wajib diisi";
            label6.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Red;
            label5.Location = new Point(82, 255);
            label5.Name = "label5";
            label5.Size = new Size(146, 20);
            label5.TabIndex = 15;
            label5.Text = "Username wajib diisi";
            label5.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(114, 453);
            button1.Name = "button1";
            button1.Size = new Size(358, 38);
            button1.TabIndex = 14;
            button1.Text = "Masuk";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.ForeColor = Color.Blue;
            label4.Location = new Point(411, 369);
            label4.Name = "label4";
            label4.Size = new Size(115, 20);
            label4.TabIndex = 13;
            label4.Text = "Lupa password?";
            label4.TextAlign = ContentAlignment.TopCenter;
            label4.Click += label4_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(82, 402);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(158, 24);
            checkBox1.TabIndex = 12;
            checkBox1.Text = "Tampilan password";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 299);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 10;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 186);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 8;
            label2.Text = "Username";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Location = new Point(216, 131);
            label1.Name = "label1";
            label1.Size = new Size(171, 20);
            label1.TabIndex = 7;
            label1.Text = "Lacak progres proyekmu";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // materialLabel1
            // 
            materialLabel1.AutoSize = true;
            materialLabel1.Depth = 0;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(0, 0);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(1, 0);
            materialLabel1.TabIndex = 8;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 246, 251);
            ClientSize = new Size(817, 641);
            Controls.Add(materialLabel1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Stonepoint";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicLogo).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private ReaLTaiizor.Controls.HopePictureBox PicLogo;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private MaterialSkin.Controls.MaterialLabel materialLabel1;
        private Label label3;
        private CheckBox checkBox1;
        private Label label4;
        private Button button1;
        private Label label6;
        private Label label5;
        private ReaLTaiizor.Controls.HopeTextBox hopeTextBox1;
        private ReaLTaiizor.Controls.HopeTextBox hopeTextBox2;
        private Label label8;
        private Label label7;
    }
}