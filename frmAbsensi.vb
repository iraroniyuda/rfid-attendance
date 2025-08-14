Imports System.Data.OleDb
Public Class frmAbsensi

    Dim CMD As OleDbCommand
    Dim DS As New DataSet
    Dim DA As OleDbDataAdapter
    Dim RD As OleDbDataReader
    Dim LokasiDB As String
    Dim tanggal As String
    Dim jam As String
    Dim keterangan As String

    'Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = G:\CD RFID\CD ACM812A & ACM801A Demo Software & SDK\EPCSDK_and_SampleCode\Sample_UseEPCSDKVB\VB.NET\db_RFID.mdb; persist security info = false"
    Dim dbProvider As String = "Provider=Microsoft.ACE.OLEDB.12.0;"
    'Dim dbSource As String '= "Data Source =" & txtdb.Text & "; persist security info = false"
    Dim Conn As New OleDbConnection
    Sub Koneksi()
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"
        Conn.ConnectionString = dbProvider & dbSource
        If Conn.State = ConnectionState.Closed Then Conn.Open()
    End Sub

    Private Sub btnDatang_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDatang.Click

        If AbsensiTagID.Text = "" Then
            MsgBox("Data tidak dikenali atau tidak ada kartu yang terdeteksi, silahkan coba lagi")
        Else
            Call Koneksi()
            tanggal = Date.Now.ToString("dd/MM/yyyy")
            jam = lblJam.Text
            keterangan = "Datang"
            Dim update As String = "UPDATE tb_data_tag SET Keterangan = '" & keterangan & "' " & _
                            " Where ID_Tag='" & AbsensiTagID.Text & "'"
            CMD = New OleDbCommand(update, Conn)
            CMD.ExecuteNonQuery()
            Dim simpan As String = "insert into tb_log values ('" & tanggal & "','" & jam & "','" & AbsensiTagID.Text & "','" & lblNama.Text & "','" & lblStatus.Text & "','" & keterangan & "')"
            CMD = New OleDbCommand(simpan, Conn)
            CMD.ExecuteNonQuery()
            MsgBox("Data berhasil di Input", MsgBoxStyle.Information, "Information")
            frmMain.logList.AppendText(tanggal & " - " & jam & " - " & lblNama.Text & " - " & lblStatusAbsen.Text & Environment.NewLine)
        End If
        txtPesan.Clear()
        txtCatatan.Clear()
        AbsensiTagID.Text = ""
        lblNama.Text = ""
        lblNIP.Text = ""
        lblKodeKartu.Text = ""
        lblStatus.Text = ""
        lblAlamat.Text = ""
        lblHP.Text = ""
        lblEmail.Text = ""
        lblKota.Text = ""
        lblStatusAbsen.Text = "TIDAK ADA NAMA"
        Conn.Close()
        frmMain.IDTagAbsensi.Text = ""
        pctFoto.Load("E:\RFID VB.NET Resource\obj\Foto\fotodefault.jpg")
    End Sub

    Private Sub btnKeluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKeluar.Click

        If AbsensiTagID.Text = "" Then
            MsgBox("Data tidak dikenali atau tidak ada kartu yang terdeteksi, silahkan coba lagi")
        Else
            Call Koneksi()
            tanggal = Date.Now.ToString("dd/MM/yyyy")
            jam = lblJam.Text
            keterangan = "Keluar"
            Dim update As String = "UPDATE tb_data_tag SET Keterangan = '" & keterangan & "' " & _
                            " Where ID_Tag='" & AbsensiTagID.Text & "'"
            CMD = New OleDbCommand(update, Conn)
            CMD.ExecuteNonQuery()
            Dim simpan As String = "insert into tb_log values ('" & tanggal & "','" & jam & "','" & AbsensiTagID.Text & "','" & lblNama.Text & "','" & lblStatus.Text & "','" & keterangan & "')"
            CMD = New OleDbCommand(simpan, Conn)
            CMD.ExecuteNonQuery()
            MsgBox("Data berhasil di Input", MsgBoxStyle.Information, "Information")
            frmMain.logList.AppendText(tanggal & " - " & jam & " - " & lblNama.Text & " - " & lblStatusAbsen.Text & Environment.NewLine)
        End If
        txtPesan.Clear()
        txtCatatan.Clear()
        AbsensiTagID.Text = ""
        lblNama.Text = ""
        lblNIP.Text = ""
        lblKodeKartu.Text = ""
        lblStatus.Text = ""
        lblAlamat.Text = ""
        lblHP.Text = ""
        lblEmail.Text = ""
        lblKota.Text = ""
        lblStatusAbsen.Text = "TIDAK ADA NAMA"
        Conn.Close()
        frmMain.IDTagAbsensi.Text = ""
    End Sub

    Private Sub btnPulang_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPulang.Click

        If AbsensiTagID.Text = "" Then
            MsgBox("Data tidak dikenali atau tidak ada kartu yang terdeteksi, silahkan coba lagi")
        Else
            Call Koneksi()
            tanggal = Date.Now.ToString("dd/MM/yyyy")
            jam = lblJam.Text
            keterangan = "Pulang"
            Dim update As String = "UPDATE tb_data_tag SET Keterangan = '" & keterangan & "' " & _
                            " Where ID_Tag='" & AbsensiTagID.Text & "'"
            CMD = New OleDbCommand(update, Conn)
            CMD.ExecuteNonQuery()
            Dim simpan As String = "insert into tb_log values ('" & tanggal & "','" & jam & "','" & AbsensiTagID.Text & "','" & lblNama.Text & "','" & lblStatus.Text & "','" & keterangan & "')"
            CMD = New OleDbCommand(simpan, Conn)
            CMD.ExecuteNonQuery()
            MsgBox("Data berhasil di Input", MsgBoxStyle.Information, "Information")
            frmMain.logList.AppendText(tanggal & " - " & jam & " - " & lblNama.Text & " - " & lblStatusAbsen.Text & Environment.NewLine)
        End If
        txtPesan.Clear()
        txtCatatan.Clear()
        AbsensiTagID.Text = ""
        lblNama.Text = ""
        lblNIP.Text = ""
        lblKodeKartu.Text = ""
        lblStatus.Text = ""
        lblAlamat.Text = ""
        lblHP.Text = ""
        lblEmail.Text = ""
        lblKota.Text = ""
        lblStatusAbsen.Text = "TIDAK ADA NAMA"
        Conn.Close()
        frmMain.IDTagAbsensi.Text = ""
    End Sub

    Private Sub frmAbsensi_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Timer1.Enabled = True
        txtPesan.Clear()
        txtCatatan.Clear()
        AbsensiTagID.Text = ""
        lblNama.Text = ""
        lblNIP.Text = ""
        lblKodeKartu.Text = ""
        lblStatus.Text = ""
        lblAlamat.Text = ""
        lblHP.Text = ""
        lblEmail.Text = ""
        lblKota.Text = ""
        lblStatusAbsen.Text = "TIDAK ADA NAMA"
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim RealTime As Date

        RealTime = DateTime.Now

        
        lblJam.Text = Date.Now.ToString("hh:mm:ss")
        lblTanggal.Text = Date.Now.ToString("dddd,dd MMM yyyy")

        'If lblStatusAbsen.Text = "TIDAK ADA NAMA" Or lblStatusAbsen.Text = lblStatusAbsen.Text Then
        'frmMain.ReadSingleTagTimer.Enabled = False
        'End If

    End Sub
End Class