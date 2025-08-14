<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class Form1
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
	Public WithEvents opList As System.Windows.Forms.TextBox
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
		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(Form1))
		Me.components = New System.ComponentModel.Container()
		Me.ToolTip1 = New System.Windows.Forms.ToolTip(components)
		Me.SetParams = New System.Windows.Forms.Button
		Me.GetParams = New System.Windows.Forms.Button
		Me.DestroyTag = New System.Windows.Forms.Button
		Me.LockTagContent = New System.Windows.Forms.Button
		Me.InitTag = New System.Windows.Forms.Button
		Me.ReadTagContent = New System.Windows.Forms.Button
		Me.WriteTagContent = New System.Windows.Forms.Button
		Me.WriteTagID = New System.Windows.Forms.Button
		Me.StopReadingSingleTag = New System.Windows.Forms.Button
		Me.ReadSingleTagTimer = New System.Windows.Forms.Timer(components)
		Me.StartReadingMultiTag = New System.Windows.Forms.Button
		Me.StartReadingSingleTag = New System.Windows.Forms.Button
		Me.opList = New System.Windows.Forms.TextBox
		Me.Clear = New System.Windows.Forms.Button
		Me.ReadMultiTagTimer = New System.Windows.Forms.Timer(components)
		Me.StopReadingTag = New System.Windows.Forms.Button
		Me.ResumeReadingTag = New System.Windows.Forms.Button
		Me.ReadFirmVersion = New System.Windows.Forms.Button
		Me.Close_Renamed = New System.Windows.Forms.Button
		Me.Open = New System.Windows.Forms.Button
		Me.StopReadingMultiTag = New System.Windows.Forms.Button
		Me.SuspendLayout()
		Me.ToolTip1.Active = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
		Me.Text = "EPC Demo"
		Me.ClientSize = New System.Drawing.Size(621, 432)
		Me.Location = New System.Drawing.Point(3, 29)
		Me.Icon = CType(resources.GetObject("Form1.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.ShowInTaskbar = False
		Me.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultLocation
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackColor = System.Drawing.SystemColors.Control
		Me.ControlBox = True
		Me.Enabled = True
		Me.KeyPreview = False
		Me.Cursor = System.Windows.Forms.Cursors.Default
		Me.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HelpButton = False
		Me.WindowState = System.Windows.Forms.FormWindowState.Normal
		Me.Name = "Form1"
		Me.SetParams.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.SetParams.Text = "SetParameters"
		Me.SetParams.Size = New System.Drawing.Size(112, 25)
		Me.SetParams.Location = New System.Drawing.Point(248, 240)
		Me.SetParams.TabIndex = 18
		Me.SetParams.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.SetParams.BackColor = System.Drawing.SystemColors.Control
		Me.SetParams.CausesValidation = True
		Me.SetParams.Enabled = True
		Me.SetParams.ForeColor = System.Drawing.SystemColors.ControlText
		Me.SetParams.Cursor = System.Windows.Forms.Cursors.Default
		Me.SetParams.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.SetParams.TabStop = True
		Me.SetParams.Name = "SetParams"
		Me.GetParams.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.GetParams.Text = "GetParameters"
		Me.GetParams.Size = New System.Drawing.Size(112, 25)
		Me.GetParams.Location = New System.Drawing.Point(104, 240)
		Me.GetParams.TabIndex = 17
		Me.GetParams.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.GetParams.BackColor = System.Drawing.SystemColors.Control
		Me.GetParams.CausesValidation = True
		Me.GetParams.Enabled = True
		Me.GetParams.ForeColor = System.Drawing.SystemColors.ControlText
		Me.GetParams.Cursor = System.Windows.Forms.Cursors.Default
		Me.GetParams.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.GetParams.TabStop = True
		Me.GetParams.Name = "GetParams"
		Me.DestroyTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.DestroyTag.Text = "DestoryTag"
		Me.DestroyTag.Size = New System.Drawing.Size(136, 25)
		Me.DestroyTag.Location = New System.Drawing.Point(392, 200)
		Me.DestroyTag.TabIndex = 16
		Me.DestroyTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DestroyTag.BackColor = System.Drawing.SystemColors.Control
		Me.DestroyTag.CausesValidation = True
		Me.DestroyTag.Enabled = True
		Me.DestroyTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.DestroyTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.DestroyTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.DestroyTag.TabStop = True
		Me.DestroyTag.Name = "DestroyTag"
		Me.LockTagContent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.LockTagContent.Text = "LockTag"
		Me.LockTagContent.Size = New System.Drawing.Size(136, 25)
		Me.LockTagContent.Location = New System.Drawing.Point(232, 200)
		Me.LockTagContent.TabIndex = 15
		Me.LockTagContent.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LockTagContent.BackColor = System.Drawing.SystemColors.Control
		Me.LockTagContent.CausesValidation = True
		Me.LockTagContent.Enabled = True
		Me.LockTagContent.ForeColor = System.Drawing.SystemColors.ControlText
		Me.LockTagContent.Cursor = System.Windows.Forms.Cursors.Default
		Me.LockTagContent.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.LockTagContent.TabStop = True
		Me.LockTagContent.Name = "LockTagContent"
		Me.InitTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.InitTag.Text = "InitializeTag"
		Me.InitTag.Size = New System.Drawing.Size(136, 25)
		Me.InitTag.Location = New System.Drawing.Point(72, 200)
		Me.InitTag.TabIndex = 14
		Me.InitTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.InitTag.BackColor = System.Drawing.SystemColors.Control
		Me.InitTag.CausesValidation = True
		Me.InitTag.Enabled = True
		Me.InitTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.InitTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.InitTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.InitTag.TabStop = True
		Me.InitTag.Name = "InitTag"
		Me.ReadTagContent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.ReadTagContent.Text = "ReadTagContent"
		Me.ReadTagContent.Size = New System.Drawing.Size(136, 25)
		Me.ReadTagContent.Location = New System.Drawing.Point(392, 160)
		Me.ReadTagContent.TabIndex = 13
		Me.ReadTagContent.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.ReadTagContent.BackColor = System.Drawing.SystemColors.Control
		Me.ReadTagContent.CausesValidation = True
		Me.ReadTagContent.Enabled = True
		Me.ReadTagContent.ForeColor = System.Drawing.SystemColors.ControlText
		Me.ReadTagContent.Cursor = System.Windows.Forms.Cursors.Default
		Me.ReadTagContent.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.ReadTagContent.TabStop = True
		Me.ReadTagContent.Name = "ReadTagContent"
		Me.WriteTagContent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.WriteTagContent.Text = "WriteTagContent"
		Me.WriteTagContent.Size = New System.Drawing.Size(136, 25)
		Me.WriteTagContent.Location = New System.Drawing.Point(232, 160)
		Me.WriteTagContent.TabIndex = 12
		Me.WriteTagContent.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.WriteTagContent.BackColor = System.Drawing.SystemColors.Control
		Me.WriteTagContent.CausesValidation = True
		Me.WriteTagContent.Enabled = True
		Me.WriteTagContent.ForeColor = System.Drawing.SystemColors.ControlText
		Me.WriteTagContent.Cursor = System.Windows.Forms.Cursors.Default
		Me.WriteTagContent.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.WriteTagContent.TabStop = True
		Me.WriteTagContent.Name = "WriteTagContent"
		Me.WriteTagID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.WriteTagID.Text = "FastWriteTagID"
		Me.WriteTagID.Size = New System.Drawing.Size(136, 25)
		Me.WriteTagID.Location = New System.Drawing.Point(72, 160)
		Me.WriteTagID.TabIndex = 11
		Me.WriteTagID.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.WriteTagID.BackColor = System.Drawing.SystemColors.Control
		Me.WriteTagID.CausesValidation = True
		Me.WriteTagID.Enabled = True
		Me.WriteTagID.ForeColor = System.Drawing.SystemColors.ControlText
		Me.WriteTagID.Cursor = System.Windows.Forms.Cursors.Default
		Me.WriteTagID.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.WriteTagID.TabStop = True
		Me.WriteTagID.Name = "WriteTagID"
		Me.StopReadingSingleTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.StopReadingSingleTag.Text = "StopReadingSingleTag"
		Me.StopReadingSingleTag.Size = New System.Drawing.Size(176, 25)
		Me.StopReadingSingleTag.Location = New System.Drawing.Point(232, 80)
		Me.StopReadingSingleTag.TabIndex = 10
		Me.StopReadingSingleTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.StopReadingSingleTag.BackColor = System.Drawing.SystemColors.Control
		Me.StopReadingSingleTag.CausesValidation = True
		Me.StopReadingSingleTag.Enabled = True
		Me.StopReadingSingleTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.StopReadingSingleTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.StopReadingSingleTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.StopReadingSingleTag.TabStop = True
		Me.StopReadingSingleTag.Name = "StopReadingSingleTag"
		Me.ReadSingleTagTimer.Enabled = False
		Me.ReadSingleTagTimer.Interval = 500
		Me.StartReadingMultiTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.StartReadingMultiTag.Text = "ReadMultipleTag"
		Me.StartReadingMultiTag.Size = New System.Drawing.Size(136, 25)
		Me.StartReadingMultiTag.Location = New System.Drawing.Point(72, 120)
		Me.StartReadingMultiTag.TabIndex = 9
		Me.StartReadingMultiTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.StartReadingMultiTag.BackColor = System.Drawing.SystemColors.Control
		Me.StartReadingMultiTag.CausesValidation = True
		Me.StartReadingMultiTag.Enabled = True
		Me.StartReadingMultiTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.StartReadingMultiTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.StartReadingMultiTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.StartReadingMultiTag.TabStop = True
		Me.StartReadingMultiTag.Name = "StartReadingMultiTag"
		Me.StartReadingSingleTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.StartReadingSingleTag.Text = "ReadSingleTag"
		Me.StartReadingSingleTag.Size = New System.Drawing.Size(140, 24)
		Me.StartReadingSingleTag.Location = New System.Drawing.Point(72, 80)
		Me.StartReadingSingleTag.TabIndex = 8
		Me.StartReadingSingleTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.StartReadingSingleTag.BackColor = System.Drawing.SystemColors.Control
		Me.StartReadingSingleTag.CausesValidation = True
		Me.StartReadingSingleTag.Enabled = True
		Me.StartReadingSingleTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.StartReadingSingleTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.StartReadingSingleTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.StartReadingSingleTag.TabStop = True
		Me.StartReadingSingleTag.Name = "StartReadingSingleTag"
		Me.opList.AutoSize = False
		Me.opList.Size = New System.Drawing.Size(601, 145)
		Me.opList.Location = New System.Drawing.Point(8, 272)
		Me.opList.MultiLine = True
		Me.opList.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
		Me.opList.TabIndex = 7
		Me.opList.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.opList.AcceptsReturn = True
		Me.opList.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
		Me.opList.BackColor = System.Drawing.SystemColors.Window
		Me.opList.CausesValidation = True
		Me.opList.Enabled = True
		Me.opList.ForeColor = System.Drawing.SystemColors.WindowText
		Me.opList.HideSelection = True
		Me.opList.ReadOnly = False
		Me.opList.Maxlength = 0
		Me.opList.Cursor = System.Windows.Forms.Cursors.IBeam
		Me.opList.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.opList.TabStop = True
		Me.opList.Visible = True
		Me.opList.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
		Me.opList.Name = "opList"
		Me.Clear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.Clear.Text = "ClearRecord"
		Me.Clear.Size = New System.Drawing.Size(144, 25)
		Me.Clear.Location = New System.Drawing.Point(472, 240)
		Me.Clear.TabIndex = 6
		Me.Clear.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Clear.BackColor = System.Drawing.SystemColors.Control
		Me.Clear.CausesValidation = True
		Me.Clear.Enabled = True
		Me.Clear.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Clear.Cursor = System.Windows.Forms.Cursors.Default
		Me.Clear.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Clear.TabStop = True
		Me.Clear.Name = "Clear"
		Me.ReadMultiTagTimer.Enabled = False
		Me.ReadMultiTagTimer.Interval = 3000
		Me.StopReadingTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.StopReadingTag.Text = "StopIdentifyTag"
		Me.StopReadingTag.Size = New System.Drawing.Size(140, 24)
		Me.StopReadingTag.Location = New System.Drawing.Point(232, 40)
		Me.StopReadingTag.TabIndex = 5
		Me.StopReadingTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.StopReadingTag.BackColor = System.Drawing.SystemColors.Control
		Me.StopReadingTag.CausesValidation = True
		Me.StopReadingTag.Enabled = True
		Me.StopReadingTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.StopReadingTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.StopReadingTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.StopReadingTag.TabStop = True
		Me.StopReadingTag.Name = "StopReadingTag"
		Me.ResumeReadingTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.ResumeReadingTag.Text = "ResetReader"
		Me.ResumeReadingTag.Size = New System.Drawing.Size(140, 24)
		Me.ResumeReadingTag.Location = New System.Drawing.Point(392, 40)
		Me.ResumeReadingTag.TabIndex = 4
		Me.ResumeReadingTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.ResumeReadingTag.BackColor = System.Drawing.SystemColors.Control
		Me.ResumeReadingTag.CausesValidation = True
		Me.ResumeReadingTag.Enabled = True
		Me.ResumeReadingTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.ResumeReadingTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.ResumeReadingTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.ResumeReadingTag.TabStop = True
		Me.ResumeReadingTag.Name = "ResumeReadingTag"
		Me.ReadFirmVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.ReadFirmVersion.Text = "ReadFirmwareVersion"
		Me.ReadFirmVersion.Font = New System.Drawing.Font("System", 12!, System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(134, Byte))
		Me.ReadFirmVersion.Size = New System.Drawing.Size(164, 23)
		Me.ReadFirmVersion.Location = New System.Drawing.Point(56, 40)
		Me.ReadFirmVersion.TabIndex = 3
		Me.ReadFirmVersion.BackColor = System.Drawing.SystemColors.Control
		Me.ReadFirmVersion.CausesValidation = True
		Me.ReadFirmVersion.Enabled = True
		Me.ReadFirmVersion.ForeColor = System.Drawing.SystemColors.ControlText
		Me.ReadFirmVersion.Cursor = System.Windows.Forms.Cursors.Default
		Me.ReadFirmVersion.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.ReadFirmVersion.TabStop = True
		Me.ReadFirmVersion.Name = "ReadFirmVersion"
		Me.Close_Renamed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.Close_Renamed.Text = "CloseSerialPort"
		Me.Close_Renamed.Size = New System.Drawing.Size(142, 24)
		Me.Close_Renamed.Location = New System.Drawing.Point(280, 0)
		Me.Close_Renamed.TabIndex = 2
		Me.Close_Renamed.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Close_Renamed.BackColor = System.Drawing.SystemColors.Control
		Me.Close_Renamed.CausesValidation = True
		Me.Close_Renamed.Enabled = True
		Me.Close_Renamed.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Close_Renamed.Cursor = System.Windows.Forms.Cursors.Default
		Me.Close_Renamed.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Close_Renamed.TabStop = True
		Me.Close_Renamed.Name = "Close_Renamed"
		Me.Open.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.Open.Text = "OpenSerialPort"
		Me.Open.Size = New System.Drawing.Size(140, 24)
		Me.Open.Location = New System.Drawing.Point(112, 0)
		Me.Open.TabIndex = 1
		Me.Open.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Open.BackColor = System.Drawing.SystemColors.Control
		Me.Open.CausesValidation = True
		Me.Open.Enabled = True
		Me.Open.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Open.Cursor = System.Windows.Forms.Cursors.Default
		Me.Open.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.Open.TabStop = True
		Me.Open.Name = "Open"
		Me.StopReadingMultiTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		Me.StopReadingMultiTag.Text = "StopReadingMultipleTag"
		Me.StopReadingMultiTag.Size = New System.Drawing.Size(176, 25)
		Me.StopReadingMultiTag.Location = New System.Drawing.Point(232, 120)
		Me.StopReadingMultiTag.TabIndex = 0
		Me.StopReadingMultiTag.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.StopReadingMultiTag.BackColor = System.Drawing.SystemColors.Control
		Me.StopReadingMultiTag.CausesValidation = True
		Me.StopReadingMultiTag.Enabled = True
		Me.StopReadingMultiTag.ForeColor = System.Drawing.SystemColors.ControlText
		Me.StopReadingMultiTag.Cursor = System.Windows.Forms.Cursors.Default
		Me.StopReadingMultiTag.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.StopReadingMultiTag.TabStop = True
		Me.StopReadingMultiTag.Name = "StopReadingMultiTag"
		Me.Controls.Add(SetParams)
		Me.Controls.Add(GetParams)
		Me.Controls.Add(DestroyTag)
		Me.Controls.Add(LockTagContent)
		Me.Controls.Add(InitTag)
		Me.Controls.Add(ReadTagContent)
		Me.Controls.Add(WriteTagContent)
		Me.Controls.Add(WriteTagID)
		Me.Controls.Add(StopReadingSingleTag)
		Me.Controls.Add(StartReadingMultiTag)
		Me.Controls.Add(StartReadingSingleTag)
		Me.Controls.Add(opList)
		Me.Controls.Add(Clear)
		Me.Controls.Add(StopReadingTag)
		Me.Controls.Add(ResumeReadingTag)
		Me.Controls.Add(ReadFirmVersion)
		Me.Controls.Add(Close_Renamed)
		Me.Controls.Add(Open)
		Me.Controls.Add(StopReadingMultiTag)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub
#End Region 
End Class