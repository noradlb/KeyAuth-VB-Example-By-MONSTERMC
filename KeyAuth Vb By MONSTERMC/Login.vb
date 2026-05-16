
Imports System
Imports System.Diagnostics
Imports System.Net
Imports System.Windows.Forms
Imports KeyAuth_Vb_By_MONSTERMC.KeyAuth

Partial Public Class Login
    Inherits Form

    '
    ' WATCH THIS VIDEO TO SETUP APPLICATION: https://www.youtube.com/@monstermc12/videos
    ' READ HERE TO LEARN ABOUT KEYAUTH FUNCTIONS https://github.com/noradlb/KeyAuth-VB-Example-By-MONSTERMC
    '

    Public Shared KeyAuthApp As New api(
        name:="Name",
        ownerid:="Ownerid",
        version:="1.0"
    )

    Public Sub New()
        InitializeComponent()
        'Drag.MakeDraggable(Me)
    End Sub

#Region "Misc References"
    Public Shared Function SubExist(name As String) As Boolean
        If KeyAuthApp.user_data.subscriptions.Exists(Function(x) x.subscription = name) Then
            Return True
        End If
        Return False
    End Function

    Private Shared Function random_string() As String
        Dim str As String = Nothing
        Dim random As New Random()
        For i As Integer = 0 To 4
            str &= Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65))).ToString()
        Next
        Return str
    End Function
#End Region

    ' ===================== Form Load =====================
    Private Async Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Await KeyAuthApp.init()

        If KeyAuthApp.response.message = "invalidver" Then
            If Not String.IsNullOrEmpty(KeyAuthApp.app_data.downloadLink) Then
                Dim dialogResult As DialogResult = MessageBox.Show(
                    "Yes to open file in browser" & vbLf & "No to download file automatically",
                    "Auto update", MessageBoxButtons.YesNo)

                Select Case dialogResult
                    Case DialogResult.Yes
                        Process.Start(KeyAuthApp.app_data.downloadLink)
                        Environment.Exit(0)
                    Case DialogResult.No
                        Dim webClient As New WebClient()
                        Dim destFile As String = Application.ExecutablePath
                        Dim rand As String = random_string()
                        destFile = destFile.Replace(".exe", $"-{rand}.exe")
                        webClient.DownloadFile(KeyAuthApp.app_data.downloadLink, destFile)
                        Process.Start(destFile)
                        Process.Start(New ProcessStartInfo() With {
                            .Arguments = "/C choice /C Y /N /D Y /T 3 & Del """ & Application.ExecutablePath & """",
                            .WindowStyle = ProcessWindowStyle.Hidden,
                            .CreateNoWindow = True,
                            .FileName = "cmd.exe"
                        })
                        Environment.Exit(0)
                    Case Else
                        MessageBox.Show("Invalid option")
                        Environment.Exit(0)
                End Select
            End If
            MessageBox.Show("Version of this program does not match the one online. Furthermore, the download link online isn't set. You will need to manually obtain the download link from the developer")
            Environment.Exit(0)
        End If

        If Not KeyAuthApp.response.success Then
            MessageBox.Show(KeyAuthApp.response.message)
            Environment.Exit(0)
        End If
    End Sub

    ' ===================== Forgot Password =====================
    Private Async Sub linkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkLabel1.LinkClicked
        Await KeyAuthApp.forgot(usernameField.Text, emailField.Text)
        MessageBox.Show("Status: " & KeyAuthApp.response.message)
    End Sub

    ' ===================== Upgrade Key =====================
    Private Async Sub linkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkLabel2.LinkClicked
        Await KeyAuthApp.upgrade(usernameField.Text, keyField.Text)
        MessageBox.Show("Status: " & KeyAuthApp.response.message)
    End Sub

    ' ===================== Login Button =====================
    Private Async Sub loginBtn_Click(sender As Object, e As EventArgs) Handles loginBtn.Click
        Await KeyAuthApp.login(usernameField.Text, passwordField.Text, tfaField.Text)
        If KeyAuthApp.response.success Then
            Dim main As New Main()
            main.Show()
            Me.Hide()
        Else
            MessageBox.Show("Status: " & KeyAuthApp.response.message)
        End If
    End Sub

    ' ===================== Register Button =====================
    Private Async Sub registerBtn_Click(sender As Object, e As EventArgs) Handles registerBtn.Click
        Dim email As String = Me.emailField.Text
        If email = "Email (leave blank if none)" Then
            email = Nothing
        End If
        Await KeyAuthApp.register(usernameField.Text, passwordField.Text, keyField.Text, email)
        If KeyAuthApp.response.success Then
            Dim main As New Main()
            main.Show()
            Me.Hide()
        Else
            MessageBox.Show("Status: " & KeyAuthApp.response.message)
        End If
    End Sub

    ' ===================== License Button =====================
    Private Async Sub licenseBtn_Click(sender As Object, e As EventArgs) Handles licenseBtn.Click
        Await KeyAuthApp.license(keyField.Text, tfaField.Text)
        If KeyAuthApp.response.success Then
            Dim main As New Main()
            main.Show()
            Me.Hide()
        Else
            MessageBox.Show("Status: " & KeyAuthApp.response.message)
        End If
    End Sub

    ' ===================== Close Button =====================
    Private Sub closeBtn_Click(sender As Object, e As EventArgs) Handles closeBtn.Click
        Environment.Exit(0)
    End Sub

    ' ===================== Minimize Button =====================
    Private Sub minBtn_Click(sender As Object, e As EventArgs) Handles minBtn.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

End Class
