namespace AD_CW01_Winform.Presentation.Controls
{
    partial class ucRoomTemplate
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
            cardMainBack = new MaterialSkin3.Controls.MaterialCard();
            btnShowDetails = new MaterialSkin3.Controls.MaterialButton();
            lblRoomNo = new Label();
            lblRoomType = new Label();
            lblPrice = new Label();
            lblStatus = new Label();
            cardMainBack.SuspendLayout();
            SuspendLayout();
            // 
            // cardMainBack
            // 
            cardMainBack.BackColor = Color.FromArgb(255, 255, 255);
            cardMainBack.Controls.Add(btnShowDetails);
            cardMainBack.Controls.Add(lblRoomNo);
            cardMainBack.Controls.Add(lblRoomType);
            cardMainBack.Controls.Add(lblPrice);
            cardMainBack.Controls.Add(lblStatus);
            cardMainBack.Depth = 0;
            cardMainBack.ForeColor = Color.FromArgb(222, 0, 0, 0);
            cardMainBack.Location = new Point(9, 8);
            cardMainBack.Margin = new Padding(18, 19, 18, 19);
            cardMainBack.MouseState = MaterialSkin3.MouseState.HOVER;
            cardMainBack.Name = "cardMainBack";
            cardMainBack.Padding = new Padding(6, 7, 6, 7);
            cardMainBack.Size = new Size(301, 226);
            cardMainBack.TabIndex = 0;
            // 
            // btnShowDetails
            // 
            btnShowDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnShowDetails.Density = MaterialSkin3.Controls.MaterialButton.MaterialButtonDensity.Default;
            btnShowDetails.Depth = 0;
            btnShowDetails.HighEmphasis = true;
            btnShowDetails.Icon = null;
            btnShowDetails.Location = new Point(86, 179);
            btnShowDetails.Margin = new Padding(4, 6, 4, 6);
            btnShowDetails.MouseState = MaterialSkin3.MouseState.HOVER;
            btnShowDetails.Name = "btnShowDetails";
            btnShowDetails.NoAccentTextColor = Color.Empty;
            btnShowDetails.Size = new Size(130, 36);
            btnShowDetails.TabIndex = 7;
            btnShowDetails.Text = "Show Details";
            btnShowDetails.Type = MaterialSkin3.Controls.MaterialButton.MaterialButtonType.Contained;
            btnShowDetails.UseAccentColor = false;
            btnShowDetails.UseVisualStyleBackColor = true;
            // 
            // lblRoomNo
            // 
            lblRoomNo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomNo.ForeColor = Color.FromArgb(32, 130, 185);
            lblRoomNo.Location = new Point(10, 7);
            lblRoomNo.Margin = new Padding(4, 0, 4, 0);
            lblRoomNo.Name = "lblRoomNo";
            lblRoomNo.Size = new Size(281, 38);
            lblRoomNo.TabIndex = 3;
            lblRoomNo.Text = "Room No";
            lblRoomNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRoomType
            // 
            lblRoomType.Font = new Font("Segoe UI", 12F);
            lblRoomType.ForeColor = Color.FromArgb(64, 64, 64);
            lblRoomType.Location = new Point(10, 51);
            lblRoomType.Margin = new Padding(4, 0, 4, 0);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(281, 40);
            lblRoomType.TabIndex = 4;
            lblRoomType.Text = "Room Type";
            lblRoomType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPrice
            // 
            lblPrice.Font = new Font("Segoe UI", 12F);
            lblPrice.ForeColor = Color.FromArgb(64, 64, 64);
            lblPrice.Location = new Point(109, 101);
            lblPrice.Margin = new Padding(4, 0, 4, 0);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(182, 37);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "Price";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.ForeColor = Color.FromArgb(64, 64, 64);
            lblStatus.Location = new Point(59, 138);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(232, 35);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucRoomTemplate
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cardMainBack);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ucRoomTemplate";
            Size = new Size(318, 244);
            cardMainBack.ResumeLayout(false);
            cardMainBack.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private MaterialSkin3.Controls.MaterialCard cardMainBack;
        private MaterialSkin3.Controls.MaterialButton btnShowDetails;
        private Label lblRoomNo;
        private Label lblRoomType;
        private Label lblPrice;
        private Label lblStatus;
    }
}
