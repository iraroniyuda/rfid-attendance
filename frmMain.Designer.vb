<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmMain
#Region "Windows Form Designer generated code "
    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'This call is required by the Windows Form Designer.
        InitializeComponent()
    End Sub
    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public ToolTip1 As System.Windows.Forms.ToolTip
    Public WithEvents SetParams As System.Windows.Forms.Button
    Public WithEvents GetParams As System.Windows.Forms.Button
    Public WithEvents DestroyTag As System.Windows.Forms.Button
    Public WithEvents LockTagContent As System.Windows.Forms.Button
    Public WithEvents InitTag As System.Windows.Forms.Button
    Public WithEvents ReadTagContent As System.Windows.Forms.Button
    Public WithEvents WriteTagContent As System.Windows.Forms.Button
    Public WithEvents WriteTagID As System.Windows.Forms.Button
    Public WithEvents StopReadingSingleTag As System.Windows.Forms.Button
    Public WithEvents ReadSingleTagTimer As System.Windows.Forms.Timer
    Public WithEvents StartReadingMultiTag As System.Windows.Forms.Button
    Public WithEvents StartReadingSingleTag As System.Windows.Forms.Button
    Public WithEvents Clear As System.Windows.Forms.Button
    Public WithEvents ReadMultiTagTimer As System.Windows.Forms.Timer
    Public WithEvents StopReadingTag As System.Windows.Forms.Button
    Public WithEvents ResumeReadingTag As System.Windows.Forms.Button
    Public WithEvents ReadFirmVersion As System.Windows.Forms.Button
    Public WithEvents Close_Renamed As System.Windows.Forms.Button
    Public WithEvents Open As System.Windows.Forms.Button
    Public WithEvents StopReadingMultiTag As System.Windows.Forms.Button
    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.SetParams = New System.Windows.Forms.Button()
        Me.GetParams = New System.Windows.Forms.Button()
        Me.DestroyTag = New System.Windows.Forms.Button()
        Me.LockTagContent = New System.Windows.Forms.Button()
        Me.InitTag = New System.Windows.Forms.Button()
        Me.ReadTagContent = New System.Windows.Forms.Button()
        Me.WriteTagContent = New System.Windows.Forms.Button()
        Me.WriteTagID = New System.Windows.Forms.Button()
        Me.StopReadingSingleTag = New System.Windows.Forms.Button()
        Me.ReadSingleTagTimer = New System.Windows.Forms.Timer(Me.components)
        Me.StartReadingMultiTag = New System.Windows.Forms.Button()
        Me.StartReadingSingleTag = New System.Windows.Forms.Button()
        Me.Clear = New System.Windows.Forms.Button()
        Me.ReadMultiTagTimer = New System.Windows.Forms.Timer(Me.components)
        Me.StopReadingTag = New System.Windows.Forms.Button()
        Me.ResumeReadingTag = New System.Windows.Forms.Button()
        Me.ReadFirmVersion = New System.Windows.Forms.Button()
        Me.Close_Renamed = New System.Windows.Forms.Button()
        Me.Open = New System.Windows.Forms.Button()
        Me.StopReadingMultiTag = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.opList = New System.Windows.Forms.TextBox()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.txtdb = New System.Windows.Forms.TextBox()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.dataList = New System.Windows.Forms.TextBox()
        Me.statList = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnClearTag = New System.Windows.Forms.Button()
        Me.btnReset2 = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnAllData = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTag = New System.Windows.Forms.TextBox()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.logList = New System.Windows.Forms.TextBox()
        Me.btnOpen = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.IDTagAbsensi = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTime = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnAllLog = New System.Windows.Forms.Button()
        Me.btnClrLog = New System.Windows.Forms.Button()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnStop = New System.Windows.Forms.Button()
        Me.btnStart = New System.Windows.Forms.Button()
        Me.RealTimer = New System.Windows.Forms.Timer(Me.components)
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'SetParams
        '
        Me.SetParams.BackColor = System.Drawing.SystemColors.Control
        Me.SetParams.Cursor = System.Windows.Forms.Cursors.Default
        Me.SetParams.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SetParams.ForeColor = System.Drawing.SystemColors.ControlText
        Me.SetParams.Location = New System.Drawing.Point(21, 50)
        Me.SetParams.Name = "SetParams"
        Me.SetParams.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.SetParams.Size = New System.Drawing.Size(92, 25)
        Me.SetParams.TabIndex = 18
        Me.SetParams.Text = "SET"
        Me.SetParams.UseVisualStyleBackColor = False
        '
        'GetParams
        '
        Me.GetParams.BackColor = System.Drawing.SystemColors.Control
        Me.GetParams.Cursor = System.Windows.Forms.Cursors.Default
        Me.GetParams.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GetParams.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GetParams.Location = New System.Drawing.Point(21, 19)
        Me.GetParams.Name = "GetParams"
        Me.GetParams.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.GetParams.Size = New System.Drawing.Size(92, 25)
        Me.GetParams.TabIndex = 17
        Me.GetParams.Text = "GET"
        Me.GetParams.UseVisualStyleBackColor = False
        '
        'DestroyTag
        '
        Me.DestroyTag.BackColor = System.Drawing.SystemColors.Control
        Me.DestroyTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.DestroyTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DestroyTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.DestroyTag.Location = New System.Drawing.Point(234, 67)
        Me.DestroyTag.Name = "DestroyTag"
        Me.DestroyTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.DestroyTag.Size = New System.Drawing.Size(102, 25)
        Me.DestroyTag.TabIndex = 16
        Me.DestroyTag.Text = "DestoryTag"
        Me.DestroyTag.UseVisualStyleBackColor = False
        '
        'LockTagContent
        '
        Me.LockTagContent.BackColor = System.Drawing.SystemColors.Control
        Me.LockTagContent.Cursor = System.Windows.Forms.Cursors.Default
        Me.LockTagContent.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LockTagContent.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LockTagContent.Location = New System.Drawing.Point(140, 67)
        Me.LockTagContent.Name = "LockTagContent"
        Me.LockTagContent.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LockTagContent.Size = New System.Drawing.Size(88, 25)
        Me.LockTagContent.TabIndex = 15
        Me.LockTagContent.Text = "LockTag"
        Me.LockTagContent.UseVisualStyleBackColor = False
        '
        'InitTag
        '
        Me.InitTag.BackColor = System.Drawing.SystemColors.Control
        Me.InitTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.InitTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InitTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.InitTag.Location = New System.Drawing.Point(140, 36)
        Me.InitTag.Name = "InitTag"
        Me.InitTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.InitTag.Size = New System.Drawing.Size(88, 25)
        Me.InitTag.TabIndex = 14
        Me.InitTag.Text = "InitializeTag"
        Me.InitTag.UseVisualStyleBackColor = False
        '
        'ReadTagContent
        '
        Me.ReadTagContent.BackColor = System.Drawing.SystemColors.Control
        Me.ReadTagContent.Cursor = System.Windows.Forms.Cursors.Default
        Me.ReadTagContent.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReadTagContent.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ReadTagContent.Location = New System.Drawing.Point(24, 85)
        Me.ReadTagContent.Name = "ReadTagContent"
        Me.ReadTagContent.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ReadTagContent.Size = New System.Drawing.Size(106, 25)
        Me.ReadTagContent.TabIndex = 13
        Me.ReadTagContent.Text = "Read Tag Content"
        Me.ReadTagContent.UseVisualStyleBackColor = False
        '
        'WriteTagContent
        '
        Me.WriteTagContent.BackColor = System.Drawing.SystemColors.Control
        Me.WriteTagContent.Cursor = System.Windows.Forms.Cursors.Default
        Me.WriteTagContent.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WriteTagContent.ForeColor = System.Drawing.SystemColors.ControlText
        Me.WriteTagContent.Location = New System.Drawing.Point(24, 50)
        Me.WriteTagContent.Name = "WriteTagContent"
        Me.WriteTagContent.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.WriteTagContent.Size = New System.Drawing.Size(106, 25)
        Me.WriteTagContent.TabIndex = 12
        Me.WriteTagContent.Text = "Write Tag Content"
        Me.WriteTagContent.UseVisualStyleBackColor = False
        '
        'WriteTagID
        '
        Me.WriteTagID.BackColor = System.Drawing.SystemColors.Control
        Me.WriteTagID.Cursor = System.Windows.Forms.Cursors.Default
        Me.WriteTagID.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WriteTagID.ForeColor = System.Drawing.SystemColors.ControlText
        Me.WriteTagID.Location = New System.Drawing.Point(24, 19)
        Me.WriteTagID.Name = "WriteTagID"
        Me.WriteTagID.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.WriteTagID.Size = New System.Drawing.Size(106, 25)
        Me.WriteTagID.TabIndex = 11
        Me.WriteTagID.Text = "Fast Write TagID"
        Me.WriteTagID.UseVisualStyleBackColor = False
        '
        'StopReadingSingleTag
        '
        Me.StopReadingSingleTag.BackColor = System.Drawing.SystemColors.Control
        Me.StopReadingSingleTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.StopReadingSingleTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopReadingSingleTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.StopReadingSingleTag.Location = New System.Drawing.Point(25, 123)
        Me.StopReadingSingleTag.Name = "StopReadingSingleTag"
        Me.StopReadingSingleTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StopReadingSingleTag.Size = New System.Drawing.Size(138, 25)
        Me.StopReadingSingleTag.TabIndex = 10
        Me.StopReadingSingleTag.Text = "Stop Reading Single Tag"
        Me.StopReadingSingleTag.UseVisualStyleBackColor = False
        '
        'ReadSingleTagTimer
        '
        Me.ReadSingleTagTimer.Interval = 1500
        '
        'StartReadingMultiTag
        '
        Me.StartReadingMultiTag.BackColor = System.Drawing.SystemColors.Control
        Me.StartReadingMultiTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.StartReadingMultiTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StartReadingMultiTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.StartReadingMultiTag.Location = New System.Drawing.Point(185, 93)
        Me.StartReadingMultiTag.Name = "StartReadingMultiTag"
        Me.StartReadingMultiTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StartReadingMultiTag.Size = New System.Drawing.Size(152, 24)
        Me.StartReadingMultiTag.TabIndex = 9
        Me.StartReadingMultiTag.Text = "Read IDs Multiple Tag"
        Me.StartReadingMultiTag.UseVisualStyleBackColor = False
        '
        'StartReadingSingleTag
        '
        Me.StartReadingSingleTag.BackColor = System.Drawing.SystemColors.Control
        Me.StartReadingSingleTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.StartReadingSingleTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StartReadingSingleTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.StartReadingSingleTag.Location = New System.Drawing.Point(25, 93)
        Me.StartReadingSingleTag.Name = "StartReadingSingleTag"
        Me.StartReadingSingleTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StartReadingSingleTag.Size = New System.Drawing.Size(138, 24)
        Me.StartReadingSingleTag.TabIndex = 8
        Me.StartReadingSingleTag.Text = "Read ID Single Tag"
        Me.StartReadingSingleTag.UseVisualStyleBackColor = False
        '
        'Clear
        '
        Me.Clear.BackColor = System.Drawing.SystemColors.Control
        Me.Clear.Cursor = System.Windows.Forms.Cursors.Default
        Me.Clear.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Clear.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Clear.Location = New System.Drawing.Point(244, 167)
        Me.Clear.Name = "Clear"
        Me.Clear.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Clear.Size = New System.Drawing.Size(92, 25)
        Me.Clear.TabIndex = 6
        Me.Clear.Text = "Clear Record"
        Me.Clear.UseVisualStyleBackColor = False
        '
        'ReadMultiTagTimer
        '
        Me.ReadMultiTagTimer.Interval = 3000
        '
        'StopReadingTag
        '
        Me.StopReadingTag.BackColor = System.Drawing.SystemColors.Control
        Me.StopReadingTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.StopReadingTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopReadingTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.StopReadingTag.Location = New System.Drawing.Point(234, 36)
        Me.StopReadingTag.Name = "StopReadingTag"
        Me.StopReadingTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StopReadingTag.Size = New System.Drawing.Size(102, 24)
        Me.StopReadingTag.TabIndex = 5
        Me.StopReadingTag.Text = "Stop Identify Tag"
        Me.StopReadingTag.UseVisualStyleBackColor = False
        '
        'ResumeReadingTag
        '
        Me.ResumeReadingTag.BackColor = System.Drawing.SystemColors.Control
        Me.ResumeReadingTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.ResumeReadingTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ResumeReadingTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ResumeReadingTag.Location = New System.Drawing.Point(152, 167)
        Me.ResumeReadingTag.Name = "ResumeReadingTag"
        Me.ResumeReadingTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ResumeReadingTag.Size = New System.Drawing.Size(86, 25)
        Me.ResumeReadingTag.TabIndex = 4
        Me.ResumeReadingTag.Text = "Reset Reader"
        Me.ResumeReadingTag.UseVisualStyleBackColor = False
        '
        'ReadFirmVersion
        '
        Me.ReadFirmVersion.BackColor = System.Drawing.SystemColors.Control
        Me.ReadFirmVersion.Cursor = System.Windows.Forms.Cursors.Default
        Me.ReadFirmVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReadFirmVersion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ReadFirmVersion.Location = New System.Drawing.Point(102, 450)
        Me.ReadFirmVersion.Name = "ReadFirmVersion"
        Me.ReadFirmVersion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ReadFirmVersion.Size = New System.Drawing.Size(151, 24)
        Me.ReadFirmVersion.TabIndex = 3
        Me.ReadFirmVersion.Text = "Read Firmware Version"
        Me.ReadFirmVersion.UseVisualStyleBackColor = False
        '
        'Close_Renamed
        '
        Me.Close_Renamed.BackColor = System.Drawing.SystemColors.Control
        Me.Close_Renamed.Cursor = System.Windows.Forms.Cursors.Default
        Me.Close_Renamed.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Close_Renamed.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Close_Renamed.Location = New System.Drawing.Point(113, 51)
        Me.Close_Renamed.Name = "Close_Renamed"
        Me.Close_Renamed.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Close_Renamed.Size = New System.Drawing.Size(87, 24)
        Me.Close_Renamed.TabIndex = 2
        Me.Close_Renamed.Text = "Close"
        Me.Close_Renamed.UseVisualStyleBackColor = False
        '
        'Open
        '
        Me.Open.BackColor = System.Drawing.SystemColors.Control
        Me.Open.Cursor = System.Windows.Forms.Cursors.Default
        Me.Open.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Open.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Open.Location = New System.Drawing.Point(113, 19)
        Me.Open.Name = "Open"
        Me.Open.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Open.Size = New System.Drawing.Size(87, 24)
        Me.Open.TabIndex = 1
        Me.Open.Text = "Open"
        Me.Open.UseVisualStyleBackColor = False
        '
        'StopReadingMultiTag
        '
        Me.StopReadingMultiTag.BackColor = System.Drawing.SystemColors.Control
        Me.StopReadingMultiTag.Cursor = System.Windows.Forms.Cursors.Default
        Me.StopReadingMultiTag.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopReadingMultiTag.ForeColor = System.Drawing.SystemColors.ControlText
        Me.StopReadingMultiTag.Location = New System.Drawing.Point(185, 123)
        Me.StopReadingMultiTag.Name = "StopReadingMultiTag"
        Me.StopReadingMultiTag.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StopReadingMultiTag.Size = New System.Drawing.Size(152, 25)
        Me.StopReadingMultiTag.TabIndex = 0
        Me.StopReadingMultiTag.Text = "Stop Reading Multiple Tag"
        Me.StopReadingMultiTag.UseVisualStyleBackColor = False
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "30", "40", "50"})
        Me.ComboBox1.Location = New System.Drawing.Point(14, 50)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(76, 21)
        Me.ComboBox1.TabIndex = 19
        Me.ComboBox1.Text = "1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(11, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 13)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Select Port No:"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.ComboBox1)
        Me.GroupBox1.Controls.Add(Me.Open)
        Me.GroupBox1.Controls.Add(Me.Close_Renamed)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(217, 91)
        Me.GroupBox1.TabIndex = 21
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Port Setting"
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox2.Controls.Add(Me.WriteTagID)
        Me.GroupBox2.Controls.Add(Me.WriteTagContent)
        Me.GroupBox2.Controls.Add(Me.ReadTagContent)
        Me.GroupBox2.Controls.Add(Me.InitTag)
        Me.GroupBox2.Controls.Add(Me.DestroyTag)
        Me.GroupBox2.Controls.Add(Me.StopReadingTag)
        Me.GroupBox2.Controls.Add(Me.LockTagContent)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 103)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(348, 126)
        Me.GroupBox2.TabIndex = 22
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Tag Control"
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox3.Controls.Add(Me.GetParams)
        Me.GroupBox3.Controls.Add(Me.SetParams)
        Me.GroupBox3.Location = New System.Drawing.Point(229, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(125, 91)
        Me.GroupBox3.TabIndex = 23
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Parameters"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Location = New System.Drawing.Point(12, 12)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(368, 516)
        Me.TabControl1.TabIndex = 24
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.GroupBox4)
        Me.TabPage2.Controls.Add(Me.ReadFirmVersion)
        Me.TabPage2.Controls.Add(Me.GroupBox1)
        Me.TabPage2.Controls.Add(Me.GroupBox3)
        Me.TabPage2.Controls.Add(Me.GroupBox2)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(360, 490)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Setting"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox4.Controls.Add(Me.opList)
        Me.GroupBox4.Controls.Add(Me.Clear)
        Me.GroupBox4.Controls.Add(Me.ResumeReadingTag)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 235)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(348, 200)
        Me.GroupBox4.TabIndex = 25
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Status Record"
        '
        'opList
        '
        Me.opList.AcceptsReturn = True
        Me.opList.BackColor = System.Drawing.SystemColors.Window
        Me.opList.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.opList.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opList.ForeColor = System.Drawing.SystemColors.WindowText
        Me.opList.Location = New System.Drawing.Point(11, 19)
        Me.opList.MaxLength = 0
        Me.opList.Multiline = True
        Me.opList.Name = "opList"
        Me.opList.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.opList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.opList.Size = New System.Drawing.Size(325, 142)
        Me.opList.TabIndex = 7
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupBox6)
        Me.TabPage1.Controls.Add(Me.Button2)
        Me.TabPage1.Controls.Add(Me.dataList)
        Me.TabPage1.Controls.Add(Me.statList)
        Me.TabPage1.Controls.Add(Me.Button1)
        Me.TabPage1.Controls.Add(Me.btnClearTag)
        Me.TabPage1.Controls.Add(Me.btnReset2)
        Me.TabPage1.Controls.Add(Me.Label5)
        Me.TabPage1.Controls.Add(Me.btnAllData)
        Me.TabPage1.Controls.Add(Me.btnNew)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.btnClear)
        Me.TabPage1.Controls.Add(Me.StopReadingMultiTag)
        Me.TabPage1.Controls.Add(Me.StartReadingMultiTag)
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.txtTag)
        Me.TabPage1.Controls.Add(Me.StartReadingSingleTag)
        Me.TabPage1.Controls.Add(Me.StopReadingSingleTag)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(360, 490)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Read Tag Data"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.txtdb)
        Me.GroupBox6.Controls.Add(Me.Button4)
        Me.GroupBox6.Controls.Add(Me.Button3)
        Me.GroupBox6.Location = New System.Drawing.Point(13, 6)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(341, 81)
        Me.GroupBox6.TabIndex = 28
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Database"
        '
        'txtdb
        '
        Me.txtdb.Location = New System.Drawing.Point(6, 19)
        Me.txtdb.Name = "txtdb"
        Me.txtdb.Size = New System.Drawing.Size(204, 20)
        Me.txtdb.TabIndex = 29
        Me.txtdb.Text = "H:\CD RFID\CD ACM812A & ACM801A Demo Software & SDK\EPCSDK_and_SampleCode\Sample_" & _
    "UseEPCSDKVB\VB.NET\db_RFID.mdb"
        '
        'Button4
        '
        Me.Button4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.Location = New System.Drawing.Point(216, 16)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(119, 23)
        Me.Button4.TabIndex = 28
        Me.Button4.Text = "Browse Database"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.Location = New System.Drawing.Point(85, 45)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(180, 28)
        Me.Button3.TabIndex = 27
        Me.Button3.Text = "Check Database Connection"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(180, 182)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(76, 23)
        Me.Button2.TabIndex = 26
        Me.Button2.Text = "Read Data"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'dataList
        '
        Me.dataList.Location = New System.Drawing.Point(13, 279)
        Me.dataList.Multiline = True
        Me.dataList.Name = "dataList"
        Me.dataList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dataList.Size = New System.Drawing.Size(341, 179)
        Me.dataList.TabIndex = 25
        '
        'statList
        '
        Me.statList.Location = New System.Drawing.Point(74, 211)
        Me.statList.Name = "statList"
        Me.statList.Size = New System.Drawing.Size(263, 20)
        Me.statList.TabIndex = 24
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(262, 237)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 23
        Me.Button1.Text = "Clear status"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'btnClearTag
        '
        Me.btnClearTag.Location = New System.Drawing.Point(262, 182)
        Me.btnClearTag.Name = "btnClearTag"
        Me.btnClearTag.Size = New System.Drawing.Size(75, 24)
        Me.btnClearTag.TabIndex = 22
        Me.btnClearTag.Text = "Clear Field"
        Me.btnClearTag.UseVisualStyleBackColor = True
        '
        'btnReset2
        '
        Me.btnReset2.Location = New System.Drawing.Point(25, 237)
        Me.btnReset2.Name = "btnReset2"
        Me.btnReset2.Size = New System.Drawing.Size(138, 23)
        Me.btnReset2.TabIndex = 21
        Me.btnReset2.Text = "Reset Reader"
        Me.btnReset2.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(28, 221)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 13)
        Me.Label5.TabIndex = 19
        Me.Label5.Text = "Status :"
        '
        'btnAllData
        '
        Me.btnAllData.Location = New System.Drawing.Point(265, 461)
        Me.btnAllData.Name = "btnAllData"
        Me.btnAllData.Size = New System.Drawing.Size(89, 23)
        Me.btnAllData.TabIndex = 18
        Me.btnAllData.Text = "View All Data"
        Me.btnAllData.UseVisualStyleBackColor = True
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(25, 181)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(138, 24)
        Me.btnNew.TabIndex = 17
        Me.btnNew.Text = "Create New Tag Data"
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(10, 263)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Tag Data:"
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(13, 461)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 15
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(22, 157)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Tag ID : "
        '
        'txtTag
        '
        Me.txtTag.Location = New System.Drawing.Point(74, 154)
        Me.txtTag.Name = "txtTag"
        Me.txtTag.Size = New System.Drawing.Size(263, 20)
        Me.txtTag.TabIndex = 12
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.logList)
        Me.TabPage3.Controls.Add(Me.btnOpen)
        Me.TabPage3.Controls.Add(Me.Button5)
        Me.TabPage3.Controls.Add(Me.IDTagAbsensi)
        Me.TabPage3.Controls.Add(Me.Label8)
        Me.TabPage3.Controls.Add(Me.Panel1)
        Me.TabPage3.Controls.Add(Me.Label7)
        Me.TabPage3.Controls.Add(Me.btnAllLog)
        Me.TabPage3.Controls.Add(Me.btnClrLog)
        Me.TabPage3.Controls.Add(Me.GroupBox5)
        Me.TabPage3.Controls.Add(Me.btnStop)
        Me.TabPage3.Controls.Add(Me.btnStart)
        Me.TabPage3.Location = New System.Drawing.Point(4, 22)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(360, 490)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Absensi"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'logList
        '
        Me.logList.Location = New System.Drawing.Point(9, 240)
        Me.logList.Multiline = True
        Me.logList.Name = "logList"
        Me.logList.Size = New System.Drawing.Size(334, 215)
        Me.logList.TabIndex = 15
        '
        'btnOpen
        '
        Me.btnOpen.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOpen.Location = New System.Drawing.Point(22, 180)
        Me.btnOpen.Name = "btnOpen"
        Me.btnOpen.Size = New System.Drawing.Size(95, 32)
        Me.btnOpen.TabIndex = 14
        Me.btnOpen.Text = "Buka Absensi"
        Me.btnOpen.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.Button5.Location = New System.Drawing.Point(268, 185)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 13
        Me.Button5.Text = "Clear Log"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'IDTagAbsensi
        '
        Me.IDTagAbsensi.Location = New System.Drawing.Point(22, 154)
        Me.IDTagAbsensi.Name = "IDTagAbsensi"
        Me.IDTagAbsensi.Size = New System.Drawing.Size(321, 20)
        Me.IDTagAbsensi.TabIndex = 12
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(6, 224)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(94, 13)
        Me.Label8.TabIndex = 11
        Me.Label8.Text = "Log Data Absensi:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.lblTime)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(3, 6)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(351, 44)
        Me.Panel1.TabIndex = 9
        '
        'lblTime
        '
        Me.lblTime.AutoSize = True
        Me.lblTime.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTime.Location = New System.Drawing.Point(59, 14)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(180, 15)
        Me.lblTime.TabIndex = 7
        Me.lblTime.Text = "12:00:00   Sen, 01/01/2015"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(14, 14)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 15)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "TIME :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(6, 138)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 13)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "ID Tag List :"
        '
        'btnAllLog
        '
        Me.btnAllLog.Location = New System.Drawing.Point(268, 461)
        Me.btnAllLog.Name = "btnAllLog"
        Me.btnAllLog.Size = New System.Drawing.Size(75, 23)
        Me.btnAllLog.TabIndex = 5
        Me.btnAllLog.Text = "View All Log"
        Me.btnAllLog.UseVisualStyleBackColor = True
        '
        'btnClrLog
        '
        Me.btnClrLog.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.btnClrLog.Location = New System.Drawing.Point(22, 461)
        Me.btnClrLog.Name = "btnClrLog"
        Me.btnClrLog.Size = New System.Drawing.Size(75, 23)
        Me.btnClrLog.TabIndex = 4
        Me.btnClrLog.Text = "Clear Log"
        Me.btnClrLog.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.lblStatus)
        Me.GroupBox5.Location = New System.Drawing.Point(143, 56)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(200, 64)
        Me.GroupBox5.TabIndex = 2
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Status"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Arial Rounded MT Bold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(45, 25)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(77, 22)
        Me.lblStatus.TabIndex = 0
        Me.lblStatus.Text = "READY"
        '
        'btnStop
        '
        Me.btnStop.Location = New System.Drawing.Point(22, 95)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(95, 29)
        Me.btnStop.TabIndex = 1
        Me.btnStop.Text = "STOP"
        Me.btnStop.UseVisualStyleBackColor = True
        '
        'btnStart
        '
        Me.btnStart.Location = New System.Drawing.Point(22, 60)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(95, 29)
        Me.btnStart.TabIndex = 0
        Me.btnStart.Text = "START"
        Me.btnStart.UseVisualStyleBackColor = True
        '
        'RealTimer
        '
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(142, 531)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(247, 13)
        Me.Label6.TabIndex = 25
        Me.Label6.Text = "Copyright © 2015 Lab. eSPe Fisika Unpad"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(391, 550)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.TabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(3, 29)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMain"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ShowInTaskbar = False
        Me.Text = "RFID Reader Interface"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.TabPage3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtTag As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnNew As System.Windows.Forms.Button
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents btnStop As System.Windows.Forms.Button
    Friend WithEvents btnStart As System.Windows.Forms.Button
    Friend WithEvents btnClrLog As System.Windows.Forms.Button
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnAllData As System.Windows.Forms.Button
    Friend WithEvents btnAllLog As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnReset2 As System.Windows.Forms.Button
    Friend WithEvents btnClearTag As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Public WithEvents opList As System.Windows.Forms.TextBox
    Friend WithEvents statList As System.Windows.Forms.TextBox
    Friend WithEvents dataList As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents txtdb As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents lblTime As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents RealTimer As System.Windows.Forms.Timer
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents IDTagAbsensi As System.Windows.Forms.TextBox
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents btnOpen As System.Windows.Forms.Button
    Friend WithEvents logList As System.Windows.Forms.TextBox
#End Region
End Class