Imports KeyAuth_Vb_By_MONSTERMC.KeyAuth
Imports Loader
Imports System
Imports System.IO
Imports System.Threading
Imports System.Windows.Forms


Partial Public Class Main
    Inherits Form

    '
    ' WATCH THIS VIDEO TO SETUP APPLICATION: https://www.youtube.com/@monstermc12/videos
    ' READ HERE TO LEARN ABOUT KEYAUTH FUNCTIONS https://github.com/noradlb/KeyAuth-VB-Example-By-MONSTERMC
    '

    Private chatchannel As String = "test" ' chat channel name, must be set in order to send/retrieve messages

    Public Sub New()
        InitializeComponent()
        'Drag.MakeDraggable(Me)
    End Sub

    ' ===================== Form Load =====================
    Private Async Sub Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        userDataField.Items.Add($"Username: {Login.KeyAuthApp.user_data.username}")
        userDataField.Items.Add($"License: {Login.KeyAuthApp.user_data.subscriptions(0).key}")
        userDataField.Items.Add($"Expires: {Login.KeyAuthApp.user_data.subscriptions(0).expiration}")
        userDataField.Items.Add($"Subscription: {Login.KeyAuthApp.user_data.subscriptions(0).subscription}")
        userDataField.Items.Add($"IP: {Login.KeyAuthApp.user_data.ip}")
        userDataField.Items.Add($"HWID: {Login.KeyAuthApp.user_data.hwid}")
        userDataField.Items.Add($"Creation Date: {Login.KeyAuthApp.user_data.CreationDate}")
        userDataField.Items.Add($"Last Login: {Login.KeyAuthApp.user_data.LastLoginDate}")
        userDataField.Items.Add($"Time Left: {Login.KeyAuthApp.expirydaysleft()}")

        Dim onlineUsers = Await Login.KeyAuthApp.fetchOnline()
        If onlineUsers IsNot Nothing Then
            Console.Write(vbLf & " Online users: ")
            For Each user In onlineUsers
                onlineUsersField.Items.Add(user.credential & ", ")
            Next
            Console.WriteLine(vbLf)
        End If
    End Sub

    ' ===================== SubExist Helper =====================
    Public Shared Function SubExist(name As String, len As Integer) As Boolean
        For i As Integer = 0 To len - 1
            If Login.KeyAuthApp.user_data.subscriptions(i).subscription = name Then
                Return True
            End If
        Next
        Return False
    End Function

    ' ===================== Timer (Chat) =====================
    Private Async Sub timer1_Tick(sender As Object, e As EventArgs) Handles timer1.Tick
        chatroomGrid.Rows.Clear()
        timer1.Interval = 15000
        If Not String.IsNullOrEmpty(chatchannel) Then
            Dim messages = Await Login.KeyAuthApp.chatget(chatchannel)
            If messages Is Nothing Then
                chatroomGrid.Rows.Insert(0, "KeyAuth", "No Chat Messages", api.UnixTimeToDateTime(DateTimeOffset.Now.ToUnixTimeSeconds()))
            Else
                For Each chatMsg In messages
                    Dim rowIndex As Integer = chatroomGrid.Rows.Add()
                    chatroomGrid.Rows(rowIndex).Cells(0).Value = chatMsg.author
                    chatroomGrid.Rows(rowIndex).Cells(1).Value = chatMsg.message
                    chatroomGrid.Rows(rowIndex).Cells(2).Value = api.UnixTimeToDateTime(Long.Parse(chatMsg.timestamp))
                Next
            End If
        Else
            timer1.Stop()
            Dim rowIndex As Integer = chatroomGrid.Rows.Add()
            chatroomGrid.Rows(rowIndex).Cells(0).Value = "KeyAuth"
            chatroomGrid.Rows(rowIndex).Cells(1).Value = "No Chat Messages"
            chatroomGrid.Rows(rowIndex).Cells(2).Value = api.UnixTimeToDateTime(DateTimeOffset.Now.ToUnixTimeSeconds())
        End If
    End Sub

    ' ===================== Send Webhook =====================
    Private Async Sub sendWebhookBtn_Click(sender As Object, e As EventArgs) Handles sendWebhookBtn.Click
        Await Login.KeyAuthApp.webhook(webhookID.Text, webhookBaseURL.Text)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Set User Variable =====================
    Private Async Sub setUserVarBtn_Click(sender As Object, e As EventArgs) Handles setUserVarBtn.Click
        Await Login.KeyAuthApp.setvar(varField.Text, varDataField.Text)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Fetch User Variable =====================
    Private Async Sub fetchUserVarBtn_Click(sender As Object, e As EventArgs) Handles fetchUserVarBtn.Click
        Await Login.KeyAuthApp.getvar(varField.Text)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Send Log Data =====================
    Private Async Sub sendLogDataBtn_Click(sender As Object, e As EventArgs) Handles sendLogDataBtn.Click
        Await Login.KeyAuthApp.log(logDataField.Text)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Check Session =====================
    Private Async Sub checkSessionBtn_Click(sender As Object, e As EventArgs) Handles checkSessionBtn.Click
        Await Login.KeyAuthApp.check()
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Fetch Global Variable =====================
    Private Async Sub fetchGlobalVariableBtn_Click(sender As Object, e As EventArgs) Handles fetchGlobalVariableBtn.Click
        Dim globalVal As String = Await Login.KeyAuthApp.var(globalVariableField.Text)
        MessageBox.Show(globalVal)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Send Chat Message =====================
    Private Async Sub sendMsgBtn_Click(sender As Object, e As EventArgs) Handles sendMsgBtn.Click
        If Await Login.KeyAuthApp.chatsend(chatMsgField.Text, chatchannel) Then
            Dim rowIndex As Integer = chatroomGrid.Rows.Add()
            chatroomGrid.Rows(rowIndex).Cells(0).Value = Login.KeyAuthApp.user_data.username
            chatroomGrid.Rows(rowIndex).Cells(1).Value = chatMsgField.Text
            chatroomGrid.Rows(rowIndex).Cells(2).Value = api.UnixTimeToDateTime(DateTimeOffset.Now.ToUnixTimeSeconds())
        Else
            MessageBox.Show(Login.KeyAuthApp.response.message)
        End If
    End Sub

    ' ===================== Close Button =====================
    Private Async Sub closeBtn_Click(sender As Object, e As EventArgs) Handles closeBtn.Click
        Await Login.KeyAuthApp.logout()
        Environment.Exit(0)
    End Sub

    ' ===================== Minimize Button =====================
    Private Sub minBtn_Click(sender As Object, e As EventArgs) Handles minBtn.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    ' ===================== Download File =====================
    Private Async Sub downloadFileBtn_Click(sender As Object, e As EventArgs) Handles downloadFileBtn.Click
        Dim result As Byte() = Await Login.KeyAuthApp.download("")
        If Not Login.KeyAuthApp.response.success Then
            Console.WriteLine(vbLf & " Status: " & Login.KeyAuthApp.response.message)
            Thread.Sleep(2500)
            Environment.Exit(0)
        Else
            File.WriteAllBytes(filePathField.Text & "\" & fileExtensionField.Text, result)
        End If
    End Sub

    ' ===================== Enable 2FA =====================
    Private Async Sub enableTfaBtn_Click(sender As Object, e As EventArgs) Handles enableTfaBtn.Click
        Dim code As String = If(String.IsNullOrEmpty(tfaField.Text), Nothing, tfaField.Text)
        Await Login.KeyAuthApp.enable2fa(code)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Disable 2FA =====================
    Private Async Sub disableTfaBtn_Click(sender As Object, e As EventArgs) Handles disableTfaBtn.Click
        Await Login.KeyAuthApp.disable2fa(tfaField.Text)
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

    ' ===================== Ban User =====================
    Private Async Sub banBtn_Click(sender As Object, e As EventArgs) Handles banBtn.Click
        Await Login.KeyAuthApp.ban("Testing ban function")
        MessageBox.Show(Login.KeyAuthApp.response.message)
    End Sub

End Class
