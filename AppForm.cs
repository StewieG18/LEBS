using System;
using System.Windows.Forms;

namespace LoginApp
{
    /// <summary>
    /// Base class for the main application pages. It remembers the current
    /// window state so every page opened afterwards (dashboard, students,
    /// staff, equipment, etc.) starts in the same state.
    /// </summary>
    public class AppForm : Form
    {
        private static FormWindowState sharedWindowState =
            FormWindowState.Normal;

        // Only the newest page is allowed to update the shared state.
        // Otherwise a hidden page raising Resize would overwrite it.
        private static AppForm stateOwner;

        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_CLOSE = 0xF060;

        public AppForm()
        {
            this.Load += AppForm_Load;
            this.Resize += AppForm_Resize;
        }

        private void AppForm_Load(object sender, EventArgs e)
        {
            stateOwner = this;
            this.WindowState = sharedWindowState;
        }

        private void AppForm_Resize(object sender, EventArgs e)
        {
            if (ReferenceEquals(stateOwner, this))
                sharedWindowState = this.WindowState;
        }

        // The X button / Alt+F4 send WM_SYSCOMMAND + SC_CLOSE. Programmatic
        // Close() (used by logout) sends WM_CLOSE, so it is not affected.
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND && m.WParam.ToInt32() == SC_CLOSE)
            {
                if (ExitHelper.ConfirmExit())
                    Application.Exit();

                return;
            }

            base.WndProc(ref m);
        }
    }

    internal static class ExitHelper
    {
        public static bool ConfirmExit()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the system?",
                "Exit System",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            return result == DialogResult.Yes;
        }
    }

    internal static class LogoutHelper
    {
        public static void Logout()
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Hide every page so no logged-in screen is left open behind
            // the login form. Hiding (instead of Close) keeps the main
            // form alive so the application message loop keeps running.
            foreach (Form form in Application.OpenForms)
            {
                if (form is AppForm)
                    form.Hide();
            }

            Form1 login = new Form1();
            login.Show();
        }
    }
}
