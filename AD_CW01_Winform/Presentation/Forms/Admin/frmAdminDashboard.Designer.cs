namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    partial class frmAdminDashboard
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
            components = new System.ComponentModel.Container();
            sidebarPanel = new Panel();
            btnReports = new MaterialSkin3.Controls.MaterialButton();
            btnReservations = new MaterialSkin3.Controls.MaterialButton();
            btnPayments = new MaterialSkin3.Controls.MaterialButton();
            btnCustomers = new MaterialSkin3.Controls.MaterialButton();
            btnRooms = new MaterialSkin3.Controls.MaterialButton();
            btnDashboard = new MaterialSkin3.Controls.MaterialButton();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            contentPanel = new Panel();
            mainTabControl = new TabControl();
            topPanel = new Panel();
            pictureBox2 = new PictureBox();
            lblUser = new Label();
            btnLogout = new MaterialSkin3.Controls.MaterialButton();
            menuTimer = new System.Windows.Forms.Timer(components);
            sidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            contentPanel.SuspendLayout();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(255, 243, 217);
            sidebarPanel.Controls.Add(btnReports);
            sidebarPanel.Controls.Add(btnReservations);
            sidebarPanel.Controls.Add(btnPayments);
            sidebarPanel.Controls.Add(btnCustomers);
            sidebarPanel.Controls.Add(btnRooms);
            sidebarPanel.Controls.Add(btnDashboard);
            sidebarPanel.Controls.Add(label2);
            sidebarPanel.Controls.Add(label1);
            sidebarPanel.Controls.Add(pictureBox1);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(210, 611);
            sidebarPanel.TabIndex = 0;
            sidebarPanel.DoubleClick += sidebarPanel_DoubleClick;
            // 
            // btnReports
            // 
            btnReports.AutoSize = false;
            btnReports.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReports.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnReports.Depth = 0;
            btnReports.HighEmphasis = true;
            btnReports.Icon = Properties.Resources.report;
            btnReports.Location = new Point(5, 340);
            btnReports.Margin = new Padding(4, 6, 4, 6);
            btnReports.MouseState = MaterialSkin3.MouseState.HOVER;
            btnReports.Name = "btnReports";
            btnReports.NoAccentTextColor = Color.Empty;
            btnReports.Size = new Size(199, 36);
            btnReports.TabIndex = 2;
            btnReports.Text = "Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnReports.UseAccentColor = false;
            btnReports.UseCompatibleTextRendering = true;
            btnReports.UseVisualStyleBackColor = true;
            // 
            // btnReservations
            // 
            btnReservations.AutoSize = false;
            btnReservations.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReservations.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnReservations.Depth = 0;
            btnReservations.HighEmphasis = true;
            btnReservations.Icon = Properties.Resources.reservations;
            btnReservations.Location = new Point(5, 244);
            btnReservations.Margin = new Padding(4, 6, 4, 6);
            btnReservations.MouseState = MaterialSkin3.MouseState.HOVER;
            btnReservations.Name = "btnReservations";
            btnReservations.NoAccentTextColor = Color.Empty;
            btnReservations.Size = new Size(199, 36);
            btnReservations.TabIndex = 2;
            btnReservations.Text = "Reservations";
            btnReservations.TextAlign = ContentAlignment.MiddleLeft;
            btnReservations.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnReservations.UseAccentColor = false;
            btnReservations.UseCompatibleTextRendering = true;
            btnReservations.UseVisualStyleBackColor = true;
            // 
            // btnPayments
            // 
            btnPayments.AutoSize = false;
            btnPayments.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPayments.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnPayments.Depth = 0;
            btnPayments.HighEmphasis = true;
            btnPayments.Icon = Properties.Resources.payments;
            btnPayments.Location = new Point(5, 292);
            btnPayments.Margin = new Padding(4, 6, 4, 6);
            btnPayments.MouseState = MaterialSkin3.MouseState.HOVER;
            btnPayments.Name = "btnPayments";
            btnPayments.NoAccentTextColor = Color.Empty;
            btnPayments.Size = new Size(199, 36);
            btnPayments.TabIndex = 2;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnPayments.UseAccentColor = false;
            btnPayments.UseCompatibleTextRendering = true;
            btnPayments.UseVisualStyleBackColor = true;
            // 
            // btnCustomers
            // 
            btnCustomers.AutoSize = false;
            btnCustomers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCustomers.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnCustomers.Depth = 0;
            btnCustomers.HighEmphasis = true;
            btnCustomers.Icon = Properties.Resources.customers;
            btnCustomers.Location = new Point(5, 196);
            btnCustomers.Margin = new Padding(4, 6, 4, 6);
            btnCustomers.MouseState = MaterialSkin3.MouseState.HOVER;
            btnCustomers.Name = "btnCustomers";
            btnCustomers.NoAccentTextColor = Color.Empty;
            btnCustomers.Size = new Size(199, 36);
            btnCustomers.TabIndex = 2;
            btnCustomers.Text = "Customers";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnCustomers.UseAccentColor = false;
            btnCustomers.UseCompatibleTextRendering = true;
            btnCustomers.UseVisualStyleBackColor = true;
            // 
            // btnRooms
            // 
            btnRooms.AutoSize = false;
            btnRooms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRooms.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnRooms.Depth = 0;
            btnRooms.HighEmphasis = true;
            btnRooms.Icon = Properties.Resources.rooms;
            btnRooms.Location = new Point(6, 148);
            btnRooms.Margin = new Padding(4, 6, 4, 6);
            btnRooms.MouseState = MaterialSkin3.MouseState.HOVER;
            btnRooms.Name = "btnRooms";
            btnRooms.NoAccentTextColor = Color.Empty;
            btnRooms.Size = new Size(199, 36);
            btnRooms.TabIndex = 2;
            btnRooms.Text = "Rooms";
            btnRooms.TextAlign = ContentAlignment.MiddleLeft;
            btnRooms.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnRooms.UseAccentColor = false;
            btnRooms.UseCompatibleTextRendering = true;
            btnRooms.UseVisualStyleBackColor = true;
            btnRooms.Click += btnRooms_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.AutoSize = false;
            btnDashboard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDashboard.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnDashboard.Depth = 0;
            btnDashboard.HighEmphasis = true;
            btnDashboard.Icon = Properties.Resources.dashboard;
            btnDashboard.Location = new Point(6, 100);
            btnDashboard.Margin = new Padding(4, 6, 4, 6);
            btnDashboard.MouseState = MaterialSkin3.MouseState.HOVER;
            btnDashboard.Name = "btnDashboard";
            btnDashboard.NoAccentTextColor = Color.Empty;
            btnDashboard.Size = new Size(199, 36);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnDashboard.UseAccentColor = false;
            btnDashboard.UseCompatibleTextRendering = true;
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft Uighur", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(81, 33);
            label2.Name = "label2";
            label2.Size = new Size(123, 27);
            label2.TabIndex = 1;
            label2.Text = "Reservation System";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Handwriting", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(37, 85, 121);
            label1.Location = new Point(79, 9);
            label1.Name = "label1";
            label1.Size = new Size(128, 24);
            label1.TabIndex = 0;
            label1.Text = "SmartStay";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(60, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(contentPanel);
            panel2.Controls.Add(topPanel);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(210, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(874, 611);
            panel2.TabIndex = 1;
            // 
            // contentPanel
            // 
            contentPanel.Controls.Add(mainTabControl);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 33);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(874, 578);
            contentPanel.TabIndex = 1;
            // 
            // mainTabControl
            // 
            mainTabControl.Dock = DockStyle.Fill;
            mainTabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            mainTabControl.ItemSize = new Size(150, 25);
            mainTabControl.Location = new Point(0, 0);
            mainTabControl.Name = "mainTabControl";
            mainTabControl.SelectedIndex = 0;
            mainTabControl.Size = new Size(874, 578);
            mainTabControl.SizeMode = TabSizeMode.Fixed;
            mainTabControl.TabIndex = 0;
            mainTabControl.DrawItem += mainTabControl_DrawItem;
            mainTabControl.MouseDown += mainTabControl_MouseDown;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(255, 243, 217);
            topPanel.Controls.Add(pictureBox2);
            topPanel.Controls.Add(lblUser);
            topPanel.Controls.Add(btnLogout);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(874, 33);
            topPanel.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Right;
            pictureBox2.Image = Properties.Resources.user;
            pictureBox2.Location = new Point(603, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(29, 33);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // lblUser
            // 
            lblUser.Dock = DockStyle.Right;
            lblUser.Location = new Point(632, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(130, 33);
            lblUser.TabIndex = 1;
            lblUser.Text = "System User";
            lblUser.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogout
            // 
            btnLogout.AutoSize = false;
            btnLogout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogout.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnLogout.Depth = 0;
            btnLogout.Dock = DockStyle.Right;
            btnLogout.HighEmphasis = true;
            btnLogout.Icon = Properties.Resources.sign_out;
            btnLogout.Location = new Point(762, 0);
            btnLogout.Margin = new Padding(4, 6, 4, 6);
            btnLogout.MouseState = MaterialSkin3.MouseState.HOVER;
            btnLogout.Name = "btnLogout";
            btnLogout.NoAccentTextColor = Color.Empty;
            btnLogout.Size = new Size(112, 33);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Text;
            btnLogout.UseAccentColor = false;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // menuTimer
            // 
            menuTimer.Interval = 10;
            menuTimer.Tick += menuTimer_Tick;
            // 
            // frmAdminDashboard
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1084, 611);
            Controls.Add(panel2);
            Controls.Add(sidebarPanel);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmAdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Management System";
            WindowState = FormWindowState.Maximized;
            FormClosing += frmAdminDashboard_FormClosing;
            sidebarPanel.ResumeLayout(false);
            sidebarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel sidebarPanel;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel contentPanel;
        private Panel topPanel;
        private Label label2;
        private MaterialSkin3.Controls.MaterialButton btnReports;
        private MaterialSkin3.Controls.MaterialButton btnReservations;
        private MaterialSkin3.Controls.MaterialButton btnPayments;
        private MaterialSkin3.Controls.MaterialButton btnCustomers;
        private MaterialSkin3.Controls.MaterialButton btnRooms;
        private MaterialSkin3.Controls.MaterialButton btnDashboard;
        private Label lblUser;
        private MaterialSkin3.Controls.MaterialButton btnLogout;
        private PictureBox pictureBox2;
        private System.Windows.Forms.Timer menuTimer;
        private TabControl mainTabControl;
    }
}