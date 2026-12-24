using AD_CW01_Winform.Presentation.Forms.Authentication;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AD_CW01_Winform.Presentation.Forms.Admin
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
        }

        #region Menu Animation
        private bool isMenuExpanded = true;
        private const int ExpandedWidth = 210;
        private const int CollapsedWidth = 63;
        private const int AnimationStep = 10;

        private void menuTimer_Tick(object sender, EventArgs e)
        {
            if (isMenuExpanded)
            {
                if (sidebarPanel.Width < ExpandedWidth)
                {
                    sidebarPanel.Width += AnimationStep;
                }
                else
                {
                    isMenuExpanded = false;
                    menuTimer.Stop();
                }
            }
            else
            {
                if (sidebarPanel.Width > CollapsedWidth)
                {
                    sidebarPanel.Width -= AnimationStep;
                }
                else
                {
                    isMenuExpanded = true;
                    menuTimer.Stop();
                }
            }
        }
        #endregion

        #region Tab Items with close button
        private void OpenFormInTab(string title, Form childForm)
        {
            // Check is this feature is already open.
            foreach (TabPage page in mainTabControl.TabPages)
            {
                if (page.Name == title)
                {
                    mainTabControl.SelectedTab = page;
                    childForm.Dispose();
                    return;
                }
            }

            // Create a new tab.
            TabPage tabPage = new TabPage(title)
            {
                Name = title,
                Padding = new Padding(0)
            };

            // Convert the form into an embedded child.
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            tabPage.Controls.Add(childForm);

            mainTabControl.TabPages.Add(tabPage);
            mainTabControl.SelectedTab = tabPage;

            childForm.Show();
        }

        private void mainTabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage page = mainTabControl.TabPages[e.Index];

            Rectangle tabBounds = mainTabControl.GetTabRect(e.Index);

            bool isSelected = mainTabControl.SelectedIndex == e.Index;

            Color backgroundColor = isSelected ? Color.White : Color.FromArgb(235, 239, 244);

            using SolidBrush backgroundBrush = new(backgroundColor);

            e.Graphics.FillRectangle(backgroundBrush, tabBounds);


            // Draw tab title
            Rectangle textBounds = new(
                tabBounds.X + 10,
                tabBounds.Y,
                tabBounds.Width - 42,
                tabBounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                mainTabControl.Font,
                textBounds,
                Color.FromArgb(40, 40, 40),
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix);

            // Draw close button
            Rectangle closeRect = GetCloseButtonRectangle(tabBounds);

            using Font closeFont = new("Arial", 14, FontStyle.Regular);

            TextRenderer.DrawText(
                e.Graphics,
                "×",
                closeFont,
                closeRect,
                Color.FromArgb(255, 0, 0),
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);
        }

        private Rectangle GetCloseButtonRectangle(Rectangle tabBounds)
        {
            return new Rectangle(tabBounds.Right - 27, tabBounds.Top + 2, 20, 25);
        }

        private void mainTabControl_MouseDown(object sender, MouseEventArgs e)
        {
            for (int i = 0; i < mainTabControl.TabPages.Count; i++)
            {
                Rectangle tabBounds = mainTabControl.GetTabRect(i);

                Rectangle closeRect = GetCloseButtonRectangle(tabBounds);

                if (closeRect.Contains(e.Location))
                {
                    CloseTab(i);
                    return;
                }
            }
        }

        private void CloseTab(int index)
        {
            if (index < 0 || index >= mainTabControl.TabPages.Count)
                return;

            TabPage page = mainTabControl.TabPages[index];

            Form? childForm = page.Controls.OfType<Form>().FirstOrDefault();

            if (childForm != null)
            {
                childForm.Close();
                childForm.Dispose();
            }

            mainTabControl.TabPages.Remove(page);
            page.Dispose();
        }

        #endregion

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void frmAdminDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void sidebarPanel_DoubleClick(object sender, EventArgs e)
        {
            menuTimer.Start();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            OpenFormInTab("Rooms", new frmRooms());
        }
    }
}
