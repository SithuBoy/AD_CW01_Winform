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
            lblStatus = new Label();
            label1 = new Label();
            lblNewAccount = new Label();
            label3 = new Label();
            label2 = new Label();
            btnLogin = new MaterialSkin3.Controls.MaterialButton();
            txtPassword = new MaterialSkin3.Controls.MaterialTextBox2();
            txtUsername = new MaterialSkin3.Controls.MaterialTextBox2();
            pictureBox1 = new PictureBox();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(lblStatus);
            materialCard1.Controls.Add(label1);
            materialCard1.Controls.Add(lblNewAccount);
            materialCard1.Controls.Add(label3);
            materialCard1.Controls.Add(label2);
            materialCard1.Controls.Add(btnLogin);
            materialCard1.Controls.Add(txtPassword);
            materialCard1.Controls.Add(txtUsername);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(8, 8);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(352, 340);
            materialCard1.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(18, 225);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(91, 25);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status...";
            lblStatus.Visible = false;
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
            lblNewAccount.Location = new Point(80, 302);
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
            label3.Location = new Point(18, 280);
            label3.Name = "label3";
            label3.Size = new Size(121, 13);
            label3.TabIndex = 3;
            label3.Text = "Don't have an Account?";
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft Sans Serif", 7F);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(17, 178);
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
            btnLogin.Location = new Point(268, 214);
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
            // txtPassword
            // 
            txtPassword.AnimateReadOnly = false;
            txtPassword.AutoCompleteMode = AutoCompleteMode.None;
            txtPassword.AutoCompleteSource = AutoCompleteSource.None;
            txtPassword.BackgroundImageLayout = ImageLayout.None;
            txtPassword.CharacterCasing = CharacterCasing.Normal;
            txtPassword.Depth = 0;
            txtPassword.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPassword.HideSelection = true;
            txtPassword.Hint = "Password";
            txtPassword.LeadingIcon = Properties.Resources.padlock;
            txtPassword.Location = new Point(17, 127);
            txtPassword.MaxLength = 32767;
            txtPassword.MouseState = MaterialSkin3.MouseState.OUT;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PrefixSuffixText = null;
            txtPassword.ReadOnly = false;
            txtPassword.RightToLeft = RightToLeft.No;
            txtPassword.SelectedText = "";
            txtPassword.SelectionLength = 0;
            txtPassword.SelectionStart = 0;
            txtPassword.ShortcutsEnabled = true;
            txtPassword.Size = new Size(318, 48);
            txtPassword.TabIndex = 1;
            txtPassword.TabStop = false;
            txtPassword.TextAlign = HorizontalAlignment.Left;
            txtPassword.TrailingIcon = null;
            txtPassword.UseAccent = false;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            txtUsername.AnimateReadOnly = false;
            txtUsername.AutoCompleteMode = AutoCompleteMode.None;
            txtUsername.AutoCompleteSource = AutoCompleteSource.None;
            txtUsername.BackgroundImageLayout = ImageLayout.None;
            txtUsername.CharacterCasing = CharacterCasing.Normal;
            txtUsername.Depth = 0;
            txtUsername.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtUsername.HideSelection = true;
            txtUsername.Hint = "Username";
            txtUsername.LeadingIcon = Properties.Resources.user;
            txtUsername.Location = new Point(17, 60);
            txtUsername.MaxLength = 32767;
            txtUsername.MouseState = MaterialSkin3.MouseState.OUT;
            txtUsername.Name = "txtUsername";
            txtUsername.PasswordChar = '\0';
            txtUsername.PrefixSuffixText = null;
            txtUsername.ReadOnly = false;
            txtUsername.RightToLeft = RightToLeft.No;
            txtUsername.SelectedText = "";
            txtUsername.SelectionLength = 0;
            txtUsername.SelectionStart = 0;
            txtUsername.ShortcutsEnabled = true;
            txtUsername.Size = new Size(318, 48);
            txtUsername.TabIndex = 0;
            txtUsername.TabStop = false;
            txtUsername.TextAlign = HorizontalAlignment.Left;
            txtUsername.TrailingIcon = null;
            txtUsername.UseAccent = false;
            txtUsername.UseSystemPasswordChar = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(367, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(366, 340);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(741, 357);
            Controls.Add(pictureBox1);
            Controls.Add(materialCard1);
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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private MaterialSkin3.Controls.MaterialCard materialCard1;
        private MaterialSkin3.Controls.MaterialTextBox2 txtUsername;
        private Label label1;
        private MaterialSkin3.Controls.MaterialButton btnLogin;
        private MaterialSkin3.Controls.MaterialTextBox2 txtPassword;
        private Label label2;
        private Label lblNewAccount;
        private Label label3;
        private PictureBox pictureBox1;
        private Label lblStatus;
    }
}