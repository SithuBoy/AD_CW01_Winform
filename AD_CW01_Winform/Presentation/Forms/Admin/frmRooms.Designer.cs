namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    partial class frmRooms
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
            tableLayoutPanel1 = new TableLayoutPanel();
            materialCard1 = new MaterialSkin3.Controls.MaterialCard();
            flpRooms = new FlowLayoutPanel();
            panel1 = new Panel();
            txtSearchRoom = new MaterialSkin3.Controls.MaterialTextBox2();
            materialCard2 = new MaterialSkin3.Controls.MaterialCard();
            btnRoomTypes = new MaterialSkin3.Controls.MaterialButton();
            label1 = new Label();
            materialCard3 = new MaterialSkin3.Controls.MaterialCard();
            materialCard4 = new MaterialSkin3.Controls.MaterialCard();
            btnChangeStatus = new Button();
            btnSave = new Button();
            btnClear = new Button();
            comAvalStatus = new MaterialSkin3.Controls.MaterialComboBox();
            comRoomType = new MaterialSkin3.Controls.MaterialComboBox();
            txtPrice = new MaterialSkin3.Controls.MaterialTextBox2();
            txtCapacity = new MaterialSkin3.Controls.MaterialTextBox2();
            txtRoomNo = new MaterialSkin3.Controls.MaterialTextBox2();
            label2 = new Label();
            btnSearchRooms = new MaterialSkin3.Controls.MaterialButton();
            tableLayoutPanel1.SuspendLayout();
            materialCard1.SuspendLayout();
            panel1.SuspendLayout();
            materialCard2.SuspendLayout();
            materialCard3.SuspendLayout();
            materialCard4.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(materialCard1, 1, 1);
            tableLayoutPanel1.Controls.Add(materialCard2, 0, 0);
            tableLayoutPanel1.Controls.Add(materialCard3, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(1083, 632);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(flpRooms);
            materialCard1.Controls.Add(panel1);
            materialCard1.Depth = 0;
            materialCard1.Dock = DockStyle.Fill;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(514, 94);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(555, 524);
            materialCard1.TabIndex = 1;
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.Location = new Point(14, 79);
            flpRooms.Name = "flpRooms";
            flpRooms.Size = new Size(527, 431);
            flpRooms.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSearchRooms);
            panel1.Controls.Add(txtSearchRoom);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(14, 14);
            panel1.Name = "panel1";
            panel1.Size = new Size(527, 65);
            panel1.TabIndex = 1;
            // 
            // txtSearchRoom
            // 
            txtSearchRoom.AnimateReadOnly = false;
            txtSearchRoom.AutoCompleteMode = AutoCompleteMode.None;
            txtSearchRoom.AutoCompleteSource = AutoCompleteSource.None;
            txtSearchRoom.BackgroundImageLayout = ImageLayout.None;
            txtSearchRoom.CharacterCasing = CharacterCasing.Normal;
            txtSearchRoom.Depth = 0;
            txtSearchRoom.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtSearchRoom.HideSelection = true;
            txtSearchRoom.Hint = "Search with Room No.";
            txtSearchRoom.LeadingIcon = Properties.Resources.search;
            txtSearchRoom.Location = new Point(6, 9);
            txtSearchRoom.MaxLength = 32767;
            txtSearchRoom.MouseState = MaterialSkin3.MouseState.OUT;
            txtSearchRoom.Name = "txtSearchRoom";
            txtSearchRoom.PasswordChar = '\0';
            txtSearchRoom.PrefixSuffixText = null;
            txtSearchRoom.ReadOnly = false;
            txtSearchRoom.RightToLeft = RightToLeft.No;
            txtSearchRoom.SelectedText = "";
            txtSearchRoom.SelectionLength = 0;
            txtSearchRoom.SelectionStart = 0;
            txtSearchRoom.ShortcutsEnabled = true;
            txtSearchRoom.Size = new Size(414, 48);
            txtSearchRoom.TabIndex = 0;
            txtSearchRoom.TabStop = false;
            txtSearchRoom.TextAlign = HorizontalAlignment.Left;
            txtSearchRoom.TrailingIcon = null;
            txtSearchRoom.UseAccent = false;
            txtSearchRoom.UseSystemPasswordChar = false;
            // 
            // materialCard2
            // 
            materialCard2.BackColor = Color.FromArgb(255, 255, 255);
            tableLayoutPanel1.SetColumnSpan(materialCard2, 2);
            materialCard2.Controls.Add(btnRoomTypes);
            materialCard2.Controls.Add(label1);
            materialCard2.Depth = 0;
            materialCard2.Dock = DockStyle.Fill;
            materialCard2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard2.Location = new Point(14, 14);
            materialCard2.Margin = new Padding(14);
            materialCard2.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard2.Name = "materialCard2";
            materialCard2.Padding = new Padding(2);
            materialCard2.Size = new Size(1055, 52);
            materialCard2.TabIndex = 0;
            // 
            // btnRoomTypes
            // 
            btnRoomTypes.AutoSize = false;
            btnRoomTypes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRoomTypes.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRoomTypes.Depth = 0;
            btnRoomTypes.Dock = DockStyle.Right;
            btnRoomTypes.HighEmphasis = true;
            btnRoomTypes.Icon = null;
            btnRoomTypes.Location = new Point(926, 2);
            btnRoomTypes.Margin = new Padding(0, 5, 5, 5);
            btnRoomTypes.MouseState = MaterialSkin3.MouseState.HOVER;
            btnRoomTypes.Name = "btnRoomTypes";
            btnRoomTypes.NoAccentTextColor = Color.Empty;
            btnRoomTypes.Padding = new Padding(2);
            btnRoomTypes.Size = new Size(127, 48);
            btnRoomTypes.TabIndex = 0;
            btnRoomTypes.Text = "Room Types";
            btnRoomTypes.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Contained;
            btnRoomTypes.UseAccentColor = false;
            btnRoomTypes.UseVisualStyleBackColor = true;
            btnRoomTypes.Click += btnRoomTypes_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(24, 116, 208);
            label1.Location = new Point(5, 13);
            label1.Name = "label1";
            label1.Size = new Size(84, 25);
            label1.TabIndex = 0;
            label1.Text = "Rooms";
            // 
            // materialCard3
            // 
            materialCard3.BackColor = Color.FromArgb(255, 255, 255);
            materialCard3.Controls.Add(materialCard4);
            materialCard3.Controls.Add(comAvalStatus);
            materialCard3.Controls.Add(comRoomType);
            materialCard3.Controls.Add(txtPrice);
            materialCard3.Controls.Add(txtCapacity);
            materialCard3.Controls.Add(txtRoomNo);
            materialCard3.Controls.Add(label2);
            materialCard3.Depth = 0;
            materialCard3.Dock = DockStyle.Fill;
            materialCard3.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard3.Location = new Point(14, 94);
            materialCard3.Margin = new Padding(14);
            materialCard3.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard3.Name = "materialCard3";
            materialCard3.Padding = new Padding(14);
            materialCard3.Size = new Size(472, 524);
            materialCard3.TabIndex = 2;
            // 
            // materialCard4
            // 
            materialCard4.BackColor = Color.FromArgb(255, 255, 255);
            materialCard4.Controls.Add(btnChangeStatus);
            materialCard4.Controls.Add(btnSave);
            materialCard4.Controls.Add(btnClear);
            materialCard4.Depth = 0;
            materialCard4.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard4.Location = new Point(17, 381);
            materialCard4.Margin = new Padding(14);
            materialCard4.MouseState = MaterialSkin3.MouseState.HOVER;
            materialCard4.Name = "materialCard4";
            materialCard4.Padding = new Padding(14);
            materialCard4.Size = new Size(438, 104);
            materialCard4.TabIndex = 5;
            // 
            // btnChangeStatus
            // 
            btnChangeStatus.ForeColor = SystemColors.WindowFrame;
            btnChangeStatus.Location = new Point(17, 55);
            btnChangeStatus.Name = "btnChangeStatus";
            btnChangeStatus.Size = new Size(404, 32);
            btnChangeStatus.TabIndex = 1;
            btnChangeStatus.Text = "Change Status";
            btnChangeStatus.UseVisualStyleBackColor = true;
            btnChangeStatus.Click += btnChangeStatus_Click;
            // 
            // btnSave
            // 
            btnSave.ForeColor = SystemColors.Highlight;
            btnSave.Location = new Point(221, 17);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(200, 32);
            btnSave.TabIndex = 0;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.ForeColor = Color.Gray;
            btnClear.Location = new Point(17, 17);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(200, 32);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // comAvalStatus
            // 
            comAvalStatus.AutoResize = false;
            comAvalStatus.BackColor = Color.FromArgb(255, 255, 255);
            comAvalStatus.Depth = 0;
            comAvalStatus.DrawMode = DrawMode.OwnerDrawVariable;
            comAvalStatus.DropDownHeight = 174;
            comAvalStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            comAvalStatus.DropDownWidth = 121;
            comAvalStatus.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            comAvalStatus.ForeColor = Color.FromArgb(222, 0, 0, 0);
            comAvalStatus.FormattingEnabled = true;
            comAvalStatus.Hint = "Availability Status";
            comAvalStatus.IntegralHeight = false;
            comAvalStatus.ItemHeight = 43;
            comAvalStatus.Location = new Point(17, 315);
            comAvalStatus.MaxDropDownItems = 4;
            comAvalStatus.MouseState = MaterialSkin3.MouseState.OUT;
            comAvalStatus.Name = "comAvalStatus";
            comAvalStatus.Size = new Size(438, 49);
            comAvalStatus.StartIndex = 0;
            comAvalStatus.TabIndex = 4;
            // 
            // comRoomType
            // 
            comRoomType.AutoResize = false;
            comRoomType.BackColor = Color.FromArgb(255, 255, 255);
            comRoomType.Depth = 0;
            comRoomType.DrawMode = DrawMode.OwnerDrawVariable;
            comRoomType.DropDownHeight = 174;
            comRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            comRoomType.DropDownWidth = 121;
            comRoomType.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            comRoomType.ForeColor = Color.FromArgb(222, 0, 0, 0);
            comRoomType.FormattingEnabled = true;
            comRoomType.Hint = "Room Type";
            comRoomType.IntegralHeight = false;
            comRoomType.ItemHeight = 43;
            comRoomType.Location = new Point(17, 118);
            comRoomType.MaxDropDownItems = 4;
            comRoomType.MouseState = MaterialSkin3.MouseState.OUT;
            comRoomType.Name = "comRoomType";
            comRoomType.Size = new Size(438, 49);
            comRoomType.StartIndex = 0;
            comRoomType.TabIndex = 1;
            // 
            // txtPrice
            // 
            txtPrice.AnimateReadOnly = false;
            txtPrice.AutoCompleteMode = AutoCompleteMode.None;
            txtPrice.AutoCompleteSource = AutoCompleteSource.None;
            txtPrice.BackgroundImageLayout = ImageLayout.None;
            txtPrice.CharacterCasing = CharacterCasing.Normal;
            txtPrice.Depth = 0;
            txtPrice.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPrice.HideSelection = true;
            txtPrice.Hint = "Price";
            txtPrice.LeadingIcon = null;
            txtPrice.Location = new Point(17, 247);
            txtPrice.MaxLength = 32767;
            txtPrice.MouseState = MaterialSkin3.MouseState.OUT;
            txtPrice.Name = "txtPrice";
            txtPrice.PasswordChar = '\0';
            txtPrice.PrefixSuffix = MaterialSkin3.Controls.MaterialTextBox2.PrefixSuffixTypes.Prefix;
            txtPrice.PrefixSuffixText = "LKR. ";
            txtPrice.ReadOnly = false;
            txtPrice.RightToLeft = RightToLeft.No;
            txtPrice.SelectedText = "";
            txtPrice.SelectionLength = 0;
            txtPrice.SelectionStart = 0;
            txtPrice.ShortcutsEnabled = true;
            txtPrice.Size = new Size(438, 48);
            txtPrice.TabIndex = 3;
            txtPrice.TabStop = false;
            txtPrice.Text = "0.00";
            txtPrice.TextAlign = HorizontalAlignment.Right;
            txtPrice.TrailingIcon = null;
            txtPrice.UseAccent = false;
            txtPrice.UseSystemPasswordChar = false;
            // 
            // txtCapacity
            // 
            txtCapacity.AnimateReadOnly = false;
            txtCapacity.AutoCompleteMode = AutoCompleteMode.None;
            txtCapacity.AutoCompleteSource = AutoCompleteSource.None;
            txtCapacity.BackgroundImageLayout = ImageLayout.None;
            txtCapacity.CharacterCasing = CharacterCasing.Normal;
            txtCapacity.Depth = 0;
            txtCapacity.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtCapacity.HideSelection = true;
            txtCapacity.Hint = "Capacity";
            txtCapacity.LeadingIcon = null;
            txtCapacity.Location = new Point(17, 182);
            txtCapacity.MaxLength = 32767;
            txtCapacity.MouseState = MaterialSkin3.MouseState.OUT;
            txtCapacity.Name = "txtCapacity";
            txtCapacity.PasswordChar = '\0';
            txtCapacity.PrefixSuffix = MaterialSkin3.Controls.MaterialTextBox2.PrefixSuffixTypes.Suffix;
            txtCapacity.PrefixSuffixText = "persons";
            txtCapacity.ReadOnly = false;
            txtCapacity.RightToLeft = RightToLeft.Yes;
            txtCapacity.SelectedText = "";
            txtCapacity.SelectionLength = 0;
            txtCapacity.SelectionStart = 0;
            txtCapacity.ShortcutsEnabled = true;
            txtCapacity.Size = new Size(438, 48);
            txtCapacity.TabIndex = 2;
            txtCapacity.TabStop = false;
            txtCapacity.TextAlign = HorizontalAlignment.Right;
            txtCapacity.TrailingIcon = null;
            txtCapacity.UseAccent = false;
            txtCapacity.UseSystemPasswordChar = false;
            // 
            // txtRoomNo
            // 
            txtRoomNo.AnimateReadOnly = false;
            txtRoomNo.AutoCompleteMode = AutoCompleteMode.None;
            txtRoomNo.AutoCompleteSource = AutoCompleteSource.None;
            txtRoomNo.BackgroundImageLayout = ImageLayout.None;
            txtRoomNo.CharacterCasing = CharacterCasing.Normal;
            txtRoomNo.Depth = 0;
            txtRoomNo.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtRoomNo.HideSelection = true;
            txtRoomNo.Hint = "Room No.";
            txtRoomNo.LeadingIcon = null;
            txtRoomNo.Location = new Point(17, 52);
            txtRoomNo.MaxLength = 32767;
            txtRoomNo.MouseState = MaterialSkin3.MouseState.OUT;
            txtRoomNo.Name = "txtRoomNo";
            txtRoomNo.PasswordChar = '\0';
            txtRoomNo.PrefixSuffixText = null;
            txtRoomNo.ReadOnly = false;
            txtRoomNo.RightToLeft = RightToLeft.No;
            txtRoomNo.SelectedText = "";
            txtRoomNo.SelectionLength = 0;
            txtRoomNo.SelectionStart = 0;
            txtRoomNo.ShortcutsEnabled = true;
            txtRoomNo.Size = new Size(438, 48);
            txtRoomNo.TabIndex = 0;
            txtRoomNo.TabStop = false;
            txtRoomNo.TextAlign = HorizontalAlignment.Left;
            txtRoomNo.TrailingIcon = null;
            txtRoomNo.UseAccent = false;
            txtRoomNo.UseSystemPasswordChar = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 14);
            label2.Name = "label2";
            label2.Size = new Size(117, 20);
            label2.TabIndex = 0;
            label2.Text = "Room Details";
            // 
            // btnSearchRooms
            // 
            btnSearchRooms.AutoSize = false;
            btnSearchRooms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearchRooms.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnSearchRooms.Depth = 0;
            btnSearchRooms.HighEmphasis = true;
            btnSearchRooms.Icon = null;
            btnSearchRooms.Location = new Point(427, 9);
            btnSearchRooms.Margin = new Padding(4, 6, 4, 6);
            btnSearchRooms.MouseState = MaterialSkin3.MouseState.HOVER;
            btnSearchRooms.Name = "btnSearchRooms";
            btnSearchRooms.NoAccentTextColor = Color.Empty;
            btnSearchRooms.Size = new Size(92, 47);
            btnSearchRooms.TabIndex = 1;
            btnSearchRooms.Text = "Search";
            btnSearchRooms.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Contained;
            btnSearchRooms.UseAccentColor = false;
            btnSearchRooms.UseVisualStyleBackColor = true;
            btnSearchRooms.Click += btnSearchRooms_Click;
            // 
            // frmRooms
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1083, 632);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmRooms";
            Text = "frmRooms";
            Load += frmRooms_Load;
            tableLayoutPanel1.ResumeLayout(false);
            materialCard1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            materialCard2.ResumeLayout(false);
            materialCard2.PerformLayout();
            materialCard3.ResumeLayout(false);
            materialCard3.PerformLayout();
            materialCard4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private MaterialSkin3.Controls.MaterialCard materialCard1;
        private Panel panel1;
        private MaterialSkin3.Controls.MaterialTextBox2 txtSearchRoom;
        private MaterialSkin3.Controls.MaterialCard materialCard2;
        private MaterialSkin3.Controls.MaterialButton btnRoomTypes;
        private Label label1;
        private MaterialSkin3.Controls.MaterialCard materialCard3;
        private Label label2;
        private MaterialSkin3.Controls.MaterialComboBox comRoomType;
        private MaterialSkin3.Controls.MaterialTextBox2 txtRoomNo;
        private MaterialSkin3.Controls.MaterialTextBox2 txtPrice;
        private MaterialSkin3.Controls.MaterialTextBox2 txtCapacity;
        private MaterialSkin3.Controls.MaterialComboBox comAvalStatus;
        private MaterialSkin3.Controls.MaterialCard materialCard4;
        private Button btnChangeStatus;
        private Button btnSave;
        private Button btnClear;
        private FlowLayoutPanel flpRooms;
        private MaterialSkin3.Controls.MaterialButton btnSearchRooms;
    }
}