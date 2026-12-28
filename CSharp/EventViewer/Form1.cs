using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftTabsNET;

namespace EventViewer {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
            DpiChanged += Form1_DpiChanged;
            listView1.DpiChangedAfterParent += listView1_DpiChangedAfterParent;
        }

        private string strLastEvent = "";
        private bool fLastEventDup = false;
        private int addedTabs = 0;

        // This is a small helper routine to show all properties and fields of an object
        private void DumpValues(string title, object o) {

            string s = "";

            if (strLastEvent == title) {
                if (!fLastEventDup) {
                    s = "Additional " + title + " events ... now suppressed";
                    fLastEventDup = true;
                } else
                    return;
            } else {
                strLastEvent = title;
                fLastEventDup = false;

                PropertyInfo[] api = o.GetType().GetProperties();
                foreach (PropertyInfo pi in api)
                    s += pi.Name + "=" + Describe(pi.GetValue(o, new object[] { })) + " ";
                FieldInfo[] afi = o.GetType().GetFields();
                foreach (FieldInfo fi in afi)
                    s += fi.Name + "=" + Describe(fi.GetValue(o)) + " ";
            }

            ListViewItem item = listView1.Items.Add(new ListViewItem(new string[] { title, s }));
            listView1.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        // Tabs are shown with their text instead of their class name
        private string Describe(object value) {
            TabClass tab = value as TabClass;
            if (tab != null)
                return "\"" + tab.Text + "\"";
            return value == null ? "null" : value.ToString();
        }

        private void buttonAdd_Click(object sender, EventArgs e) {
            ++addedTabs;
            TabClass tab = sftTabs1.Tabs.Add("Added " + addedTabs);
            tab.CloseButton = TabCloseButtonOptionalEnum.Always;

            // the page of the new tab is created by the control
            Label label = new Label();
            label.AutoSize = true;
            label.Location = new Point(12, 12);
            label.Text = "This tab was added by the Add Tab button. Its close button removes it.";
            tab.Page.Controls.Add(label);

            tab.Select();
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            listView1.Items.Clear();
            strLastEvent = "";
            fLastEventDup = false;
        }

        private void sftTabs1_Switching(object sender, TabSwitchingEventArgs e) {
            DumpValues("Switching", e);

            // e.Cancel = true; would keep the current tab
        }

        private void sftTabs1_SwitchingDisabled(object sender, TabEventArgs e) {
            DumpValues("SwitchingDisabled", e);
        }

        private void sftTabs1_Switched(object sender, TabSwitchedEventArgs e) {
            DumpValues("Switched", e);
        }

        private void sftTabs1_SelectedIndexChanged(object sender, EventArgs e) {
            DumpValues("SelectedIndexChanged", e);
        }

        private void sftTabs1_Scrolled(object sender, TabScrolledEventArgs e) {
            DumpValues("Scrolled", e);
        }

        private void sftTabs1_PartClicked(object sender, TabPartClickedEventArgs e) {
            DumpValues("PartClicked", e);
        }

        private void sftTabs1_TabCloseButtonClicked(object sender, TabEventArgs e) {
            DumpValues("TabCloseButtonClicked", e);

            // the control does not remove the tab, the application does
            e.Tab.Remove();
        }

        private void sftTabs1_CloseButtonClicked(object sender, EventArgs e) {
            DumpValues("CloseButtonClicked", e);

            // the control's Close button removes the selected tab in this sample
            TabClass tab = sftTabs1.SelectedTab;
            if (tab != null)
                tab.Remove();
        }

        private void sftTabs1_MinimizeButtonClicked(object sender, EventArgs e) {
            DumpValues("MinimizeButtonClicked", e);
        }

        private void sftTabs1_RestoreButtonClicked(object sender, EventArgs e) {
            DumpValues("RestoreButtonClicked", e);
        }

        private void sftTabs1_DragDetected(object sender, TabDragDetectedEventArgs e) {
            DumpValues("DragDetected", e);

            // e.Handled is left False, so the control lets the user move the tab (AllowReordering property)
        }

        private void sftTabs1_TabReordered(object sender, TabReorderedEventArgs e) {
            DumpValues("TabReordered", e);
        }

        private void sftTabs1_TabAdded(object sender, TabEventArgs e) {
            DumpValues("TabAdded", e);
        }

        private void sftTabs1_TabRemoved(object sender, TabEventArgs e) {
            DumpValues("TabRemoved", e);
        }

        private void sftTabs1_ShowToolTip(object sender, TabToolTipEventArgs e) {
            DumpValues("ShowToolTip", e);

            if (e.Area == TabHitAreaEnum.Tab && e.Tab != null && e.Tab.Text == "&Tooltips") {
                e.ToolTipIcon = ToolTipIcon.Info;
                e.ToolTipTitle = "Balloon Tooltip";
                e.ToolTipStyle = Softelvdm.SftTabsNET.Controls.ToolTipAppearanceEnum.Balloon;
                e.ToolTipText = "A simple explanatory tooltip\nfor just this tab";
            }
        }

        private void sftTabs1_Enter(object sender, EventArgs e) {
            DumpValues("Enter", e);
        }

        private void sftTabs1_Leave(object sender, EventArgs e) {
            DumpValues("Leave", e);
        }

        private void sftTabs1_KeyDown(object sender, KeyEventArgs e) {
            DumpValues("KeyDown", e);
        }

        private void sftTabs1_KeyPress(object sender, KeyPressEventArgs e) {
            DumpValues("KeyPress", e);
        }

        private void sftTabs1_KeyUp(object sender, KeyEventArgs e) {
            DumpValues("KeyUp", e);
        }

        private void sftTabs1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            DumpValues("PreviewKeyDown", e);
        }

        private void sftTabs1_MouseClick(object sender, MouseEventArgs e) {
            DumpValues("MouseClick", e);
        }

        private void sftTabs1_MouseDoubleClick(object sender, MouseEventArgs e) {
            DumpValues("MouseDoubleClick", e);
        }

        private void sftTabs1_MouseDown(object sender, MouseEventArgs e) {
            DumpValues("MouseDown", e);
        }

        private void sftTabs1_MouseEnter(object sender, EventArgs e) {
            DumpValues("MouseEnter", e);
        }

        private void sftTabs1_MouseHover(object sender, EventArgs e) {
            DumpValues("MouseHover", e);
        }

        private void sftTabs1_MouseLeave(object sender, EventArgs e) {
            DumpValues("MouseLeave", e);
        }

        private void sftTabs1_MouseMove(object sender, MouseEventArgs e) {
            // DumpValues("MouseMove", e);  // deliberately suppressed
        }

        private void sftTabs1_MouseMoveHoverTimer(object sender, EventArgs e) {
            DumpValues("MouseMoveHoverTimer", e);
        }

        private void sftTabs1_MouseMoveTimer(object sender, EventArgs e) {
            DumpValues("MouseMoveTimer", e);
        }

        private void sftTabs1_MouseUp(object sender, MouseEventArgs e) {
            DumpValues("MouseUp", e);
        }

        private void sftTabs1_MouseWheel(object sender, MouseEventArgs e) {
            DumpValues("MouseWheel", e);
        }

        // The control validates the control with the focus before the user switches to another tab
        private void textBox1_Validating(object sender, System.ComponentModel.CancelEventArgs e) {
            if (textBox1.Text.Trim() == "") {
                e.Cancel = true;
                DumpValues("textBox1 Validating (canceled, the text box is empty)", e);
            }
        }

        // Windows Forms scales neither the column widths of a ListView with the form nor the text of a TextBox on a tab page. Setting another font and
        // then the inherited one again makes the TextBox use the form's.
        private void Form1_DpiChanged(object sender, DpiChangedEventArgs e) {
            foreach (ColumnHeader column in listView1.Columns)
                column.Width = (int)Math.Round(column.Width * e.DeviceDpiNew / (float)e.DeviceDpiOld);
            BeginInvoke(new MethodInvoker(delegate {
                using (Font other = new Font(Font.FontFamily, Font.Size + 1, Font.Style, Font.Unit)) {
                    textBox1.Font = other;
                    textBox1.Font = null;
                }
            }));
        }

        // Windows Forms gives a ListView its new font without drawing it again.
        private void listView1_DpiChangedAfterParent(object sender, EventArgs e) {
            listView1.Invalidate(true);
        }

        // Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
        // for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
        // It is sent before the Load event, whose handlers can then measure texts in the scaled font.
        protected override void OnLoad(EventArgs e) {
            int dpi = (int)GetDpiForWindow(Handle);
            if (dpi != DeviceDpi) {
                float factor = dpi / (float)DeviceDpi;
                Size size = SizeFromClientSize(ClientSize);
                RECT bounds = new RECT { left = Left, top = Top, right = Left + (int)Math.Round(size.Width * factor), bottom = Top + (int)Math.Round(size.Height * factor) };
                SendMessage(Handle, WM_DPICHANGED, (IntPtr)(dpi << 16 | dpi), ref bounds);
            }
            base.OnLoad(e);
        }

        // The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
        protected override void CreateHandle() {
            Size client = ClientSize;
            SuspendLayout();
            base.CreateHandle();
            if (GetDpiForWindow(Handle) != DeviceDpi && WindowState == FormWindowState.Normal)
                Size += client - ClientSize;
            ResumeLayout();
        }

        private const int WM_DPICHANGED = 0x02E0;
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int left, top, right, bottom; }
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, ref RECT lParam);
    }
}
