Option Strict Off
Option Explicit On
Friend Class Form1
	Inherits System.Windows.Forms.Form
	Private Declare Function OpenComm Lib "EPCSDK.DLL" (ByVal portNo As Integer) As Integer
	Private Declare Sub CloseComm Lib "EPCSDK.DLL" (ByVal hCom As Integer)
	
	Private Declare Function ReadFirmwareVersion Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByRef mainVersion As Integer, ByRef subVersion As Integer) As Integer
	
	Private Declare Function StopReading Lib "EPCSDK.DLL" (ByVal hCom As Integer) As Integer
	Private Declare Function ResumeReading Lib "EPCSDK.DLL" (ByVal hCom As Integer) As Integer
	
	Private Declare Function IdentifyUploadedSingleTag Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByRef tagID As Byte, ByRef devNo As Byte, ByRef antennaNo As Byte) As Integer
	Private Declare Function IdentifyUploadedMultiTags Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByRef tagNum As Integer, ByRef tagIDs As Byte, ByRef devNos As Byte, ByRef antennaNos As Byte) As Integer
	
	Private Declare Function ReadTag Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal memBank As Byte, ByVal address As Byte, ByVal length As Byte, ByRef data As Byte) As Integer
	Private Declare Function WriteTagSingleWord Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal memBank As Byte, ByVal address As Byte, ByVal data1 As Byte, ByVal data2 As Byte) As Integer
	Private Declare Function FastWriteTagID Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal bytesNum As Integer, ByRef bytes As Byte) As Integer
	
	Private Declare Function InitializeTag Lib "EPCSDK.DLL" (ByVal hCom As Integer) As Integer
	Private Declare Function LockTag Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal lockType As Byte) As Integer
	Private Declare Function KillTag Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal passwd1 As Byte, ByVal passwd2 As Byte, ByVal passwd3 As Byte, ByVal passwd4 As Byte) As Integer
	
	
	Private Declare Function GetReaderParameters Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal addr As Integer, ByVal paramNum As Integer, ByRef params As Byte) As Integer
	Private Declare Function SetReaderParameters Lib "EPCSDK.DLL" (ByVal hCom As Integer, ByVal addr As Integer, ByVal paramNum As Integer, ByRef params As Byte) As Integer
	
	Dim m_handle As Integer
	
	
	Private Sub Form1_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
		m_handle = -1
	End Sub
	
	Private Sub Form1_FormClosed(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
		' Close COM handle if not closed
		If m_handle <> -1 Then
			CloseComm(m_handle)
			m_handle = -1
		End If
	End Sub

	Private Sub Open_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Open.Click
		If m_handle = -1 Then
			'      Dim ret As Long
			'      ret = OpenComm(m_handle, "COM1")
			m_handle = OpenComm(1)
			If m_handle <> -1 Then
				opList.Text = "Succeed to open COM1"
			Else
				opList.Text = "Fail to open COM1"
			End If
		Else
			opList.Text = "The COM1 has been opened"
		End If
	End Sub
	
	
	Private Sub Close_Renamed_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Close_Renamed.Click
		'SetReaderSignleParameter(comm,0x00,0x70,0x02); '
		'SetReaderSignleParameter(comm,0x00,0x87,0x01); '
		'should be called before close comm.
		'Call SetReaderSignleParameter(comm, 0, 112, 2)
		'Call SetReaderSignleParameter(comm, 0, 135, 1)
		If m_handle <> -1 Then
			CloseComm(m_handle)
			m_handle = -1
			opList.Text = "Succeed to close COM1"
		Else
			opList.Text = "The COM1 has not been opened"
		End If
	End Sub
	
	Private Sub ReadFirmVersion_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles ReadFirmVersion.Click
		Dim mainVersion As Integer
		Dim subVersion As Integer
		If ReadFirmwareVersion(m_handle, mainVersion, subVersion) = 1 Then
			opList.Text = "Firmware version:" & Str(mainVersion) & Str(subVersion)
		Else
			opList.Text = "Fail to read the firmware of the device!"
		End If
	End Sub
	
	
	Private Sub StartReadingMultiTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StartReadingMultiTag.Click
		ReadMultiTagTimer.Enabled = True
	End Sub
	
	Private Sub StartReadingSingleTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StartReadingSingleTag.Click
		ReadSingleTagTimer.Enabled = True
	End Sub
	
	Private Sub StopReadingTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StopReadingTag.Click
		If StopReading(m_handle) = 1 Then
			opList.Text = "Succeed to stop identifying"
		Else
			opList.Text = "Fail to stop identifying!"
		End If
	End Sub
	
	Private Sub ResumeReadingTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles ResumeReadingTag.Click
		If ResumeReading(m_handle) = 1 Then
			opList.Text = "Succeed to reset the reader"
		Else
			opList.Text = "Fail to reset the reader"
		End If
	End Sub
	
	
	Private Sub ReadSingleTagTimer_Tick(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles ReadSingleTagTimer.Tick
		Dim i As Object
		Dim id(12) As Byte ' Tag id length is 12
		Dim devNo As Byte
		Dim antennaNo As Byte
		Dim strID As String
		Dim strTmp As String
		Dim strDevNo As String
		If IdentifyUploadedSingleTag(m_handle, id(0), devNo, antennaNo) = 1 Then
			' Transfer tag ID to Hex Format
			For i = 0 To 11
				'UPGRADE_WARNING: Couldn't resolve default property of object i. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				strTmp = Hex(id(i))
				If Len(strTmp) = 1 Then
					strTmp = "0" & strTmp
				End If
				strID = strID & strTmp & " "
			Next i
			' Device No
			strDevNo = Str(devNo)
			'Display
			opList.Text = strID & "    Device No: " & strDevNo
		Else
			opList.Text = "Fail to identify tags"
		End If
	End Sub
	
	Private Sub ReadMultiTagTimer_Tick(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles ReadMultiTagTimer.Tick
		Dim i As Object
		Dim j As Object
		Dim idNum As Integer ' Max tag num is 50
		Dim ids(599) As Byte ' The id length of each is 12, so 12 * 50 bytes is needed
		Dim devNos(49) As Byte
		Dim antennaNos(49) As Byte
		idNum = 0
		Dim strID As String
		'UPGRADE_NOTE: str was upgraded to str_Renamed. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		Dim str_Renamed As String
		If IdentifyUploadedMultiTags(m_handle, idNum, ids(0), devNos(0), antennaNos(0)) = 1 Then
			' Transfer to Hex Format
			For j = 0 To (idNum - 1)
				'UPGRADE_WARNING: Couldn't resolve default property of object j. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
				str_Renamed = j
				If Len(str_Renamed) = 1 Then
					str_Renamed = " " & str_Renamed
				End If
				
				strID = strID & "No." & str_Renamed & ": "
				For i = 0 To 11
					'UPGRADE_WARNING: Couldn't resolve default property of object i. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
					'UPGRADE_WARNING: Couldn't resolve default property of object j. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
					str_Renamed = Hex(ids(12 * j + i))
					If Len(str_Renamed) = 1 Then
						str_Renamed = "0" & str_Renamed
					End If
					strID = strID & str_Renamed & " "
				Next i
				strID = strID & vbCrLf
			Next j
			'Display
			opList.Text = strID
		End If
	End Sub
	
	Private Sub StopReadingSingleTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StopReadingSingleTag.Click
		ReadSingleTagTimer.Enabled = False
		opList.Text = "Stop identifying single tags"
	End Sub
	
	Private Sub StopReadingMultiTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StopReadingMultiTag.Click
		ReadMultiTagTimer.Enabled = False
		opList.Text = "Stop identifying multiple tags"
	End Sub
	
	Private Sub Clear_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles Clear.Click
		opList.Text = ""
	End Sub
	
	
	
	'Function Illustration
	'Private Declare Function FastWriteTagID Lib "EPCSDK.DLL" (ByVal hCom As Long, ByVal bytesNum As Long, bytes As Byte) As Long
	'¡ñ--hCom£ºThe Handle of COM
	'¡ñ--bytesNum£ºThe number of byte which you want to write£¬and it must be 2£¬4£¬6£¬8£¬10 or 12(In the other words,it is 1~6 words)
	'¡ñ--bytes£ºThe data you want to write in£¬it should be an array of BYTE
	'Return£ºThe function will return 1 if it execute successfully£¬others is fail¡£
	
	'An example for writting 6 words(12 bytes)
	Private Sub WriteTagID_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles WriteTagID.Click
		Dim id(4) As Byte
		id(0) = &H0
		id(1) = &H11
		id(2) = &H22
		id(3) = &H33
		Dim ret As Integer
		ret = FastWriteTagID(m_handle, 4, id(0)) ' Write 4 bytes£¨two words£©
		If ret = 1 Then
			opList.Text = "Succeed to write the data into the tag ID"
		Else
			opList.Text = "Succeed to write the data into the tagID"
		End If
	End Sub
	
	Private Sub WriteTagContent_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles WriteTagContent.Click
		Dim ret As Integer
		ret = WriteTagSingleWord(m_handle, 1, 2, 255, 255)
		If ret = 1 Then
			opList.Text = "Succeed to write the data into EPC begin with its address is two and the langth is one"
		Else
			opList.Text = "Fail to write the data"
		End If
	End Sub
	
	
	
	Private Sub ReadTagContent_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles ReadTagContent.Click
		Dim data(1) As Byte
		Dim ret As Integer
		ret = ReadTag(m_handle, 1, 2, 1, data(0))
		Dim str1 As String
		Dim str2 As String
		If ret = 1 Then
			str1 = Hex(data(0))
			str2 = Hex(data(1))
			opList.Text = "Succeed to read the EPC with the start address is two and the length is 1 word(two bytes)    " & str1 & " " & str2
		Else
			opList.Text = "Fail to read the content of the tag"
		End If
	End Sub
	Private Sub InitTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles InitTag.Click
		Dim ret As Integer
		ret = InitializeTag(m_handle)
		If ret = 1 Then
			opList.Text = "Succeed to initialize the tag!"
		Else
			opList.Text = "Fail to initialize the tag!"
		End If
	End Sub
	
	
	Private Sub LockTagContent_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles LockTagContent.Click
		Dim ret As Integer
		ret = LockTag(m_handle, 5) ' Lock All
		If ret = 1 Then
			opList.Text = "Succeed to lock the tag"
		Else
			opList.Text = "Fail to lock the tag"
		End If
	End Sub
	
	
	Private Sub DestroyTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles DestroyTag.Click
		Dim ret As Integer
		ret = KillTag(m_handle, 255, 255, 255, 255) ' Lock All
		If ret = 1 Then
			opList.Text = "Succeed to destory the tag"
		Else
			opList.Text = "Fail to destory the tag"
		End If
	End Sub
	
	Private Sub GetParams_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles GetParams.Click
		Dim params(1) As Byte
		Dim ret As Integer
		ret = GetReaderParameters(m_handle, 100, 2, params(0)) '100 == 0x64
		Dim str1 As String
		Dim str2 As String
		If ret = 1 Then
			str1 = Str(params(0))
			str2 = Str(params(1))
			opList.Text = "UserID: " & str1 & " Power: " & str2
		Else
			opList.Text = "Fail to get the device's parameters!"
		End If
	End Sub
	
	Private Sub SetParams_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles SetParams.Click
		Dim params(1) As Byte
		params(0) = 0
		params(1) = 140
		Dim ret As Integer
		ret = SetReaderParameters(m_handle, 100, 2, params(0)) '100 == 0x64
		If ret = 1 Then
			opList.Text = "Succeed to set the parameters into the device!"
		Else
			opList.Text = "Fail to set the parameters into the device!"
		End If
	End Sub
End Class