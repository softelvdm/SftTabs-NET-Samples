namespace EventViewer {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.sftTabs1 = new Softelvdm.SftTabsNET.SftTabs();
            this.tabPageClass1 = new Softelvdm.SftTabsNET.TabPageClass();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPageClass2 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPageClass3 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPageClass4 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPageClass5 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label5 = new System.Windows.Forms.Label();
            this.tabPageClass6 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label6 = new System.Windows.Forms.Label();
            this.tabPageClass7 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label7 = new System.Windows.Forms.Label();
            this.tabPageClass8 = new Softelvdm.SftTabsNET.TabPageClass();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnValues = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.sftTabs1)).BeginInit();
            this.sftTabs1.SuspendLayout();
            this.tabPageClass1.SuspendLayout();
            this.tabPageClass2.SuspendLayout();
            this.tabPageClass3.SuspendLayout();
            this.tabPageClass4.SuspendLayout();
            this.tabPageClass5.SuspendLayout();
            this.tabPageClass6.SuspendLayout();
            this.tabPageClass7.SuspendLayout();
            this.tabPageClass8.SuspendLayout();
            this.SuspendLayout();
            // 
            // sftTabs1
            // 
            this.sftTabs1.AllowReordering = true;
            this.sftTabs1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.sftTabs1.Buttons.CloseButton = true;
            this.sftTabs1.Buttons.CloseButtonToolTip = "Close";
            this.sftTabs1.Buttons.MinimizeButton = true;
            this.sftTabs1.Buttons.MinimizeButtonToolTip = "Minimize";
            this.sftTabs1.Buttons.RestoreButton = true;
            this.sftTabs1.Buttons.RestoreButtonToolTip = "Restore";
            this.sftTabs1.Contents = ((Softelvdm.SftTabsNET.ContentsClass)(resources.GetObject("sftTabs1.Contents")));
            this.sftTabs1.Controls.Add(this.tabPageClass1);
            this.sftTabs1.Controls.Add(this.tabPageClass2);
            this.sftTabs1.Controls.Add(this.tabPageClass3);
            this.sftTabs1.Controls.Add(this.tabPageClass4);
            this.sftTabs1.Controls.Add(this.tabPageClass5);
            this.sftTabs1.Controls.Add(this.tabPageClass6);
            this.sftTabs1.Controls.Add(this.tabPageClass7);
            this.sftTabs1.Controls.Add(this.tabPageClass8);
            this.sftTabs1.ImageScaling = Softelvdm.SftTabsNET.Controls.ImageScalingEnum.Stretch;
            this.sftTabs1.Location = new System.Drawing.Point(12, 12);
            this.sftTabs1.Name = "sftTabs1";
            this.sftTabs1.PixelScaling = Softelvdm.SftTabsNET.Controls.PixelScalingEnum.Stretch;
            this.sftTabs1.Scrolling.BackwardToolTip = "Scroll Backward";
            this.sftTabs1.Scrolling.Enabled = true;
            this.sftTabs1.Scrolling.ForwardToolTip = "Scroll Forward";
            this.sftTabs1.Size = new System.Drawing.Size(760, 190);
            this.sftTabs1.TabCloseButtonToolTip = "Close Tab";
            this.sftTabs1.TabIndex = 0;
            this.sftTabs1.Switching += new Softelvdm.SftTabsNET.TabSwitchingEventHandler(this.sftTabs1_Switching);
            this.sftTabs1.SwitchingDisabled += new Softelvdm.SftTabsNET.TabEventHandler(this.sftTabs1_SwitchingDisabled);
            this.sftTabs1.Switched += new Softelvdm.SftTabsNET.TabSwitchedEventHandler(this.sftTabs1_Switched);
            this.sftTabs1.SelectedIndexChanged += new System.EventHandler(this.sftTabs1_SelectedIndexChanged);
            this.sftTabs1.Scrolled += new Softelvdm.SftTabsNET.TabScrolledEventHandler(this.sftTabs1_Scrolled);
            this.sftTabs1.PartClicked += new Softelvdm.SftTabsNET.TabPartClickedEventHandler(this.sftTabs1_PartClicked);
            this.sftTabs1.TabCloseButtonClicked += new Softelvdm.SftTabsNET.TabEventHandler(this.sftTabs1_TabCloseButtonClicked);
            this.sftTabs1.CloseButtonClicked += new System.EventHandler(this.sftTabs1_CloseButtonClicked);
            this.sftTabs1.MinimizeButtonClicked += new System.EventHandler(this.sftTabs1_MinimizeButtonClicked);
            this.sftTabs1.RestoreButtonClicked += new System.EventHandler(this.sftTabs1_RestoreButtonClicked);
            this.sftTabs1.DragDetected += new Softelvdm.SftTabsNET.TabDragDetectedEventHandler(this.sftTabs1_DragDetected);
            this.sftTabs1.TabReordered += new Softelvdm.SftTabsNET.TabReorderedEventHandler(this.sftTabs1_TabReordered);
            this.sftTabs1.TabAdded += new Softelvdm.SftTabsNET.TabEventHandler(this.sftTabs1_TabAdded);
            this.sftTabs1.TabRemoved += new Softelvdm.SftTabsNET.TabEventHandler(this.sftTabs1_TabRemoved);
            this.sftTabs1.ShowToolTip += new Softelvdm.SftTabsNET.TabToolTipEventHandler(this.sftTabs1_ShowToolTip);
            this.sftTabs1.Enter += new System.EventHandler(this.sftTabs1_Enter);
            this.sftTabs1.Leave += new System.EventHandler(this.sftTabs1_Leave);
            this.sftTabs1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftTabs1_KeyDown);
            this.sftTabs1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.sftTabs1_KeyPress);
            this.sftTabs1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.sftTabs1_KeyUp);
            this.sftTabs1.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.sftTabs1_PreviewKeyDown);
            this.sftTabs1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.sftTabs1_MouseClick);
            this.sftTabs1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.sftTabs1_MouseDoubleClick);
            this.sftTabs1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sftTabs1_MouseDown);
            this.sftTabs1.MouseEnter += new System.EventHandler(this.sftTabs1_MouseEnter);
            this.sftTabs1.MouseHover += new System.EventHandler(this.sftTabs1_MouseHover);
            this.sftTabs1.MouseLeave += new System.EventHandler(this.sftTabs1_MouseLeave);
            this.sftTabs1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.sftTabs1_MouseMove);
            this.sftTabs1.MouseMoveHoverTimer += new System.EventHandler(this.sftTabs1_MouseMoveHoverTimer);
            this.sftTabs1.MouseMoveTimer += new System.EventHandler(this.sftTabs1_MouseMoveTimer);
            this.sftTabs1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.sftTabs1_MouseUp);
            this.sftTabs1.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.sftTabs1_MouseWheel);
            // 
            // tabPageClass1
            // 
            this.tabPageClass1.Controls.Add(this.label1);
            this.tabPageClass1.Controls.Add(this.textBox1);
            this.tabPageClass1.Name = "tabPageClass1";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(15, 52);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(240, 20);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "Some text";
            this.textBox1.Validating += new System.ComponentModel.CancelEventHandler(this.textBox1_Validating);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Click the tabs, the buttons at the end of the tab row and the keys (arrows, Home, End, Ctrl+Tab) and watch the events below.\r\nThe text box is validated when you switch tabs: clear it and try to switch to another tab.";
            // 
            // tabPageClass2
            // 
            this.tabPageClass2.Controls.Add(this.label2);
            this.tabPageClass2.Name = "tabPageClass2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(400, 26);
            this.label2.TabIndex = 0;
            this.label2.Text = "A tab can show an image next to its text (Image property).";
            // 
            // tabPageClass3
            // 
            this.tabPageClass3.Controls.Add(this.label3);
            this.tabPageClass3.Name = "tabPageClass3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(400, 26);
            this.label3.TabIndex = 0;
            this.label3.Text = "This tab always shows its own close button (CloseButton property).\r\nThe TabCloseButtonClicked event removes the tab; the control does not remove it by itself.";
            // 
            // tabPageClass4
            // 
            this.tabPageClass4.Controls.Add(this.label4);
            this.tabPageClass4.Name = "tabPageClass4";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(400, 26);
            this.label4.TabIndex = 0;
            this.label4.Text = "This page cannot be reached: its tab is disabled. Clicking the tab raises the SwitchingDisabled event.";
            // 
            // tabPageClass5
            // 
            this.tabPageClass5.Controls.Add(this.label5);
            this.tabPageClass5.Name = "tabPageClass5";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(400, 26);
            this.label5.TabIndex = 0;
            this.label5.Text = "Drag a tab to another position (AllowReordering property).\r\nThe DragDetected event occurs when the drag starts, the TabReordered event when the tab is dropped.";
            // 
            // tabPageClass6
            // 
            this.tabPageClass6.Controls.Add(this.label6);
            this.tabPageClass6.Name = "tabPageClass6";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(400, 26);
            this.label6.TabIndex = 0;
            this.label6.Text = "The tabs scroll when they do not fit (Scrolling.Enabled property): make the window narrower,\r\nthen use the scroll buttons or the mouse wheel over the tabs. The Scrolled event occurs.";
            // 
            // tabPageClass7
            // 
            this.tabPageClass7.Controls.Add(this.label7);
            this.tabPageClass7.Name = "tabPageClass7";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(400, 26);
            this.label7.TabIndex = 0;
            this.label7.Text = "The ShowToolTip event occurs before a tooltip is shown and can change it.\r\nThis tab gets a balloon tooltip from the event handler.";
            // 
            // tabPageClass8
            // 
            this.tabPageClass8.Controls.Add(this.label8);
            this.tabPageClass8.Name = "tabPageClass8";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(400, 26);
            this.label8.TabIndex = 0;
            this.label8.Text = "The Add Tab button adds tabs, which raises the TabAdded event.";
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(12, 212);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(90, 23);
            this.buttonAdd.TabIndex = 1;
            this.buttonAdd.Text = "&Add Tab";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(108, 212);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(90, 23);
            this.buttonClear.TabIndex = 2;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
                        | System.Windows.Forms.AnchorStyles.Left) 
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnEvent,
            this.columnValues});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 244);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(760, 305);
            this.listView1.TabIndex = 3;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnEvent
            // 
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 170;
            // 
            // columnValues
            // 
            this.columnValues.Text = "Event Data";
            this.columnValues.Width = 560;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.sftTabs1);
            this.MinimumSize = new System.Drawing.Size(420, 400);
            this.Name = "Form1";
            this.Text = "SftTabs/NET 3.0 - Event Viewer";
            ((System.ComponentModel.ISupportInitialize)(this.sftTabs1)).EndInit();
            this.sftTabs1.ResumeLayout(false);
            this.tabPageClass1.ResumeLayout(false);
            this.tabPageClass1.PerformLayout();
            this.tabPageClass2.ResumeLayout(false);
            this.tabPageClass2.PerformLayout();
            this.tabPageClass3.ResumeLayout(false);
            this.tabPageClass3.PerformLayout();
            this.tabPageClass4.ResumeLayout(false);
            this.tabPageClass4.PerformLayout();
            this.tabPageClass5.ResumeLayout(false);
            this.tabPageClass5.PerformLayout();
            this.tabPageClass6.ResumeLayout(false);
            this.tabPageClass6.PerformLayout();
            this.tabPageClass7.ResumeLayout(false);
            this.tabPageClass7.PerformLayout();
            this.tabPageClass8.ResumeLayout(false);
            this.tabPageClass8.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Softelvdm.SftTabsNET.SftTabs sftTabs1;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass1;
        private System.Windows.Forms.Label label1;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass2;
        private System.Windows.Forms.Label label2;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass3;
        private System.Windows.Forms.Label label3;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass4;
        private System.Windows.Forms.Label label4;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass5;
        private System.Windows.Forms.Label label5;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass6;
        private System.Windows.Forms.Label label6;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass7;
        private System.Windows.Forms.Label label7;
        private Softelvdm.SftTabsNET.TabPageClass tabPageClass8;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnValues;
    }
}
