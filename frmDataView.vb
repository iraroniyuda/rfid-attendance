Imports System.Data.OleDb
Public Class frmDataView
    'Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = G:\CD RFID\CD ACM812A & ACM801A Demo Software & SDK\EPCSDK_and_SampleCode\Sample_UseEPCSDKVB\VB.NET\db_RFID.mdb; persist security info = false"
    Dim dbProvider As String = "Provider=Microsoft.ACE.OLEDB.12.0;"
    Dim MyConn As OleDbConnection
    Dim da As OleDbDataAdapter
    Dim ds As DataSet
    Dim tables As DataTableCollection
    Dim source1 As New BindingSource
    Dim source2 As New BindingSource
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        frmNewData.Show()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"

        MyConn = New OleDbConnection
        MyConn.ConnectionString = dbProvider & dbSource
        Try
            ds = New DataSet
            tables = ds.Tables
            da = New OleDbDataAdapter("Select * from tb_data_tag", MyConn)
            da.Fill(ds, "tb_data_tag")
            Dim view As New DataView(tables(0))
            source1.DataSource = view
            DataGridView1.DataSource = view
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"

        MyConn = New OleDbConnection
        MyConn.ConnectionString = dbProvider & dbSource
        Try
            ds = New DataSet
            tables = ds.Tables
            da = New OleDbDataAdapter("Select * from tb_log", MyConn)
            da.Fill(ds, "tb_log")
            Dim view As New DataView(tables(0))
            source2.DataSource = view
            DataGridView2.DataSource = view
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"

        MyConn = New OleDbConnection
        MyConn.ConnectionString = dbProvider & dbSource
        Try
            If MyConn.State = ConnectionState.Closed Then
                MyConn.Open()
                MsgBox("Database Connected")
            Else
                MsgBox("Database Closed")
            End If
            MyConn.Close()
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim dbSource As String = "Data Source =" & frmMain.txtdb.Text & "; persist security info = false"

        MyConn = New OleDbConnection
        MyConn.ConnectionString = dbProvider & dbSource
        Try
            If MyConn.State = ConnectionState.Closed Then
                MyConn.Open()
                MsgBox("Database Connected")
            Else
                MsgBox("Database Closed")
            End If
            MyConn.Close()
        Catch ex As Exception
            MsgBox("Make sure that database location is valid!")
        End Try
    End Sub
End Class