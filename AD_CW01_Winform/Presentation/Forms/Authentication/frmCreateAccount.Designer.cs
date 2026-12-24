namespace AD_CW01_Winform.Presentation.Forms.Authentication
{
    partial class frmCreateAccount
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
            btnRegister = new MaterialSkin3.Controls.MaterialButton();
            panel2 = new Panel();
            panel1 = new Panel();
            listContacts = new ListBox();
            btnDeleteContact = new MaterialSkin3.Controls.MaterialFloatingActionButton();
            btnAddContact = new MaterialSkin3.Controls.MaterialFloatingActionButton();
            txtAddress = new MaterialSkin3.Controls.MaterialMultiLineTextBox2();
            txtContactNo = new MaterialSkin3.Controls.MaterialTextBox2();
            label2 = new Label();
            label1 = new Label();
            txtUsername = new MaterialSkin3.Controls.MaterialTextBox2();
            txtLName = new MaterialSkin3.Controls.MaterialTextBox2();
            txtPassword = new MaterialSkin3.Controls.MaterialTextBox2();
            txtNIC = new MaterialSkin3.Controls.MaterialTextBox2();
            txtMName = new MaterialSkin3.Controls.MaterialTextBox2();
            txtFName = new MaterialSkin3.Controls.MaterialTextBox2();
            pictureBox1 = new PictureBox();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(btnRegister);
            materialCard1.Controls.Add(panel2);
            materialCard1.Controls.Add(panel1);
            materialCard1.Controls.Add(listContacts);
            materialCard1.Controls.Add(btnDeleteContact);
            materialCard1.Controls.Add(btnAddContact);
            materialCard1.Controls.Add(txtAddress);
            materialCard1.Controls.Add(txtContactNo);
            materialCard1.Controls.Add(label2);
            materialCard1.Controls.Add(label1);
            materialCard1.Controls.Add(txtUsername);
            materialCard1.Controls.Add(txtLName);
            materialCard1.Controls.Add(txtPassword);
            materialCard1.Controls.Add(txtNIC);
            materialCard1.Controls.Add(txtMName);
            materialCard1.Controls.Add(txtFName);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(10, 11);
            materialCard1.Margin = new Padding(24, 23, 24, 23);
            materialCard1.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(24, 23, 24, 23);
            materialCard1.Size = new Size(489, 650);
            materialCard1.TabIndex = 0;
            // 
            // btnRegister
            // 
            btnRegister.AutoSize = false;
            btnRegister.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRegister.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRegister.Depth = 0;
            btnRegister.HighEmphasis = true;
            btnRegister.Icon = null;
            btnRegister.Location = new Point(314, 597);
            btnRegister.Margin = new Padding(4, 6, 4, 6);
            btnRegister.MouseState = MaterialSkin3.MouseState.HOVER;
            btnRegister.Name = "btnRegister";
            btnRegister.NoAccentTextColor = Color.Empty;
            btnRegister.Size = new Size(164, 36);
            btnRegister.TabIndex = 12;
            btnRegister.Text = "Register";
            btnRegister.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRegister.UseAccentColor = false;
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonShadow;
            panel2.Location = new Point(10, 578);
            panel2.Name = "panel2";
            panel2.Size = new Size(468, 1);
            panel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonShadow;
            panel1.Location = new Point(10, 445);
            panel1.Name = "panel1";
            panel1.Size = new Size(468, 1);
            panel1.TabIndex = 1;
            // 
            // listContacts
            // 
            listContacts.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listContacts.FormattingEnabled = true;
            listContacts.Location = new Point(248, 256);
            listContacts.Name = "listContacts";
            listContacts.Size = new Size(230, 100);
            listContacts.TabIndex = 7;
            // 
            // btnDeleteContact
            // 
            btnDeleteContact.Depth = 0;
            btnDeleteContact.Icon = Properties.Resources.delete;
            btnDeleteContact.Location = new Point(422, 372);
            btnDeleteContact.MouseState = MaterialSkin3.MouseState.HOVER;
            btnDeleteContact.Name = "btnDeleteContact";
            btnDeleteContact.Size = new Size(56, 56);
            btnDeleteContact.TabIndex = 8;
            btnDeleteContact.UseCompatibleTextRendering = true;
            btnDeleteContact.UseVisualStyleBackColor = true;
            btnDeleteContact.Click += btnDeleteContact_Click;
            // 
            // btnAddContact
            // 
            btnAddContact.Depth = 0;
            btnAddContact.Icon = Properties.Resources.plus;
            btnAddContact.Location = new Point(181, 248);
            btnAddContact.MouseState = MaterialSkin3.MouseState.HOVER;
            btnAddContact.Name = "btnAddContact";
            btnAddContact.Size = new Size(56, 56);
            btnAddContact.TabIndex = 6;
            btnAddContact.UseCompatibleTextRendering = true;
            btnAddContact.UseVisualStyleBackColor = true;
            btnAddContact.Click += btnAddContact_Click;
            // 
            // txtAddress
            // 
            txtAddress.AnimateReadOnly = false;
            txtAddress.BackgroundImageLayout = ImageLayout.None;
            txtAddress.CharacterCasing = CharacterCasing.Normal;
            txtAddress.Depth = 0;
            txtAddress.HideSelection = true;
            txtAddress.Hint = "Address";
            txtAddress.Location = new Point(248, 52);
            txtAddress.MaxLength = 32767;
            txtAddress.MouseState = MaterialSkin3.MouseState.OUT;
            txtAddress.Name = "txtAddress";
            txtAddress.PasswordChar = '\0';
            txtAddress.ReadOnly = false;
            txtAddress.ScrollBars = ScrollBars.None;
            txtAddress.SelectedText = "";
            txtAddress.SelectionLength = 0;
            txtAddress.SelectionStart = 0;
            txtAddress.ShortcutsEnabled = true;
            txtAddress.Size = new Size(230, 114);
            txtAddress.TabIndex = 3;
            txtAddress.TabStop = false;
            txtAddress.TextAlign = HorizontalAlignment.Left;
            txtAddress.UseAccent = false;
            txtAddress.UseSystemPasswordChar = false;
            // 
            // txtContactNo
            // 
            txtContactNo.AnimateReadOnly = false;
            txtContactNo.AutoCompleteMode = AutoCompleteMode.None;
            txtContactNo.AutoCompleteSource = AutoCompleteSource.None;
            txtContactNo.BackgroundImageLayout = ImageLayout.None;
            txtContactNo.CharacterCasing = CharacterCasing.Normal;
            txtContactNo.Depth = 0;
            txtContactNo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtContactNo.HideSelection = true;
            txtContactNo.Hint = "Contact No";
            txtContactNo.LeadingIcon = null;
            txtContactNo.Location = new Point(10, 256);
            txtContactNo.Margin = new Padding(5);
            txtContactNo.MaxLength = 32767;
            txtContactNo.MouseState = MaterialSkin3.MouseState.OUT;
            txtContactNo.Name = "txtContactNo";
            txtContactNo.PasswordChar = '\0';
            txtContactNo.PrefixSuffixText = null;
            txtContactNo.ReadOnly = false;
            txtContactNo.RightToLeft = RightToLeft.No;
            txtContactNo.SelectedText = "";
            txtContactNo.SelectionLength = 0;
            txtContactNo.SelectionStart = 0;
            txtContactNo.ShortcutsEnabled = true;
            txtContactNo.Size = new Size(163, 48);
            txtContactNo.TabIndex = 5;
            txtContactNo.TabStop = false;
            txtContactNo.TextAlign = HorizontalAlignment.Left;
            txtContactNo.TrailingIcon = null;
            txtContactNo.UseAccent = false;
            txtContactNo.UseSystemPasswordChar = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(10, 465);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(180, 25);
            label2.TabIndex = 1;
            label2.Text = "Login Credentials";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(10, 10);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(209, 25);
            label1.TabIndex = 1;
            label1.Text = "Personal Information";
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
            txtUsername.Location = new Point(10, 504);
            txtUsername.Margin = new Padding(5);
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
            txtUsername.Size = new Size(230, 48);
            txtUsername.TabIndex = 9;
            txtUsername.TabStop = false;
            txtUsername.TextAlign = HorizontalAlignment.Left;
            txtUsername.TrailingIcon = null;
            txtUsername.UseAccent = false;
            txtUsername.UseSystemPasswordChar = false;
            // 
            // txtLName
            // 
            txtLName.AnimateReadOnly = false;
            txtLName.AutoCompleteMode = AutoCompleteMode.None;
            txtLName.AutoCompleteSource = AutoCompleteSource.None;
            txtLName.BackgroundImageLayout = ImageLayout.None;
            txtLName.CharacterCasing = CharacterCasing.Normal;
            txtLName.Depth = 0;
            txtLName.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtLName.HideSelection = true;
            txtLName.Hint = "Last Name";
            txtLName.LeadingIcon = null;
            txtLName.Location = new Point(10, 184);
            txtLName.Margin = new Padding(5);
            txtLName.MaxLength = 32767;
            txtLName.MouseState = MaterialSkin3.MouseState.OUT;
            txtLName.Name = "txtLName";
            txtLName.PasswordChar = '\0';
            txtLName.PrefixSuffixText = null;
            txtLName.ReadOnly = false;
            txtLName.RightToLeft = RightToLeft.No;
            txtLName.SelectedText = "";
            txtLName.SelectionLength = 0;
            txtLName.SelectionStart = 0;
            txtLName.ShortcutsEnabled = true;
            txtLName.Size = new Size(230, 48);
            txtLName.TabIndex = 2;
            txtLName.TabStop = false;
            txtLName.TextAlign = HorizontalAlignment.Left;
            txtLName.TrailingIcon = null;
            txtLName.UseAccent = false;
            txtLName.UseSystemPasswordChar = false;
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
            txtPassword.Location = new Point(248, 504);
            txtPassword.Margin = new Padding(5);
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
            txtPassword.Size = new Size(230, 48);
            txtPassword.TabIndex = 10;
            txtPassword.TabStop = false;
            txtPassword.TextAlign = HorizontalAlignment.Left;
            txtPassword.TrailingIcon = null;
            txtPassword.UseAccent = false;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtNIC
            // 
            txtNIC.AnimateReadOnly = false;
            txtNIC.AutoCompleteMode = AutoCompleteMode.None;
            txtNIC.AutoCompleteSource = AutoCompleteSource.None;
            txtNIC.BackgroundImageLayout = ImageLayout.None;
            txtNIC.CharacterCasing = CharacterCasing.Normal;
            txtNIC.Depth = 0;
            txtNIC.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNIC.HideSelection = true;
            txtNIC.Hint = "NIC No";
            txtNIC.LeadingIcon = null;
            txtNIC.Location = new Point(248, 184);
            txtNIC.Margin = new Padding(5);
            txtNIC.MaxLength = 12;
            txtNIC.MouseState = MaterialSkin3.MouseState.OUT;
            txtNIC.Name = "txtNIC";
            txtNIC.PasswordChar = '\0';
            txtNIC.PrefixSuffixText = null;
            txtNIC.ReadOnly = false;
            txtNIC.RightToLeft = RightToLeft.No;
            txtNIC.SelectedText = "";
            txtNIC.SelectionLength = 0;
            txtNIC.SelectionStart = 0;
            txtNIC.ShortcutsEnabled = true;
            txtNIC.Size = new Size(230, 48);
            txtNIC.TabIndex = 4;
            txtNIC.TabStop = false;
            txtNIC.TextAlign = HorizontalAlignment.Left;
            txtNIC.TrailingIcon = null;
            txtNIC.UseAccent = false;
            txtNIC.UseSystemPasswordChar = false;
            // 
            // txtMName
            // 
            txtMName.AnimateReadOnly = false;
            txtMName.AutoCompleteMode = AutoCompleteMode.None;
            txtMName.AutoCompleteSource = AutoCompleteSource.None;
            txtMName.BackgroundImageLayout = ImageLayout.None;
            txtMName.CharacterCasing = CharacterCasing.Normal;
            txtMName.Depth = 0;
            txtMName.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtMName.HideSelection = true;
            txtMName.Hint = "Middle Name";
            txtMName.LeadingIcon = null;
            txtMName.Location = new Point(10, 118);
            txtMName.Margin = new Padding(5);
            txtMName.MaxLength = 32767;
            txtMName.MouseState = MaterialSkin3.MouseState.OUT;
            txtMName.Name = "txtMName";
            txtMName.PasswordChar = '\0';
            txtMName.PrefixSuffixText = null;
            txtMName.ReadOnly = false;
            txtMName.RightToLeft = RightToLeft.No;
            txtMName.SelectedText = "";
            txtMName.SelectionLength = 0;
            txtMName.SelectionStart = 0;
            txtMName.ShortcutsEnabled = true;
            txtMName.Size = new Size(230, 48);
            txtMName.TabIndex = 1;
            txtMName.TabStop = false;
            txtMName.TextAlign = HorizontalAlignment.Left;
            txtMName.TrailingIcon = null;
            txtMName.UseAccent = false;
            txtMName.UseSystemPasswordChar = false;
            // 
            // txtFName
            // 
            txtFName.AnimateReadOnly = false;
            txtFName.AutoCompleteMode = AutoCompleteMode.None;
            txtFName.AutoCompleteSource = AutoCompleteSource.None;
            txtFName.BackgroundImageLayout = ImageLayout.None;
            txtFName.CharacterCasing = CharacterCasing.Normal;
            txtFName.Depth = 0;
            txtFName.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFName.HideSelection = true;
            txtFName.Hint = "First Name";
            txtFName.LeadingIcon = null;
            txtFName.Location = new Point(10, 44);
            txtFName.Margin = new Padding(5);
            txtFName.MaxLength = 32767;
            txtFName.MouseState = MaterialSkin3.MouseState.OUT;
            txtFName.Name = "txtFName";
            txtFName.PasswordChar = '\0';
            txtFName.PrefixSuffixText = null;
            txtFName.ReadOnly = false;
            txtFName.RightToLeft = RightToLeft.No;
            txtFName.SelectedText = "";
            txtFName.SelectionLength = 0;
            txtFName.SelectionStart = 0;
            txtFName.ShortcutsEnabled = true;
            txtFName.Size = new Size(230, 48);
            txtFName.TabIndex = 0;
            txtFName.TabStop = false;
            txtFName.TextAlign = HorizontalAlignment.Left;
            txtFName.TrailingIcon = null;
            txtFName.UseAccent = false;
            txtFName.UseSystemPasswordChar = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.create_account;
            pictureBox1.Location = new Point(503, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(378, 650);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // frmCreateAccount
            // 
            AutoScaleDimensions = new SizeF(12F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.WindowFrame;
            ClientSize = new Size(893, 670);
            Controls.Add(pictureBox1);
            Controls.Add(materialCard1);
            Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmCreateAccount";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private MaterialSkin3.Controls.MaterialCard materialCard1;
        private MaterialSkin3.Controls.MaterialTextBox2 txtLName;
        private MaterialSkin3.Controls.MaterialTextBox2 txtNIC;
        private MaterialSkin3.Controls.MaterialTextBox2 txtMName;
        private MaterialSkin3.Controls.MaterialTextBox2 txtFName;
        private Label label1;
        private MaterialSkin3.Controls.MaterialMultiLineTextBox2 txtAddress;
        private Label label2;
        private MaterialSkin3.Controls.MaterialFloatingActionButton btnAddContact;
        private MaterialSkin3.Controls.MaterialTextBox2 txtContactNo;
        private MaterialSkin3.Controls.MaterialTextBox2 txtUsername;
        private MaterialSkin3.Controls.MaterialTextBox2 txtPassword;
        private MaterialSkin3.Controls.MaterialFloatingActionButton btnDeleteContact;
        private ListBox listContacts;
        private Panel panel1;
        private Panel panel2;
        private MaterialSkin3.Controls.MaterialButton btnRegister;
        private PictureBox pictureBox1;
    }
}