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
            label2 = new Label();
            label3 = new Label();
            txtRoomType = new MaterialSkin3.Controls.MaterialTextBox2();
            btnSave = new Button();
            btnClear = new Button();
            listRoomTypes = new ListView();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ScrollBar;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(502, 39);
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(22, 217);
            label2.Name = "label2";
            label2.Size = new Size(194, 30);
            label2.TabIndex = 1;
            label2.Text = "Search, Add, Update Room Types.\r\nDelete may not be allowed.";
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
            txtRoomType.UseSystemPasswordChar = false;
            // 
            // btnSave
            // 
            btnSave.ForeColor = SystemColors.Highlight;
            btnSave.Location = new Point(184, 155);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(88, 32);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.ForeColor = SystemColors.WindowFrame;
            btnClear.Location = new Point(22, 155);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(88, 32);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // listRoomTypes
            // 
            listRoomTypes.Location = new Point(301, 71);
            listRoomTypes.Name = "listRoomTypes";
            listRoomTypes.Size = new Size(189, 173);
            listRoomTypes.TabIndex = 5;
            listRoomTypes.UseCompatibleStateImageBehavior = false;
            // 
            // frmRoomTypes
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(502, 256);
            Controls.Add(listRoomTypes);
            Controls.Add(label2);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(txtRoomType);
            Controls.Add(label3);
            Controls.Add(panel1);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4);
            Name = "frmRoomTypes";
            Text = "Manage Room Types";
            Load += frmRoomTypes_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private Label label3;
        private MaterialSkin3.Controls.MaterialTextBox2 txtRoomType;
        private Button btnSave;
        private Button btnClear;
        private ListView listRoomTypes;
    }
}