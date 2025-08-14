Option Strict Off
Option Explicit On
Imports System.Data.OleDb
Friend Class frmMain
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

    
    Dim strID As String
    Dim strTmp As String
    Dim strDevNo As String
    Dim KodeKartu, status, Nip, Nama, Hp, Alamat, Kota, Email, Keterangan, foto As String
    'Dim connString As String '= "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = H:\CD RFID\CD ACM812A & ACM801A Demo Software & SDK\EPCSDK_and_SampleCode\Sample_UseEPCSDKVB\VB.NET\db_RFID.mdb; persist security info = false"
 
    Public myConnection As New OleDbConnection
    Dim dbProvider As String '= "Provider=Microsoft.ACE.OLEDB.12.0;"
    Dim dbSource As String '= "Data Source =" & txtdb.Text & "; persist security info = false"
    '= "Data Source = H:\CD RFID\CD ACM812A & ACM801A Demo Software & SDK\EPCSDK_and_SampleCode\Sample_UseEPCSDKVB\VB.NET\db_RFID.mdb; persist security info = false"

    Public dr As OleDbDataReader
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim ofd As New OpenFileDialog
        ofd.InitialDirectory = "c:\"
        ofd.Title = "Browse Database File"
        ofd.CheckFileExists = True
        ofd.CheckPathExists = True
        ofd.DefaultExt = "mdb"
        ofd.Filter = "MsAccess|*.accdb;*.mdb"
        ofd.FilterIndex = 0
        ofd.RestoreDirectory = True
        ofd.ReadOnlyChecked = True
        ofd.ShowReadOnly = True
        If ofd.ShowDialog() = DialogResult.OK Then
            txtdb.Text = ofd.FileName
        End If
    End Sub

    Private Sub Form1_Load(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles MyBase.Load
        m_handle = -1
        dbProvider = "Provider=Microsoft.ACE.OLEDB.12.0;"
        dbSource = "Data Source =" & txtdb.Text & "; persist security info = false"
        myConnection.ConnectionString = dbProvider & dbSource
        RealTimer.Enabled = True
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
            m_handle = OpenComm(Convert.toInt32(ComboBox1.Text))
            If m_handle <> -1 Then
                opList.Text = "Succeed to open COM" + ComboBox1.Text
            Else
                opList.Text = "Fail to open COM" + ComboBox1.Text
            End If
        Else
            opList.Text = "The COM" + ComboBox1.Text + " has been opened"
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
            opList.Text = "Succeed to close COM" + ComboBox1.Text
        Else
            opList.Text = "The COM" + ComboBox1.Text + " has not been opened"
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
        statList.Text = "Reading ID Multi Tag!"
    End Sub

    Private Sub StartReadingSingleTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StartReadingSingleTag.Click
        ReadSingleTagTimer.Enabled = True
        statList.Text = "Reading ID Single Tag!"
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
        Dim str As String
        If IdentifyUploadedSingleTag(m_handle, id(0), devNo, antennaNo) = 1 Then
            ' Transfer tag ID to Hex Format
            strID = ""
            For i = 0 To 11
                'UPGRADE_WARNING: Couldn't resolve default property of object i. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                strTmp = Hex(id(i))
                If Len(strTmp) = 1 Then
                    strTmp = "0" & strTmp
                End If
                strID = strID & strTmp & " "
            Next i
            str = strID
            ' Device No
            ' strDevNo = Str(devNo)
            'Display
            txtTag.Text = str '& "    Device No: " & strDevNo
            IDTagAbsensi.Text = str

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

                strID = strID '& "No." & str_Renamed & ": "
                For i = 0 To 11
                    'UPGRADE_WARNING: Couldn't resolve default property of object i. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    'UPGRADE_WARNING: Couldn't resolve default property of object j. Click for more: 'ms-help://MS.VSCC.v90/dv_commoner/local/redirect.htm?keyword="6A50421D-15FE-4896-8A1B-2EC21E9037B2"'
                    str_Renamed = Hex(ids(12 * j + i))
                    If Len(str_Renamed) = 1 Then
                        str_Renamed = "0" & str_Renamed
                    End If
                    strID = strID '& str_Renamed & " "
                Next i
                strID = strID '& vbCrLf
            Next j
            'Display
            txtTag.Text = strID
            
        End If
    End Sub
    Private Sub StopReadingSingleTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StopReadingSingleTag.Click
        ReadSingleTagTimer.Enabled = False
        statList.Text = "Stop identifying single tags"
    End Sub
    Private Sub StopReadingMultiTag_Click(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles StopReadingMultiTag.Click
        ReadMultiTagTimer.Enabled = False
        statList.Text = "Stop identifying multiple tags"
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
    Private Sub btnReset2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset2.Click
        If ResumeReading(m_handle) = 1 Then
            statList.Text = "Succeed to reset the reader"
        Else
            statList.Text = "Fail to reset the reader"
        End If
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        dataList.Text = ""
    End Sub

    Private Sub btnClrLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClrLog.Click
        LogList.Text = ""
    End Sub

    Private Sub btnClearTag_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearTag.Click
        txtTag.Text = ""
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        statList.Text = ""
    End Sub

    Private Sub btnNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNew.Click
        frmNewData.Show()
    End Sub

    Private Sub btnAllData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAllData.Click
        frmDataView.Show()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim newformabsensi As New frmAbsensi
        Try
            myConnection.Open()
            dataList.Clear()
            Dim str As String
            str = "SELECT * FROM tb_data_tag WHERE (ID_Tag = '" & txtTag.Text & "')"
            Dim cmd As OleDbCommand = New OleDbCommand(str, myConnection)
            dr = cmd.ExecuteReader
            While dr.Read()
                KodeKartu = dr("Kode_Kartu").ToString
                status = dr("status").ToString
                Nip = dr("NIP").ToString
                Nama = dr("Nama").ToString
                Hp = dr("No_HP").ToString
                Alamat = dr("Alamat").ToString
                Kota = dr("Kota").ToString
                Email = dr("Email").ToString
                dataList.Text = "Kode Kartu : " & KodeKartu & Environment.NewLine & "status : " & status & Environment.NewLine & "NIP : " & Nip & Environment.NewLine & "Nama : " & Nama & Environment.NewLine & "No. HP : " & Hp & Environment.NewLine & "Email : " & Email & Environment.NewLine & "Alamat : " & Alamat & Environment.NewLine & "Kota : " & Kota & vbLf

            End While
            myConnection.Close()
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub

    Private Sub Button3_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Try
            dbProvider = "Provider=Microsoft.ACE.OLEDB.12.0;"
            dbSource = "Data Source =" & txtdb.Text & "; persist security info = false"
            myConnection.ConnectionString = dbProvider & dbSource
            If myConnection.State = ConnectionState.Closed Then
                myConnection.Open()
                MsgBox("Database Connected")
            Else
                MsgBox("Database Closed")
            End If
            myConnection.Close()
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub

    Private Sub btnAllLog_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAllLog.Click
        frmDataView.Show()
    End Sub

    Private Sub btnStart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStart.Click
        lblStatus.Text = "STARTING"

        ReadMultiTagTimer.Enabled = False
        ReadSingleTagTimer.Enabled = True
        frmAbsensi.Show()
        btnStart.Enabled = False
    End Sub

    Private Sub btnStop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStop.Click
        lblStatus.Text = "STOPPED"
        ReadSingleTagTimer.Enabled = False
        frmAbsensi.Close()
        btnStart.Enabled = True
    End Sub

    Private Sub RealTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RealTimer.Tick
        Dim RealTime As Date

        RealTime = DateTime.Now
        lblTime.Text = Date.Now.ToString("hh:mm:ss      DATE : ddd,dd MMM yyyy") 'TimeOfDay 'RealTime.Hour.ToString() & ":" & RealTime.Minute.ToString() & ":" & RealTime.Hour.ToString()

        If frmAbsensi.AbsensiTagID.Text <> "" Then
            Try
                myConnection.Open()
                Dim str As String
                str = "SELECT * FROM tb_data_tag WHERE (ID_Tag = '" & frmAbsensi.AbsensiTagID.Text & "')"
                Dim cmd As OleDbCommand = New OleDbCommand(str, myConnection)
                dr = cmd.ExecuteReader
                While dr.Read()
                    KodeKartu = dr("Kode_Kartu").ToString
                    status = dr("status").ToString
                    Nip = dr("NIP").ToString
                    Nama = dr("Nama").ToString
                    Hp = dr("No_HP").ToString
                    Alamat = dr("Alamat").ToString
                    Kota = dr("Kota").ToString
                    Email = dr("Email").ToString
                    Keterangan = dr("Keterangan").ToString
                    foto = dr("Foto").ToString
                    frmAbsensi.lblKodeKartu.Text = KodeKartu 'dr("Kode_Kartu").ToString
                    frmAbsensi.lblStatus.Text = status 'dr("status").ToString
                    frmAbsensi.lblNIP.Text = Nip 'dr("NIP").ToString
                    frmAbsensi.lblNama.Text = Nama 'dr("Nama").ToString
                    frmAbsensi.lblHP.Text = Hp 'dr("No_HP").ToString
                    frmAbsensi.lblAlamat.Text = Alamat 'dr("Alamat").ToString
                    frmAbsensi.lblKota.Text = Kota 'dr("Kota").ToString
                    frmAbsensi.lblEmail.Text = Email
                    frmAbsensi.lblStatusAbsen.Text = Keterangan
                    frmAbsensi.pctFoto.Load(foto)

                    If Keterangan = "Datang" Then
                        frmAbsensi.btnDatang.Enabled = False
                        frmAbsensi.btnKeluar.Enabled = True
                        frmAbsensi.btnPulang.Enabled = True
                    ElseIf Keterangan = "Keluar" Then
                        frmAbsensi.btnDatang.Enabled = True
                        frmAbsensi.btnKeluar.Enabled = False
                        frmAbsensi.btnPulang.Enabled = True
                    ElseIf Keterangan = "Tidak Ada" Then
                        frmAbsensi.btnDatang.Enabled = True
                        frmAbsensi.btnKeluar.Enabled = True
                        frmAbsensi.btnPulang.Enabled = True
                    End If
                End While
                myConnection.Close()
            Catch ex As Exception
                MsgBox("Make sure that database location is valid!")

            End Try
        End If
        frmAbsensi.AbsensiTagID.Text = IDTagAbsensi.Text
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        IDTagAbsensi.Text = ""
    End Sub

    Private Sub btnOpen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOpen.Click

        If IDTagAbsensi.Text <> "" Then
            Try
                myConnection.Open()
                Dim str As String
                str = "SELECT * FROM tb_data_tag WHERE (ID_Tag = '" & IDTagAbsensi.Text & "')"
                Dim cmd As OleDbCommand = New OleDbCommand(str, myConnection)
                dr = cmd.ExecuteReader
                While dr.Read()
                    KodeKartu = dr("Kode_Kartu").ToString
                    status = dr("status").ToString
                    Nip = dr("NIP").ToString
                    Nama = dr("Nama").ToString
                    Hp = dr("No_HP").ToString
                    Alamat = dr("Alamat").ToString
                    Kota = dr("Kota").ToString
                    Email = dr("Email").ToString
                    Keterangan = dr("Keterangan").ToString
                    frmAbsensi.lblKodeKartu.Text = KodeKartu 'dr("Kode_Kartu").ToString
                    frmAbsensi.lblStatus.Text = status 'dr("status").ToString
                    frmAbsensi.lblNIP.Text = Nip 'dr("NIP").ToString
                    frmAbsensi.lblNama.Text = Nama 'dr("Nama").ToString
                    frmAbsensi.lblHP.Text = Hp 'dr("No_HP").ToString
                    frmAbsensi.lblAlamat.Text = Alamat 'dr("Alamat").ToString
                    frmAbsensi.lblKota.Text = Kota 'dr("Kota").ToString
                    frmAbsensi.lblEmail.Text = Email
                    frmAbsensi.lblStatusAbsen.Text = Keterangan

                End While
                myConnection.Close()
            Catch ex As Exception
                MsgBox("Make sure that database location is valid!")
            End Try
        End If
    End Sub
End Class