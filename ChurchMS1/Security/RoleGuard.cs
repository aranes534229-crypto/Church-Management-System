using System;
using System.Linq;
using System.Windows.Forms;
using ChurchMS1.Views;

namespace ChurchMS1.Security
{
    public static class RoleGuard
    {
        public static void RequireLogin(Form current)
        {
            if (AppSession.IsSignedIn) return;

            MessageBox.Show("Please login first.", "Authentication Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var login = new LoginForm();
            login.Show();
            current.Hide();
        }

        public static bool RequireAdmin(Form current)
        {
            if (AppSession.IsAdmin) return true;

            MessageBox.Show("Access denied. Admin only.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>
        /// Applies sidebar/menu restrictions based on current role.
        /// Pass the buttons that should be admin-only.
        /// </summary>
        public static void ApplySidebarRestrictions(params Control[] adminOnlyControls)
        {
            if (!AppSession.IsStaff) return;

            foreach (var c in adminOnlyControls)
            {
                if (c == null) continue;
                c.Visible = false;
                c.Enabled = false;
            }
        }

        /// <summary>
        /// For Staff UI: when admin-only sidebar items are hidden, the remaining items
        /// should shift up so spacing stays even (no "hole" where the hidden item was).
        ///
        /// Pass the sidebar items in visual top-to-bottom order.
        /// NOTE: Do NOT include bottom-anchored controls like Logout.
        /// </summary>
        public static void ReflowSidebarForStaff(int gap, params (Control? Icon, Control? Button)[] items)
        {
            if (!AppSession.IsStaff) return;
            if (items == null || items.Length == 0) return;

            var first = items.FirstOrDefault(i => i.Button != null && i.Button.Visible);
            if (first.Button == null) return;

            int top = first.Button.Top;

            foreach (var (icon, btn) in items)
            {
                if (btn == null || !btn.Visible) continue;

                // Preserve each icon's original Y offset relative to its button.
                int iconOffsetY = 4;
                if (icon != null)
                {
                    try { iconOffsetY = icon.Top - btn.Top; }
                    catch { iconOffsetY = 4; }
                }

                btn.Top = top;
                if (icon != null) icon.Top = top + iconOffsetY;

                top += btn.Height + gap;
            }
        }
        /// <summary>
        /// Runs an action once when the form is first shown (handle created + initial layout done).
        /// Safe to call from constructors or Load events.
        /// </summary>
        public static void RunOnceOnShown(Form form, Action action)
        {
            if (form == null || action == null) return;

            void handler(object? s, EventArgs e)
            {
                form.Shown -= handler;
                action();
            }

            // If the form is already visible & has a handle, run immediately.
            if (form.IsHandleCreated && form.Visible)
            {
                action();
                return;
            }

            form.Shown += handler;
        }


    }
}
