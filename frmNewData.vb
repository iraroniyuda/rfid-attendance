Imports System.Data.OleDb
Public Class frmNewData

    Dim CMD As OleDbCommand
    Dim DS As New DataSet
    Dim DA As OleDbDataAdapter
    Dim RD As OleDbDataReader
    Dim LokasiDB As String
    'Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = G:\CD RFID\CD ACM812A & ACM801A Demo Software & SDK\EPCSDK_and_SampleCode\Sample_UseEPCSDKVB\VB.NET\db_RFID.mdb; persist security info = false"
    Dim dbProvider As String = "Provider=Microsoft.ACE.OLEDB.12.0;"
    'Dim dbSource As String '= "Data Source =" & txtdb.Text & "; persist security info = false"
    Dim Conn As New OleDbConnection
    Sub Koneksi()
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"
        Conn.ConnectionString = dbProvider & dbSource
        Try
            If Conn.State = ConnectionState.Closed Then Conn.Open()
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        data1.Text = ""
        data2.Text = ""
        data3.Text = ""
        data4.Text = ""
        data5.Text = ""
        data6.Text = ""
        data7.Text = ""
        data8.Text = ""
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        frmDataView.Show()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If data1.Text = "" Or data2.Text = "" Or data3.Text = "" Or data4.Text = "" Or data5.Text = "" Or data6.Text = "" Or data7.Text = "" Or data8.Text = "" Then
            MsgBox("Data belum lengkap, pastikan semua form terisi")
        Else
            Call Koneksi()
            Dim simpan As String = "insert into tb_data_tag values ('" & data1.Text & "','" & data2.Text & "','" & data3.Text & "','" & data4.Text & "','" & data5.Text & "','" & data6.Text & "','" & data7.Text & "','" & data8.Text & "')"
            CMD = New OleDbCommand(simpan, CONN)
            CMD.ExecuteNonQuery()
            MsgBox("Data berhasil di Input", MsgBoxStyle.Information, "Information")
        End If
        Conn.Close()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"
        Conn.ConnectionString = dbProvider & dbSource
        Try
            If Conn.State = ConnectionState.Closed Then
                Conn.Open()
                MsgBox("Database Connected")
            Else
                MsgBox("Database Closed")
            End If
            Conn.Close()
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub
End Class