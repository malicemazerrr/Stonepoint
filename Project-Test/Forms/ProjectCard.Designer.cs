namespace Project_Test
{
    partial class ProjectCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlCardAccent = new Panel();
            lblCardTitle = new Label();
            lblCardClient = new Label();
            lblCardDeadline = new Label();
            lblCardStatus = new Label();
            btnOpen = new MaterialSkin.Controls.MaterialButton();
            lblCardRole = new Label();
            SuspendLayout();
            // 
            // pnlCardAccent
            // 
            pnlCardAccent.BackColor = Color.FromArgb(75, 31, 224);
            pnlCardAccent.Dock = DockStyle.Top;
            pnlCardAccent.Location = new Point(0, 0);
            pnlCardAccent.Name = "pnlCardAccent";
            pnlCardAccent.Size = new Size(320, 5);
            pnlCardAccent.TabIndex = 0;
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardTitle.Location = new Point(16, 16);
            lblCardTitle.MaximumSize = new Size(268, 36);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Size = new Size(79, 31);
            lblCardTitle.TabIndex = 1;
            lblCardTitle.Text = "label1";
            // 
            // lblCardClient
            // 
            lblCardClient.AutoSize = true;
            lblCardClient.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCardClient.ForeColor = Color.FromArgb(107, 114, 128);
            lblCardClient.Location = new Point(16, 58);
            lblCardClient.Name = "lblCardClient";
            lblCardClient.Size = new Size(55, 23);
            lblCardClient.TabIndex = 2;
            lblCardClient.Text = "label1";
            // 
            // lblCardDeadline
            // 
            lblCardDeadline.AutoSize = true;
            lblCardDeadline.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCardDeadline.ForeColor = Color.FromArgb(107, 114, 128);
            lblCardDeadline.Location = new Point(16, 82);
            lblCardDeadline.Name = "lblCardDeadline";
            lblCardDeadline.Size = new Size(55, 23);
            lblCardDeadline.TabIndex = 3;
            lblCardDeadline.Text = "label1";
            // 
            // lblCardStatus
            // 
            lblCardStatus.AutoSize = true;
            lblCardStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardStatus.ForeColor = Color.FromArgb(107, 114, 128);
            lblCardStatus.Location = new Point(16, 148);
            lblCardStatus.Name = "lblCardStatus";
            lblCardStatus.Size = new Size(59, 23);
            lblCardStatus.TabIndex = 4;
            lblCardStatus.Text = "label1";
            // 
            // btnOpen
            // 
            btnOpen.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnOpen.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnOpen.Depth = 0;
            btnOpen.HighEmphasis = true;
            btnOpen.Icon = null;
            btnOpen.Location = new Point(230, 142);
            btnOpen.Margin = new Padding(4, 6, 4, 6);
            btnOpen.MouseState = MaterialSkin.MouseState.HOVER;
            btnOpen.Name = "btnOpen";
            btnOpen.NoAccentTextColor = Color.Empty;
            btnOpen.Size = new Size(64, 36);
            btnOpen.TabIndex = 5;
            btnOpen.Text = "buka";
            btnOpen.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            btnOpen.UseAccentColor = false;
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += materialButton1_Click;
            // 
            // lblCardRole
            // 
            lblCardRole.AutoSize = true;
            lblCardRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCardRole.ForeColor = Color.FromArgb(75, 31, 224);
            lblCardRole.Location = new Point(217, 82);
            lblCardRole.Name = "lblCardRole";
            lblCardRole.Size = new Size(77, 20);
            lblCardRole.TabIndex = 6;
            lblCardRole.Text = "Penonton";
            // 
            // ProjectCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblCardRole);
            Controls.Add(btnOpen);
            Controls.Add(lblCardStatus);
            Controls.Add(lblCardDeadline);
            Controls.Add(lblCardClient);
            Controls.Add(lblCardTitle);
            Controls.Add(pnlCardAccent);
            Name = "ProjectCard";
            Size = new Size(320, 190);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCardAccent;
        private Label lblCardTitle;
        private Label lblCardClient;
        private Label lblCardDeadline;
        private Label lblCardStatus;
        private MaterialSkin.Controls.MaterialButton btnOpen;
        private Label lblCardRole;
    }
}
