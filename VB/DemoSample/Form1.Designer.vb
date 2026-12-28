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
        Me.PanelTabs = New System.Windows.Forms.Panel()
        Me.SftTabs1 = New Softelvdm.SftTabsNET.SftTabs()
        Me.TabPageClass1 = New Softelvdm.SftTabsNET.TabPageClass()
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
        Me.TabPageClass9 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TabPageClass10 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TabPageClass11 = New Softelvdm.SftTabsNET.TabPageClass()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.PanelOptions = New System.Windows.Forms.Panel()
        Me.LabelLook = New System.Windows.Forms.Label()
        Me.ComboLook = New System.Windows.Forms.ComboBox()
        Me.LabelPosition = New System.Windows.Forms.Label()
        Me.ComboPosition = New System.Windows.Forms.ComboBox()
        Me.LabelOrientation = New System.Windows.Forms.Label()
        Me.ComboOrientation = New System.Windows.Forms.ComboBox()
        Me.LabelAlignment = New System.Windows.Forms.Label()
        Me.ComboAlignment = New System.Windows.Forms.ComboBox()
        Me.LabelCloseButton = New System.Windows.Forms.Label()
        Me.ComboCloseButton = New System.Windows.Forms.ComboBox()
        Me.LabelDarkMode = New System.Windows.Forms.Label()
        Me.ComboDarkMode = New System.Windows.Forms.ComboBox()
        Me.LabelLayout = New System.Windows.Forms.Label()
        Me.ComboLayout = New System.Windows.Forms.ComboBox()
        Me.LabelRows = New System.Windows.Forms.Label()
        Me.NumericRows = New System.Windows.Forms.NumericUpDown()
        Me.CheckScrolling = New System.Windows.Forms.CheckBox()
        Me.CheckFixed = New System.Windows.Forms.CheckBox()
        Me.CheckFill = New System.Windows.Forms.CheckBox()
        Me.CheckBold = New System.Windows.Forms.CheckBox()
        Me.CheckFlyby = New System.Windows.Forms.CheckBox()
        Me.CheckImages = New System.Windows.Forms.CheckBox()
        Me.CheckReorder = New System.Windows.Forms.CheckBox()
        Me.CheckButtons = New System.Windows.Forms.CheckBox()
        Me.CheckToolTips = New System.Windows.Forms.CheckBox()
        Me.ButtonAccent = New System.Windows.Forms.Button()
        Me.ButtonAdd = New System.Windows.Forms.Button()
        Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
        Me.PanelTabs.SuspendLayout()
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
        Me.TabPageClass9.SuspendLayout()
        Me.TabPageClass10.SuspendLayout()
        Me.TabPageClass11.SuspendLayout()
        Me.PanelOptions.SuspendLayout()
        CType(Me.NumericRows, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelTabs
        '
        Me.PanelTabs.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PanelTabs.Controls.Add(Me.SftTabs1)
        Me.PanelTabs.Location = New System.Drawing.Point(12, 12)
        Me.PanelTabs.Name = "PanelTabs"
        Me.PanelTabs.Size = New System.Drawing.Size(650, 448)
        Me.PanelTabs.TabIndex = 0
        '
        'SftTabs1
        '
        Me.SftTabs1.AllowReordering = True
        Me.SftTabs1.Buttons.CloseButton = True
        Me.SftTabs1.Buttons.CloseButtonToolTip = "Close"
        Me.SftTabs1.Buttons.MinimizeButton = True
        Me.SftTabs1.Buttons.MinimizeButtonToolTip = "Minimize"
        Me.SftTabs1.Buttons.RestoreButton = True
        Me.SftTabs1.Buttons.RestoreButtonEnabled = False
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
        Me.SftTabs1.Controls.Add(Me.TabPageClass9)
        Me.SftTabs1.Controls.Add(Me.TabPageClass10)
        Me.SftTabs1.Controls.Add(Me.TabPageClass11)
        Me.SftTabs1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SftTabs1.ImageScaling = Softelvdm.SftTabsNET.Controls.ImageScalingEnum.Stretch
        Me.SftTabs1.Location = New System.Drawing.Point(0, 0)
        Me.SftTabs1.Name = "SftTabs1"
        Me.SftTabs1.PixelScaling = Softelvdm.SftTabsNET.Controls.PixelScalingEnum.Stretch
        Me.SftTabs1.Scrolling.BackwardToolTip = "Scroll Backward"
        Me.SftTabs1.Scrolling.Enabled = True
        Me.SftTabs1.Scrolling.ForwardToolTip = "Scroll Forward"
        Me.SftTabs1.Size = New System.Drawing.Size(650, 448)
        Me.SftTabs1.TabCloseButtonToolTip = "Close Tab"
        Me.SftTabs1.TabIndex = 0
        '
        'TabPageClass1
        '
        Me.TabPageClass1.Controls.Add(Me.Label1)
        Me.TabPageClass1.Name = "TabPageClass1"
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Padding = New System.Windows.Forms.Padding(12)
        Me.Label1.Size = New System.Drawing.Size(400, 200)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "This sample changes the properties of the tab control as you select the options on the right." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The tabs and their pages were created in the Visual Studio designer."
        '
        'TabPageClass2
        '
        Me.TabPageClass2.Controls.Add(Me.Label2)
        Me.TabPageClass2.Name = "TabPageClass2"
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label2.Location = New System.Drawing.Point(0, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Padding = New System.Windows.Forms.Padding(12)
        Me.Label2.Size = New System.Drawing.Size(400, 200)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "The Look property selects one of eight looks: Themed, Standard, Flat, Buttons, Underline, Document, Rounded and Pills." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The AccentColor property defines the color that marks the selected tab in the Underline, Document and Pills looks."
        '
        'TabPageClass3
        '
        Me.TabPageClass3.Controls.Add(Me.Label3)
        Me.TabPageClass3.Name = "TabPageClass3"
        '
        'Label3
        '
        Me.Label3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label3.Location = New System.Drawing.Point(0, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Padding = New System.Windows.Forms.Padding(12)
        Me.Label3.Size = New System.Drawing.Size(400, 200)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "The TabPosition property shows the tabs at the top, bottom, left or right of the pages." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The TextOrientation property defines whether the text of tabs at the left or right is vertical or horizontal. The TabAlignment property moves the tabs to the other end of the row."
        '
        'TabPageClass4
        '
        Me.TabPageClass4.Controls.Add(Me.Label4)
        Me.TabPageClass4.Name = "TabPageClass4"
        '
        'Label4
        '
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label4.Location = New System.Drawing.Point(0, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Padding = New System.Windows.Forms.Padding(12)
        Me.Label4.Size = New System.Drawing.Size(400, 200)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Tabs are shown in one or more rows (Rows and LayoutMode properties). With AutoFlow, rows are added as needed." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The Fixed property gives all tabs the same width, the FillComplete property widens the tabs to fill each row."
        '
        'TabPageClass5
        '
        Me.TabPageClass5.Controls.Add(Me.Label5)
        Me.TabPageClass5.Name = "TabPageClass5"
        '
        'Label5
        '
        Me.Label5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label5.Location = New System.Drawing.Point(0, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Padding = New System.Windows.Forms.Padding(12)
        Me.Label5.Size = New System.Drawing.Size(400, 200)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "With the Scrolling.Enabled property, the tabs are in one row and scroll when they do not fit." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Use the scroll buttons, the mouse wheel over the tabs or the keyboard."
        '
        'TabPageClass6
        '
        Me.TabPageClass6.Controls.Add(Me.Label6)
        Me.TabPageClass6.Name = "TabPageClass6"
        '
        'Label6
        '
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label6.Location = New System.Drawing.Point(0, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Padding = New System.Windows.Forms.Padding(12)
        Me.Label6.Size = New System.Drawing.Size(400, 200)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Close, Minimize and Restore buttons are shown at the end of the tab row while the tabs are in one row (Buttons property). Tabs can have their own close button (TabCloseButton property)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The control raises an event when a button is clicked. This sample removes the tab for a close button, reduces the control to its tabs for the Minimize button and brings the pages back for the Restore button."
        '
        'TabPageClass7
        '
        Me.TabPageClass7.Controls.Add(Me.Label7)
        Me.TabPageClass7.Name = "TabPageClass7"
        '
        'Label7
        '
        Me.Label7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label7.Location = New System.Drawing.Point(0, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Padding = New System.Windows.Forms.Padding(12)
        Me.Label7.Size = New System.Drawing.Size(400, 200)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "A tab shows an image next to its text (Image property, or ImageList and ImageIndex properties)."
        '
        'TabPageClass8
        '
        Me.TabPageClass8.Controls.Add(Me.Label8)
        Me.TabPageClass8.Name = "TabPageClass8"
        '
        'Label8
        '
        Me.Label8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label8.Location = New System.Drawing.Point(0, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Padding = New System.Windows.Forms.Padding(12)
        Me.Label8.Size = New System.Drawing.Size(400, 200)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Each tab and each button can have a tooltip (ToolTip property). The ShowToolTips property turns all tooltips on or off."
        '
        'TabPageClass9
        '
        Me.TabPageClass9.Controls.Add(Me.Label9)
        Me.TabPageClass9.Name = "TabPageClass9"
        '
        'Label9
        '
        Me.Label9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label9.Location = New System.Drawing.Point(0, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Padding = New System.Windows.Forms.Padding(12)
        Me.Label9.Size = New System.Drawing.Size(400, 200)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Drag a tab to move it (AllowReordering property). The page moves with its tab."
        '
        'TabPageClass10
        '
        Me.TabPageClass10.Controls.Add(Me.Label10)
        Me.TabPageClass10.Name = "TabPageClass10"
        '
        'Label10
        '
        Me.Label10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label10.Location = New System.Drawing.Point(0, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Padding = New System.Windows.Forms.Padding(12)
        Me.Label10.Size = New System.Drawing.Size(400, 200)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "This page cannot be reached while its tab is disabled (Enabled property)."
        '
        'TabPageClass11
        '
        Me.TabPageClass11.Controls.Add(Me.Label11)
        Me.TabPageClass11.Name = "TabPageClass11"
        '
        'Label11
        '
        Me.Label11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label11.Location = New System.Drawing.Point(0, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Padding = New System.Windows.Forms.Padding(12)
        Me.Label11.Size = New System.Drawing.Size(400, 200)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "The DarkMode property renders the control with dark colors. With Auto, the control follows the Windows app mode setting." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "The controls on the pages belong to the application. This sample changes the text color of the pages when the DarkModeChanged event occurs."
        '
        'PanelOptions
        '
        Me.PanelOptions.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PanelOptions.Controls.Add(Me.LabelLook)
        Me.PanelOptions.Controls.Add(Me.ComboLook)
        Me.PanelOptions.Controls.Add(Me.LabelPosition)
        Me.PanelOptions.Controls.Add(Me.ComboPosition)
        Me.PanelOptions.Controls.Add(Me.LabelOrientation)
        Me.PanelOptions.Controls.Add(Me.ComboOrientation)
        Me.PanelOptions.Controls.Add(Me.LabelAlignment)
        Me.PanelOptions.Controls.Add(Me.ComboAlignment)
        Me.PanelOptions.Controls.Add(Me.LabelCloseButton)
        Me.PanelOptions.Controls.Add(Me.ComboCloseButton)
        Me.PanelOptions.Controls.Add(Me.LabelDarkMode)
        Me.PanelOptions.Controls.Add(Me.ComboDarkMode)
        Me.PanelOptions.Controls.Add(Me.CheckScrolling)
        Me.PanelOptions.Controls.Add(Me.LabelRows)
        Me.PanelOptions.Controls.Add(Me.NumericRows)
        Me.PanelOptions.Controls.Add(Me.LabelLayout)
        Me.PanelOptions.Controls.Add(Me.ComboLayout)
        Me.PanelOptions.Controls.Add(Me.CheckFixed)
        Me.PanelOptions.Controls.Add(Me.CheckFill)
        Me.PanelOptions.Controls.Add(Me.CheckBold)
        Me.PanelOptions.Controls.Add(Me.CheckFlyby)
        Me.PanelOptions.Controls.Add(Me.CheckImages)
        Me.PanelOptions.Controls.Add(Me.CheckReorder)
        Me.PanelOptions.Controls.Add(Me.CheckButtons)
        Me.PanelOptions.Controls.Add(Me.CheckToolTips)
        Me.PanelOptions.Controls.Add(Me.ButtonAccent)
        Me.PanelOptions.Controls.Add(Me.ButtonAdd)
        Me.PanelOptions.Location = New System.Drawing.Point(674, 12)
        Me.PanelOptions.Name = "PanelOptions"
        Me.PanelOptions.Size = New System.Drawing.Size(254, 448)
        Me.PanelOptions.TabIndex = 1
        '
        'LabelLook
        '
        Me.LabelLook.AutoSize = True
        Me.LabelLook.Location = New System.Drawing.Point(0, 3)
        Me.LabelLook.Name = "LabelLook"
        Me.LabelLook.Size = New System.Drawing.Size(90, 13)
        Me.LabelLook.TabIndex = 0
        Me.LabelLook.Text = "Look:"
        '
        'ComboLook
        '
        Me.ComboLook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboLook.FormattingEnabled = True
        Me.ComboLook.Location = New System.Drawing.Point(104, 0)
        Me.ComboLook.Name = "ComboLook"
        Me.ComboLook.Size = New System.Drawing.Size(150, 21)
        Me.ComboLook.TabIndex = 1
        '
        'LabelPosition
        '
        Me.LabelPosition.AutoSize = True
        Me.LabelPosition.Location = New System.Drawing.Point(0, 30)
        Me.LabelPosition.Name = "LabelPosition"
        Me.LabelPosition.Size = New System.Drawing.Size(90, 13)
        Me.LabelPosition.TabIndex = 2
        Me.LabelPosition.Text = "Tab position:"
        '
        'ComboPosition
        '
        Me.ComboPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboPosition.FormattingEnabled = True
        Me.ComboPosition.Location = New System.Drawing.Point(104, 27)
        Me.ComboPosition.Name = "ComboPosition"
        Me.ComboPosition.Size = New System.Drawing.Size(150, 21)
        Me.ComboPosition.TabIndex = 3
        '
        'LabelOrientation
        '
        Me.LabelOrientation.AutoSize = True
        Me.LabelOrientation.Location = New System.Drawing.Point(0, 57)
        Me.LabelOrientation.Name = "LabelOrientation"
        Me.LabelOrientation.Size = New System.Drawing.Size(90, 13)
        Me.LabelOrientation.TabIndex = 4
        Me.LabelOrientation.Text = "Text orientation:"
        '
        'ComboOrientation
        '
        Me.ComboOrientation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboOrientation.FormattingEnabled = True
        Me.ComboOrientation.Location = New System.Drawing.Point(104, 54)
        Me.ComboOrientation.Name = "ComboOrientation"
        Me.ComboOrientation.Size = New System.Drawing.Size(150, 21)
        Me.ComboOrientation.TabIndex = 5
        '
        'LabelAlignment
        '
        Me.LabelAlignment.AutoSize = True
        Me.LabelAlignment.Location = New System.Drawing.Point(0, 84)
        Me.LabelAlignment.Name = "LabelAlignment"
        Me.LabelAlignment.Size = New System.Drawing.Size(90, 13)
        Me.LabelAlignment.TabIndex = 6
        Me.LabelAlignment.Text = "Tab alignment:"
        '
        'ComboAlignment
        '
        Me.ComboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboAlignment.FormattingEnabled = True
        Me.ComboAlignment.Location = New System.Drawing.Point(104, 81)
        Me.ComboAlignment.Name = "ComboAlignment"
        Me.ComboAlignment.Size = New System.Drawing.Size(150, 21)
        Me.ComboAlignment.TabIndex = 7
        '
        'LabelCloseButton
        '
        Me.LabelCloseButton.AutoSize = True
        Me.LabelCloseButton.Location = New System.Drawing.Point(0, 111)
        Me.LabelCloseButton.Name = "LabelCloseButton"
        Me.LabelCloseButton.Size = New System.Drawing.Size(90, 13)
        Me.LabelCloseButton.TabIndex = 8
        Me.LabelCloseButton.Text = "Tab close button:"
        '
        'ComboCloseButton
        '
        Me.ComboCloseButton.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboCloseButton.FormattingEnabled = True
        Me.ComboCloseButton.Location = New System.Drawing.Point(104, 108)
        Me.ComboCloseButton.Name = "ComboCloseButton"
        Me.ComboCloseButton.Size = New System.Drawing.Size(150, 21)
        Me.ComboCloseButton.TabIndex = 9
        '
        'LabelDarkMode
        '
        Me.LabelDarkMode.AutoSize = True
        Me.LabelDarkMode.Location = New System.Drawing.Point(0, 138)
        Me.LabelDarkMode.Name = "LabelDarkMode"
        Me.LabelDarkMode.Size = New System.Drawing.Size(90, 13)
        Me.LabelDarkMode.TabIndex = 10
        Me.LabelDarkMode.Text = "Dark mode:"
        '
        'ComboDarkMode
        '
        Me.ComboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboDarkMode.FormattingEnabled = True
        Me.ComboDarkMode.Location = New System.Drawing.Point(104, 135)
        Me.ComboDarkMode.Name = "ComboDarkMode"
        Me.ComboDarkMode.Size = New System.Drawing.Size(150, 21)
        Me.ComboDarkMode.TabIndex = 11
        '
        'CheckScrolling
        '
        Me.CheckScrolling.AutoSize = True
        Me.CheckScrolling.Location = New System.Drawing.Point(3, 166)
        Me.CheckScrolling.Name = "CheckScrolling"
        Me.CheckScrolling.Size = New System.Drawing.Size(120, 17)
        Me.CheckScrolling.TabIndex = 12
        Me.CheckScrolling.Text = "Scrollable tabs"
        Me.CheckScrolling.UseVisualStyleBackColor = True
        '
        'LabelRows
        '
        Me.LabelRows.AutoSize = True
        Me.LabelRows.Location = New System.Drawing.Point(0, 192)
        Me.LabelRows.Name = "LabelRows"
        Me.LabelRows.Size = New System.Drawing.Size(90, 13)
        Me.LabelRows.TabIndex = 13
        Me.LabelRows.Text = "Rows:"
        '
        'NumericRows
        '
        Me.NumericRows.Location = New System.Drawing.Point(104, 189)
        Me.NumericRows.Maximum = New Decimal(New Integer() {4, 0, 0, 0})
        Me.NumericRows.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumericRows.Name = "NumericRows"
        Me.NumericRows.Size = New System.Drawing.Size(50, 20)
        Me.NumericRows.TabIndex = 14
        Me.NumericRows.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'LabelLayout
        '
        Me.LabelLayout.AutoSize = True
        Me.LabelLayout.Location = New System.Drawing.Point(0, 219)
        Me.LabelLayout.Name = "LabelLayout"
        Me.LabelLayout.Size = New System.Drawing.Size(90, 13)
        Me.LabelLayout.TabIndex = 15
        Me.LabelLayout.Text = "Row layout:"
        '
        'ComboLayout
        '
        Me.ComboLayout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboLayout.FormattingEnabled = True
        Me.ComboLayout.Location = New System.Drawing.Point(104, 216)
        Me.ComboLayout.Name = "ComboLayout"
        Me.ComboLayout.Size = New System.Drawing.Size(150, 21)
        Me.ComboLayout.TabIndex = 16
        '
        'CheckFixed
        '
        Me.CheckFixed.AutoSize = True
        Me.CheckFixed.Location = New System.Drawing.Point(3, 247)
        Me.CheckFixed.Name = "CheckFixed"
        Me.CheckFixed.Size = New System.Drawing.Size(120, 17)
        Me.CheckFixed.TabIndex = 17
        Me.CheckFixed.Text = "Same width tabs"
        Me.CheckFixed.UseVisualStyleBackColor = True
        '
        'CheckFill
        '
        Me.CheckFill.AutoSize = True
        Me.CheckFill.Location = New System.Drawing.Point(3, 268)
        Me.CheckFill.Name = "CheckFill"
        Me.CheckFill.Size = New System.Drawing.Size(120, 17)
        Me.CheckFill.TabIndex = 18
        Me.CheckFill.Text = "Fill rows"
        Me.CheckFill.UseVisualStyleBackColor = True
        '
        'CheckBold
        '
        Me.CheckBold.AutoSize = True
        Me.CheckBold.Location = New System.Drawing.Point(3, 289)
        Me.CheckBold.Name = "CheckBold"
        Me.CheckBold.Size = New System.Drawing.Size(120, 17)
        Me.CheckBold.TabIndex = 19
        Me.CheckBold.Text = "Bold selected tab"
        Me.CheckBold.UseVisualStyleBackColor = True
        '
        'CheckFlyby
        '
        Me.CheckFlyby.AutoSize = True
        Me.CheckFlyby.Location = New System.Drawing.Point(3, 310)
        Me.CheckFlyby.Name = "CheckFlyby"
        Me.CheckFlyby.Size = New System.Drawing.Size(120, 17)
        Me.CheckFlyby.TabIndex = 20
        Me.CheckFlyby.Text = "Highlight the tab under the cursor"
        Me.CheckFlyby.UseVisualStyleBackColor = True
        '
        'CheckImages
        '
        Me.CheckImages.AutoSize = True
        Me.CheckImages.Location = New System.Drawing.Point(3, 331)
        Me.CheckImages.Name = "CheckImages"
        Me.CheckImages.Size = New System.Drawing.Size(120, 17)
        Me.CheckImages.TabIndex = 21
        Me.CheckImages.Text = "Tab images"
        Me.CheckImages.UseVisualStyleBackColor = True
        '
        'CheckReorder
        '
        Me.CheckReorder.AutoSize = True
        Me.CheckReorder.Location = New System.Drawing.Point(3, 352)
        Me.CheckReorder.Name = "CheckReorder"
        Me.CheckReorder.Size = New System.Drawing.Size(120, 17)
        Me.CheckReorder.TabIndex = 22
        Me.CheckReorder.Text = "Allow reordering (drag a tab)"
        Me.CheckReorder.UseVisualStyleBackColor = True
        '
        'CheckButtons
        '
        Me.CheckButtons.AutoSize = True
        Me.CheckButtons.Location = New System.Drawing.Point(3, 373)
        Me.CheckButtons.Name = "CheckButtons"
        Me.CheckButtons.Size = New System.Drawing.Size(120, 17)
        Me.CheckButtons.TabIndex = 23
        Me.CheckButtons.Text = "Close, Minimize and Restore buttons"
        Me.CheckButtons.UseVisualStyleBackColor = True
        '
        'CheckToolTips
        '
        Me.CheckToolTips.AutoSize = True
        Me.CheckToolTips.Location = New System.Drawing.Point(3, 394)
        Me.CheckToolTips.Name = "CheckToolTips"
        Me.CheckToolTips.Size = New System.Drawing.Size(120, 17)
        Me.CheckToolTips.TabIndex = 24
        Me.CheckToolTips.Text = "Tooltips"
        Me.CheckToolTips.UseVisualStyleBackColor = True
        '
        'ButtonAccent
        '
        Me.ButtonAccent.Location = New System.Drawing.Point(0, 426)
        Me.ButtonAccent.Name = "ButtonAccent"
        Me.ButtonAccent.Size = New System.Drawing.Size(110, 23)
        Me.ButtonAccent.TabIndex = 25
        Me.ButtonAccent.Text = "A&ccent Color..."
        Me.ButtonAccent.UseVisualStyleBackColor = True
        '
        'ButtonAdd
        '
        Me.ButtonAdd.Location = New System.Drawing.Point(116, 426)
        Me.ButtonAdd.Name = "ButtonAdd"
        Me.ButtonAdd.Size = New System.Drawing.Size(90, 23)
        Me.ButtonAdd.TabIndex = 26
        Me.ButtonAdd.Text = "&Add Tab"
        Me.ButtonAdd.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(940, 472)
        Me.Controls.Add(Me.PanelOptions)
        Me.Controls.Add(Me.PanelTabs)
        Me.MinimumSize = New System.Drawing.Size(640, 511)
        Me.Name = "Form1"
        Me.Text = "SftTabs/NET 3.0 - Demo Sample"
        Me.PanelTabs.ResumeLayout(False)
        CType(Me.SftTabs1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SftTabs1.ResumeLayout(False)
        Me.TabPageClass1.ResumeLayout(False)
        Me.TabPageClass2.ResumeLayout(False)
        Me.TabPageClass3.ResumeLayout(False)
        Me.TabPageClass4.ResumeLayout(False)
        Me.TabPageClass5.ResumeLayout(False)
        Me.TabPageClass6.ResumeLayout(False)
        Me.TabPageClass7.ResumeLayout(False)
        Me.TabPageClass8.ResumeLayout(False)
        Me.TabPageClass9.ResumeLayout(False)
        Me.TabPageClass10.ResumeLayout(False)
        Me.TabPageClass11.ResumeLayout(False)
        Me.PanelOptions.ResumeLayout(False)
        Me.PanelOptions.PerformLayout()
        CType(Me.NumericRows, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PanelTabs As System.Windows.Forms.Panel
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
    Friend WithEvents TabPageClass9 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass10 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents TabPageClass11 As Softelvdm.SftTabsNET.TabPageClass
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents PanelOptions As System.Windows.Forms.Panel
    Friend WithEvents LabelLook As System.Windows.Forms.Label
    Friend WithEvents ComboLook As System.Windows.Forms.ComboBox
    Friend WithEvents LabelPosition As System.Windows.Forms.Label
    Friend WithEvents ComboPosition As System.Windows.Forms.ComboBox
    Friend WithEvents LabelOrientation As System.Windows.Forms.Label
    Friend WithEvents ComboOrientation As System.Windows.Forms.ComboBox
    Friend WithEvents LabelAlignment As System.Windows.Forms.Label
    Friend WithEvents ComboAlignment As System.Windows.Forms.ComboBox
    Friend WithEvents LabelCloseButton As System.Windows.Forms.Label
    Friend WithEvents ComboCloseButton As System.Windows.Forms.ComboBox
    Friend WithEvents LabelDarkMode As System.Windows.Forms.Label
    Friend WithEvents ComboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents LabelLayout As System.Windows.Forms.Label
    Friend WithEvents ComboLayout As System.Windows.Forms.ComboBox
    Friend WithEvents LabelRows As System.Windows.Forms.Label
    Friend WithEvents NumericRows As System.Windows.Forms.NumericUpDown
    Friend WithEvents CheckScrolling As System.Windows.Forms.CheckBox
    Friend WithEvents CheckFixed As System.Windows.Forms.CheckBox
    Friend WithEvents CheckFill As System.Windows.Forms.CheckBox
    Friend WithEvents CheckBold As System.Windows.Forms.CheckBox
    Friend WithEvents CheckFlyby As System.Windows.Forms.CheckBox
    Friend WithEvents CheckImages As System.Windows.Forms.CheckBox
    Friend WithEvents CheckReorder As System.Windows.Forms.CheckBox
    Friend WithEvents CheckButtons As System.Windows.Forms.CheckBox
    Friend WithEvents CheckToolTips As System.Windows.Forms.CheckBox
    Friend WithEvents ButtonAccent As System.Windows.Forms.Button
    Friend WithEvents ButtonAdd As System.Windows.Forms.Button
    Friend WithEvents ColorDialog1 As System.Windows.Forms.ColorDialog

End Class
