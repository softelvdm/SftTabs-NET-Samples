<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftTabs1 = New Softelvdm.SftTabsNET.SftTabs()
        Me.TabPageClass1 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPageClass2 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TabPageClass3 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TabPageClass4 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TabPageClass5 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TabPageClass6 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TabPageClass7 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TabPageClass8 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ButtonAdd = New System.Windows.Forms.Button()
        Me.ButtonClear = New System.Windows.Forms.Button()
        Me.ListView1 = New System.Windows.Forms.ListView()
        Me.ColumnEvent = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnValues = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        CType(Me.SftTabs1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SftTabs1.SuspendLayout()
        Me.TabPageClass1.SuspendLayout()
        Me.TabPageClass2.SuspendLayout()
        Me.TabPageClass3.SuspendLayout()
        Me.TabPageClass4.SuspendLayout()
        Me.TabPageClass5.SuspendLayout()
        Me.TabPageClass6.SuspendLayout()
        Me.TabPageClass7.SuspendLayout()
        Me.TabPageClass8.SuspendLayout()
        Me.SuspendLayout()
        '
        'SftTabs1
        '
        Me.SftTabs1.AllowReordering = True
        Me.SftTabs1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SftTabs1.Buttons.CloseButton = True
        Me.SftTabs1.Buttons.CloseButtonToolTip = "Close"
        Me.SftTabs1.Buttons.MinimizeButton = True
        Me.SftTabs1.Buttons.MinimizeButtonToolTip = "Minimize"
        Me.SftTabs1.Buttons.RestoreButton = True
        Me.SftTabs1.Buttons.RestoreButtonToolTip = "Restore"
        Me.SftTabs1.Contents = CType(resources.GetObject("SftTabs1.Contents"), Softelvdm.SftTabsNET.ContentsClass)
        Me.SftTabs1.Controls.Add(Me.TabPageClass1)
        Me.SftTabs1.Controls.Add(Me.TabPageClass2)
        Me.SftTabs1.Controls.Add(Me.TabPageClass3)
        Me.SftTabs1.Controls.Add(Me.TabPageClass4)
        Me.SftTabs1.Controls.Add(Me.TabPageClass5)
        Me.SftTabs1.Controls.Add(Me.TabPageClass6)
        Me.SftTabs1.Controls.Add(Me.TabPageClass7)
        Me.SftTabs1.Controls.Add(Me.TabPageClass8)
        Me.SftTabs1.ImageScaling = Softelvdm.SftTabsNET.Controls.ImageScalingEnum.Stretch
        Me.SftTabs1.Location = New System.Drawing.Point(12, 12)
        Me.SftTabs1.Name = "SftTabs1"
        Me.SftTabs1.PixelScaling = Softelvdm.SftTabsNET.Controls.PixelScalingEnum.Stretch
        Me.SftTabs1.Scrolling.BackwardToolTip = "Scroll Backward"
        Me.SftTabs1.Scrolling.Enabled = True
        Me.SftTabs1.Scrolling.ForwardToolTip = "Scroll Forward"
        Me.SftTabs1.Size = New System.Drawing.Size(760, 190)
        Me.SftTabs1.TabCloseButtonToolTip = "Close Tab"
        Me.SftTabs1.TabIndex = 0
        '
        'TabPageClass1
        '
        Me.TabPageClass1.Controls.Add(Me.Label1)
        Me.TabPageClass1.Controls.Add(Me.TextBox1)
        Me.TabPageClass1.Name = "TabPageClass1"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(15, 52)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(240, 20)
        Me.TextBox1.TabIndex = 1
        Me.TextBox1.Text = "Some text"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(400, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Click the tabs, the buttons at the end of the tab row and the keys (arrows, Home, End, Ctrl+Tab) and watch the events below." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The text box is validated when you switch tabs: clear it and try to switch to another tab."
        '
        'TabPageClass2
        '
        Me.TabPageClass2.Controls.Add(Me.Label2)
        Me.TabPageClass2.Name = "TabPageClass2"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 12)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(400, 26)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "A tab can show an image next to its text (Image property)."
        '
        'TabPageClass3
        '
        Me.TabPageClass3.Controls.Add(Me.Label3)
        Me.TabPageClass3.Name = "TabPageClass3"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 12)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(400, 26)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "This tab always shows its own close button (CloseButton property)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The TabCloseButtonClicked event removes the tab; the control does not remove it by itself."
        '
        'TabPageClass4
        '
        Me.TabPageClass4.Controls.Add(Me.Label4)
        Me.TabPageClass4.Name = "TabPageClass4"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(12, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(400, 26)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "This page cannot be reached: its tab is disabled. Clicking the tab raises the SwitchingDisabled event."
        '
        'TabPageClass5
        '
        Me.TabPageClass5.Controls.Add(Me.Label5)
        Me.TabPageClass5.Name = "TabPageClass5"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(12, 12)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(400, 26)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Drag a tab to another position (AllowReordering property)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The DragDetected event occurs when the drag starts, the TabReordered event when the tab is dropped."
        '
        'TabPageClass6
        '
        Me.TabPageClass6.Controls.Add(Me.Label6)
        Me.TabPageClass6.Name = "TabPageClass6"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 12)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(400, 26)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "The tabs scroll when they do not fit (Scrolling.Enabled property): make the window narrower," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "then use the scroll buttons or the mouse wheel over the tabs. The Scrolled event occurs."
        '
        'TabPageClass7
        '
        Me.TabPageClass7.Controls.Add(Me.Label7)
        Me.TabPageClass7.Name = "TabPageClass7"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(12, 12)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(400, 26)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "The ShowToolTip event occurs before a tooltip is shown and can change it." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "This tab gets a balloon tooltip from the event handler."
        '
        'TabPageClass8
        '
        Me.TabPageClass8.Controls.Add(Me.Label8)
        Me.TabPageClass8.Name = "TabPageClass8"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 12)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(400, 26)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "The Add Tab button adds tabs, which raises the TabAdded event."
        '
        'ButtonAdd
        '
        Me.ButtonAdd.Location = New System.Drawing.Point(12, 212)
        Me.ButtonAdd.Name = "ButtonAdd"
        Me.ButtonAdd.Size = New System.Drawing.Size(90, 23)
        Me.ButtonAdd.TabIndex = 1
        Me.ButtonAdd.Text = "&Add Tab"
        Me.ButtonAdd.UseVisualStyleBackColor = True
        '
        'ButtonClear
        '
        Me.ButtonClear.Location = New System.Drawing.Point(108, 212)
        Me.ButtonClear.Name = "ButtonClear"
        Me.ButtonClear.Size = New System.Drawing.Size(90, 23)
        Me.ButtonClear.TabIndex = 2
        Me.ButtonClear.Text = "&Clear Events"
        Me.ButtonClear.UseVisualStyleBackColor = True
        '
        'ListView1
        '
        Me.ListView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListView1.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnEvent, Me.ColumnValues})
        Me.ListView1.FullRowSelect = True
        Me.ListView1.HideSelection = False
        Me.ListView1.Location = New System.Drawing.Point(12, 244)
        Me.ListView1.MultiSelect = False
        Me.ListView1.Name = "ListView1"
        Me.ListView1.Size = New System.Drawing.Size(760, 305)
        Me.ListView1.TabIndex = 3
        Me.ListView1.UseCompatibleStateImageBehavior = False
        Me.ListView1.View = System.Windows.Forms.View.Details
        '
        'ColumnEvent
        '
        Me.ColumnEvent.Text = "Event"
        Me.ColumnEvent.Width = 170
        '
        'ColumnValues
        '
        Me.ColumnValues.Text = "Event Data"
        Me.ColumnValues.Width = 560
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 561)
        Me.Controls.Add(Me.ListView1)
        Me.Controls.Add(Me.ButtonClear)
        Me.Controls.Add(Me.ButtonAdd)
        Me.Controls.Add(Me.SftTabs1)
        Me.MinimumSize = New System.Drawing.Size(420, 400)
        Me.Name = "Form1"
        Me.Text = "SftTabs/NET 3.0 - Event Viewer"
        CType(Me.SftTabs1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SftTabs1.ResumeLayout(False)
        Me.TabPageClass1.ResumeLayout(False)
        Me.TabPageClass1.PerformLayout()
        Me.TabPageClass2.ResumeLayout(False)
        Me.TabPageClass2.PerformLayout()
        Me.TabPageClass3.ResumeLayout(False)
        Me.TabPageClass3.PerformLayout()
        Me.TabPageClass4.ResumeLayout(False)
        Me.TabPageClass4.PerformLayout()
        Me.TabPageClass5.ResumeLayout(False)
        Me.TabPageClass5.PerformLayout()
        Me.TabPageClass6.ResumeLayout(False)
        Me.TabPageClass6.PerformLayout()
        Me.TabPageClass7.ResumeLayout(False)
        Me.TabPageClass7.PerformLayout()
        Me.TabPageClass8.ResumeLayout(False)
        Me.TabPageClass8.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SftTabs1 As Softelvdm.SftTabsNET.SftTabs
    Friend WithEvents TabPageClass1 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass2 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass3 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass4 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass5 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass6 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass7 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass8 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents ButtonAdd As System.Windows.Forms.Button
    Friend WithEvents ButtonClear As System.Windows.Forms.Button
    Friend WithEvents ListView1 As System.Windows.Forms.ListView
    Friend WithEvents ColumnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents ColumnValues As System.Windows.Forms.ColumnHeader

End Class
