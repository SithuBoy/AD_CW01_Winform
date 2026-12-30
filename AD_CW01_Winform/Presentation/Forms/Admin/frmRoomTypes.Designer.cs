namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    partial class frmRoomTypes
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
            panel1 = new Panel();
            label1 = new Label();
            label3 = new Label();
            txtRoomType = new MaterialSkin3.Controls.MaterialTextBox2();
            btnSave = new Button();
            btnClear = new Button();
            radActive = new MaterialSkin3.Controls.MaterialRadioButton();
            radInactive = new MaterialSkin3.Controls.MaterialRadioButton();
            listRoomTypes = new ListBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(560, 39);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(177, 20);
            label1.TabIndex = 0;
            label1.Text = "Manage Room Types";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(301, 48);
            label3.Name = "label3";
            label3.Size = new Size(180, 20);
            label3.TabIndex = 2;
            label3.Text = "Registered Room Types";
            // 
            // txtRoomType
            // 
            txtRoomType.AnimateReadOnly = false;
            txtRoomType.AutoCompleteMode = AutoCompleteMode.None;
            txtRoomType.AutoCompleteSource = AutoCompleteSource.None;
            txtRoomType.BackgroundImageLayout = ImageLayout.None;
            txtRoomType.CharacterCasing = CharacterCasing.Normal;
            txtRoomType.Depth = 0;
            txtRoomType.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRoomType.HideSelection = true;
            txtRoomType.Hint = "Room Type";
            txtRoomType.LeadingIcon = null;
            txtRoomType.Location = new Point(22, 90);
            txtRoomType.MaxLength = 32767;
            txtRoomType.MouseState = MaterialSkin3.MouseState.OUT;
            txtRoomType.Name = "txtRoomType";
            txtRoomType.PasswordChar = '\0';
            txtRoomType.PrefixSuffixText = null;
            txtRoomType.ReadOnly = false;
            txtRoomType.RightToLeft = RightToLeft.No;
            txtRoomType.SelectedText = "";
            txtRoomType.SelectionLength = 0;
            txtRoomType.SelectionStart = 0;
            txtRoomType.ShortcutsEnabled = true;
            txtRoomType.Size = new Size(250, 48);
            txtRoomType.TabIndex = 3;
            txtRoomType.TabStop = false;
            txtRoomType.TextAlign = HorizontalAlignment.Left;
            txtRoomType.TrailingIcon = null;
            txtRoomType.UseAccent = false;
            txtRoomType.UseSystemPasswordChar = false;
            // 
            // btnSave
            // 
            btnSave.ForeColor = SystemColors.Highlight;
            btnSave.Location = new Point(466, 6);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(88, 43);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.ForeColor = SystemColors.WindowFrame;
            btnClear.Location = new Point(372, 6);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(88, 43);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // radActive
            // 
            radActive.AutoSize = true;
            radActive.Checked = true;
            radActive.Depth = 0;
            radActive.ForeColor = Color.Green;
            radActive.Location = new Point(22, 175);
            radActive.Margin = new Padding(0);
            radActive.MouseLocation = new Point(-1, -1);
            radActive.MouseState = MaterialSkin3.MouseState.HOVER;
            radActive.Name = "radActive";
            radActive.Ripple = true;
            radActive.Size = new Size(81, 37);
            radActive.TabIndex = 6;
            radActive.TabStop = true;
            radActive.Text = "Active";
            radActive.UseMnemonic = false;
            radActive.UseVisualStyleBackColor = true;
            // 
            // radInactive
            // 
            radInactive.AutoSize = true;
            radInactive.Depth = 0;
            radInactive.ForeColor = Color.DarkRed;
            radInactive.Location = new Point(22, 223);
            radInactive.Margin = new Padding(0);
            radInactive.MouseLocation = new Point(-1, -1);
            radInactive.MouseState = MaterialSkin3.MouseState.HOVER;
            radInactive.Name = "radInactive";
            radInactive.Ripple = true;
            radInactive.Size = new Size(92, 37);
            radInactive.TabIndex = 6;
            radInactive.TabStop = true;
            radInactive.Text = "Inactive";
            radInactive.UseMnemonic = false;
            radInactive.UseVisualStyleBackColor = true;
            // 
            // listRoomTypes
            // 
            listRoomTypes.FormattingEnabled = true;
            listRoomTypes.Location = new Point(310, 90);
            listRoomTypes.Name = "listRoomTypes";
            listRoomTypes.Size = new Size(238, 184);
            listRoomTypes.TabIndex = 7;
            listRoomTypes.SelectedIndexChanged += listRoomTypes_SelectedIndexChanged;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(btnClear);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 295);
            panel2.Name = "panel2";
            panel2.Size = new Size(560, 56);
            panel2.TabIndex = 8;
            // 
            // frmRoomTypes
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(560, 351);
            Controls.Add(panel2);
            Controls.Add(listRoomTypes);
            Controls.Add(radInactive);
            Controls.Add(radActive);
            Controls.Add(txtRoomType);
            Controls.Add(label3);
            Controls.Add(panel1);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4);
            Name = "frmRoomTypes";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frmRoomTypes_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label3;
        private MaterialSkin3.Controls.MaterialTextBox2 txtRoomType;
        private Button btnSave;
        private Button btnClear;
        private MaterialSkin3.Controls.MaterialRadioButton radActive;
        private MaterialSkin3.Controls.MaterialRadioButton radInactive;
        private ListBox listRoomTypes;
        private Panel panel2;
    }
}