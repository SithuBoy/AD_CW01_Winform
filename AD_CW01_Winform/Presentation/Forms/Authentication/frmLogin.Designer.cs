namespace AD_CW01_Winform.Presentation.Forms.Authentication
{
    partial class frmLogin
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
            materialCard1 = new MaterialSkin3.Controls.MaterialCard();
            panel2 = new Panel();
            pictureBox3 = new PictureBox();
            txtPassword = new Material3.WinForms.Controls.MaterialTextField();
            lblStatus = new Label();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            txtUsername = new Material3.WinForms.Controls.MaterialTextField();
            label1 = new Label();
            lblNewAccount = new Label();
            label3 = new Label();
            label2 = new Label();
            btnLogin = new MaterialSkin3.Controls.MaterialButton();
            txtPassword01 = new MaterialSkin3.Controls.MaterialTextBox2();
            txtUsername01 = new MaterialSkin3.Controls.MaterialTextBox2();
            pictureBox1 = new PictureBox();
            materialCard1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(panel2);
            materialCard1.Controls.Add(lblStatus);
            materialCard1.Controls.Add(panel1);
            materialCard1.Controls.Add(label1);
            materialCard1.Controls.Add(lblNewAccount);
            materialCard1.Controls.Add(label3);
            materialCard1.Controls.Add(label2);
            materialCard1.Controls.Add(btnLogin);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(8, 8);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(352, 395);
            materialCard1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(txtPassword);
            panel2.Location = new Point(17, 141);
            panel2.Name = "panel2";
            panel2.Size = new Size(321, 90);
            panel2.TabIndex = 1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.padlock;
            pictureBox3.Location = new Point(4, 15);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(47, 50);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(255, 255, 255);
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.LabelText = "Password";
            txtPassword.Location = new Point(57, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(261, 83);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Variant = Material3.WinForms.Controls.MaterialTextFieldVariant.Outlined;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 287);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(91, 25);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status...";
            lblStatus.Visible = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(txtUsername);
            panel1.Location = new Point(17, 52);
            panel1.Name = "panel1";
            panel1.Size = new Size(321, 90);
            panel1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.user;
            pictureBox2.Location = new Point(4, 15);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(47, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(255, 255, 255);
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.LabelText = "Username";
            txtUsername.Location = new Point(57, 3);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(261, 83);
            txtUsername.TabIndex = 0;
            txtUsername.Variant = Material3.WinForms.Controls.MaterialTextFieldVariant.Outlined;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Microsoft YaHei", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(169, 150, 58);
            label1.Location = new Point(14, 14);
            label1.Name = "label1";
            label1.Size = new Size(324, 35);
            label1.TabIndex = 0;
            label1.Text = "Welcome to SmartStay Hotel";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNewAccount
            // 
            lblNewAccount.AutoSize = true;
            lblNewAccount.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblNewAccount.ForeColor = SystemColors.MenuHighlight;
            lblNewAccount.Location = new Point(74, 364);
            lblNewAccount.Name = "lblNewAccount";
            lblNewAccount.Size = new Size(171, 17);
            lblNewAccount.TabIndex = 3;
            lblNewAccount.Text = "Let's create a SmartStay Account";
            lblNewAccount.UseCompatibleTextRendering = true;
            lblNewAccount.Click += lblNewAccount_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 7F);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(12, 342);
            label3.Name = "label3";
            label3.Size = new Size(121, 13);
            label3.TabIndex = 3;
            label3.Text = "Don't have an Account?";
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft Sans Serif", 7F);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(21, 240);
            label2.Name = "label2";
            label2.Size = new Size(318, 30);
            label2.TabIndex = 3;
            label2.Text = "Provide your login credentials and click on Login button below or press Enter key after providing the password";
            // 
            // btnLogin
            // 
            btnLogin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogin.BackColor = SystemColors.Control;
            btnLogin.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnLogin.Depth = 0;
            btnLogin.ForeColor = Color.Red;
            btnLogin.HighEmphasis = true;
            btnLogin.Icon = null;
            btnLogin.Location = new Point(262, 276);
            btnLogin.Margin = new Padding(4, 6, 4, 6);
            btnLogin.MouseState = MaterialSkin3.MouseState.HOVER;
            btnLogin.Name = "btnLogin";
            btnLogin.NoAccentTextColor = Color.Empty;
            btnLogin.Size = new Size(66, 36);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Outlined;
            btnLogin.UseAccentColor = true;
            btnLogin.UseCompatibleTextRendering = true;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword01
            // 
            txtPassword01.AnimateReadOnly = false;
            txtPassword01.AutoCompleteMode = AutoCompleteMode.None;
            txtPassword01.AutoCompleteSource = AutoCompleteSource.None;
            txtPassword01.BackgroundImageLayout = ImageLayout.None;
            txtPassword01.CharacterCasing = CharacterCasing.Normal;
            txtPassword01.Depth = 0;
            txtPassword01.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPassword01.HideSelection = true;
            txtPassword01.Hint = "Password";
            txtPassword01.LeadingIcon = Properties.Resources.padlock;
            txtPassword01.Location = new Point(546, 479);
            txtPassword01.MaxLength = 32767;
            txtPassword01.MouseState = MaterialSkin3.MouseState.OUT;
            txtPassword01.Name = "txtPassword01";
            txtPassword01.PasswordChar = '●';
            txtPassword01.PrefixSuffixText = null;
            txtPassword01.ReadOnly = false;
            txtPassword01.RightToLeft = RightToLeft.No;
            txtPassword01.SelectedText = "";
            txtPassword01.SelectionLength = 0;
            txtPassword01.SelectionStart = 0;
            txtPassword01.ShortcutsEnabled = true;
            txtPassword01.Size = new Size(318, 48);
            txtPassword01.TabIndex = 1;
            txtPassword01.TabStop = false;
            txtPassword01.TextAlign = HorizontalAlignment.Left;
            txtPassword01.TrailingIcon = null;
            txtPassword01.UseAccent = false;
            txtPassword01.UseSystemPasswordChar = true;
            // 
            // txtUsername01
            // 
            txtUsername01.AnimateReadOnly = false;
            txtUsername01.AutoCompleteMode = AutoCompleteMode.None;
            txtUsername01.AutoCompleteSource = AutoCompleteSource.None;
            txtUsername01.BackgroundImageLayout = ImageLayout.None;
            txtUsername01.CharacterCasing = CharacterCasing.Normal;
            txtUsername01.Depth = 0;
            txtUsername01.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtUsername01.HideSelection = true;
            txtUsername01.Hint = "Username";
            txtUsername01.LeadingIcon = Properties.Resources.user;
            txtUsername01.Location = new Point(546, 425);
            txtUsername01.MaxLength = 32767;
            txtUsername01.MouseState = MaterialSkin3.MouseState.OUT;
            txtUsername01.Name = "txtUsername01";
            txtUsername01.PasswordChar = '\0';
            txtUsername01.PrefixSuffixText = null;
            txtUsername01.ReadOnly = false;
            txtUsername01.RightToLeft = RightToLeft.No;
            txtUsername01.SelectedText = "";
            txtUsername01.SelectionLength = 0;
            txtUsername01.SelectionStart = 0;
            txtUsername01.ShortcutsEnabled = true;
            txtUsername01.Size = new Size(318, 48);
            txtUsername01.TabIndex = 0;
            txtUsername01.TabStop = false;
            txtUsername01.TextAlign = HorizontalAlignment.Left;
            txtUsername01.TrailingIcon = null;
            txtUsername01.UseAccent = false;
            txtUsername01.UseSystemPasswordChar = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(367, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(381, 395);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Window;
            ClientSize = new Size(754, 410);
            Controls.Add(pictureBox1);
            Controls.Add(materialCard1);
            Controls.Add(txtUsername01);
            Controls.Add(txtPassword01);
            Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += frmLogin_FormClosing;
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private MaterialSkin3.Controls.MaterialCard materialCard1;
        private MaterialSkin3.Controls.MaterialTextBox2 txtUsername01;
        private Label label1;
        private MaterialSkin3.Controls.MaterialButton btnLogin;
        private MaterialSkin3.Controls.MaterialTextBox2 txtPassword01;
        private Label label2;
        private Label lblNewAccount;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblStatus;
        private Panel panel1;
        private Material3.WinForms.Controls.MaterialTextField txtUsername;
        private PictureBox pictureBox2;
        private Panel panel2;
        private PictureBox pictureBox3;
        private Material3.WinForms.Controls.MaterialTextField txtPassword;
    }
}