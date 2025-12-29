Imports System.Net
Imports System.IO
Public Class Form1
    Dim WithEvents CLIENTE As New WebClient
    Private Const ffFolderName As String = "\Mozilla Firefox\"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim exists As Boolean
        Dim rutaCRACK = Application.StartupPath + "\mozilla.cfg"
        Dim mozillaPathttt = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) & ffFolderName
        Dim NOMBRE As String = Application.StartupPath + "\mozilla.cfg"
        NOMBRE = NOMBRE.Remove(0, NOMBRE.LastIndexOf("\"))
        Dim mozillaPath = "C:\Program Files" & ffFolderName
        If exists = System.IO.Directory.Exists(mozillaPath) Then
            My.Computer.FileSystem.CopyFile(rutaCRACK, mozillaPath & NOMBRE)

        Else
            My.Computer.FileSystem.CopyFile(rutaCRACK, mozillaPath & NOMBRE)

        End If
    End Sub
End Class
