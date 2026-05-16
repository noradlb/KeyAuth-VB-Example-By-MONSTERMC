<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Main
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.banBtn = New System.Windows.Forms.Button()
        Me.disableTfaBtn = New System.Windows.Forms.Button()
        Me.label11 = New System.Windows.Forms.Label()
        Me.tfaField = New System.Windows.Forms.TextBox()
        Me.enableTfaBtn = New System.Windows.Forms.Button()
        Me.label10 = New System.Windows.Forms.Label()
        Me.fileExtensionField = New System.Windows.Forms.TextBox()
        Me.label9 = New System.Windows.Forms.Label()
        Me.filePathField = New System.Windows.Forms.TextBox()
        Me.downloadFileBtn = New System.Windows.Forms.Button()
        Me.minBtn = New System.Windows.Forms.Button()
        Me.closeBtn = New System.Windows.Forms.Button()
        Me.label8 = New System.Windows.Forms.Label()
        Me.label7 = New System.Windows.Forms.Label()
        Me.webhookBaseURL = New System.Windows.Forms.TextBox()
        Me.webhookID = New System.Windows.Forms.TextBox()
        Me.sendWebhookBtn = New System.Windows.Forms.Button()
        Me.label6 = New System.Windows.Forms.Label()
        Me.label5 = New System.Windows.Forms.Label()
        Me.label3 = New System.Windows.Forms.Label()
        Me.label4 = New System.Windows.Forms.Label()
        Me.varDataField = New System.Windows.Forms.TextBox()
        Me.varField = New System.Windows.Forms.TextBox()
        Me.fetchUserVarBtn = New System.Windows.Forms.Button()
        Me.setUserVarBtn = New System.Windows.Forms.Button()
        Me.globalVariableField = New System.Windows.Forms.TextBox()
        Me.fetchGlobalVariableBtn = New System.Windows.Forms.Button()
        Me.checkSessionBtn = New System.Windows.Forms.Button()
        Me.sendLogDataBtn = New System.Windows.Forms.Button()
        Me.logDataField = New System.Windows.Forms.TextBox()
        Me.sendMsgBtn = New System.Windows.Forms.Button()
        Me.timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Sender = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.chatMsgField = New System.Windows.Forms.TextBox()
        Me.chatroomGrid = New System.Windows.Forms.DataGridView()
        Me.Message = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Time = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.onlineUsersField = New System.Windows.Forms.ListBox()
        Me.userDataField = New System.Windows.Forms.ListBox()
        Me.label2 = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        CType(Me.chatroomGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'banBtn
        '
        Me.banBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.banBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.banBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.banBtn.ForeColor = System.Drawing.Color.White
        Me.banBtn.Location = New System.Drawing.Point(396, 414)
        Me.banBtn.Name = "banBtn"
        Me.banBtn.Size = New System.Drawing.Size(323, 30)
        Me.banBtn.TabIndex = 139
        Me.banBtn.Text = "Ban Account"
        Me.banBtn.UseVisualStyleBackColor = False
        '
        'disableTfaBtn
        '
        Me.disableTfaBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.disableTfaBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.disableTfaBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.disableTfaBtn.ForeColor = System.Drawing.Color.White
        Me.disableTfaBtn.Location = New System.Drawing.Point(564, 347)
        Me.disableTfaBtn.Name = "disableTfaBtn"
        Me.disableTfaBtn.Size = New System.Drawing.Size(155, 30)
        Me.disableTfaBtn.TabIndex = 138
        Me.disableTfaBtn.Text = "Disable"
        Me.disableTfaBtn.UseVisualStyleBackColor = False
        '
        'label11
        '
        Me.label11.AutoSize = True
        Me.label11.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label11.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label11.Location = New System.Drawing.Point(393, 303)
        Me.label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label11.Name = "label11"
        Me.label11.Size = New System.Drawing.Size(180, 15)
        Me.label11.TabIndex = 137
        Me.label11.Text = "2FA (Two Factor Authentication)"
        '
        'tfaField
        '
        Me.tfaField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.tfaField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tfaField.ForeColor = System.Drawing.Color.White
        Me.tfaField.Location = New System.Drawing.Point(396, 321)
        Me.tfaField.Name = "tfaField"
        Me.tfaField.Size = New System.Drawing.Size(323, 20)
        Me.tfaField.TabIndex = 136
        '
        'enableTfaBtn
        '
        Me.enableTfaBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.enableTfaBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.enableTfaBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.enableTfaBtn.ForeColor = System.Drawing.Color.White
        Me.enableTfaBtn.Location = New System.Drawing.Point(396, 347)
        Me.enableTfaBtn.Name = "enableTfaBtn"
        Me.enableTfaBtn.Size = New System.Drawing.Size(155, 30)
        Me.enableTfaBtn.TabIndex = 135
        Me.enableTfaBtn.Text = "Enable"
        Me.enableTfaBtn.UseVisualStyleBackColor = False
        '
        'label10
        '
        Me.label10.AutoSize = True
        Me.label10.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label10.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label10.Location = New System.Drawing.Point(393, 190)
        Me.label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label10.Name = "label10"
        Me.label10.Size = New System.Drawing.Size(117, 15)
        Me.label10.TabIndex = 134
        Me.label10.Text = "File Name/Extension"
        '
        'fileExtensionField
        '
        Me.fileExtensionField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.fileExtensionField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.fileExtensionField.ForeColor = System.Drawing.Color.White
        Me.fileExtensionField.Location = New System.Drawing.Point(396, 208)
        Me.fileExtensionField.Name = "fileExtensionField"
        Me.fileExtensionField.Size = New System.Drawing.Size(323, 20)
        Me.fileExtensionField.TabIndex = 133
        '
        'label9
        '
        Me.label9.AutoSize = True
        Me.label9.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label9.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label9.Location = New System.Drawing.Point(393, 141)
        Me.label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label9.Name = "label9"
        Me.label9.Size = New System.Drawing.Size(53, 15)
        Me.label9.TabIndex = 132
        Me.label9.Text = "File Path"
        '
        'filePathField
        '
        Me.filePathField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.filePathField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.filePathField.ForeColor = System.Drawing.Color.White
        Me.filePathField.Location = New System.Drawing.Point(396, 159)
        Me.filePathField.Name = "filePathField"
        Me.filePathField.Size = New System.Drawing.Size(323, 20)
        Me.filePathField.TabIndex = 131
        '
        'downloadFileBtn
        '
        Me.downloadFileBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.downloadFileBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.downloadFileBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.downloadFileBtn.ForeColor = System.Drawing.Color.White
        Me.downloadFileBtn.Location = New System.Drawing.Point(396, 234)
        Me.downloadFileBtn.Name = "downloadFileBtn"
        Me.downloadFileBtn.Size = New System.Drawing.Size(323, 30)
        Me.downloadFileBtn.TabIndex = 130
        Me.downloadFileBtn.Text = "Download File"
        Me.downloadFileBtn.UseVisualStyleBackColor = False
        '
        'minBtn
        '
        Me.minBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.minBtn.ForeColor = System.Drawing.Color.White
        Me.minBtn.Location = New System.Drawing.Point(1121, 7)
        Me.minBtn.Name = "minBtn"
        Me.minBtn.Size = New System.Drawing.Size(43, 23)
        Me.minBtn.TabIndex = 129
        Me.minBtn.Text = "-"
        Me.minBtn.UseVisualStyleBackColor = True
        '
        'closeBtn
        '
        Me.closeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.closeBtn.ForeColor = System.Drawing.Color.White
        Me.closeBtn.Location = New System.Drawing.Point(1170, 7)
        Me.closeBtn.Name = "closeBtn"
        Me.closeBtn.Size = New System.Drawing.Size(43, 23)
        Me.closeBtn.TabIndex = 128
        Me.closeBtn.Text = "X"
        Me.closeBtn.UseVisualStyleBackColor = True
        '
        'label8
        '
        Me.label8.AutoSize = True
        Me.label8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label8.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label8.Location = New System.Drawing.Point(129, 39)
        Me.label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label8.Name = "label8"
        Me.label8.Size = New System.Drawing.Size(115, 15)
        Me.label8.TabIndex = 127
        Me.label8.Text = "Webhook Base Link:"
        '
        'label7
        '
        Me.label7.AutoSize = True
        Me.label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label7.Location = New System.Drawing.Point(23, 37)
        Me.label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label7.Name = "label7"
        Me.label7.Size = New System.Drawing.Size(77, 15)
        Me.label7.TabIndex = 126
        Me.label7.Text = "Webhook ID:"
        '
        'webhookBaseURL
        '
        Me.webhookBaseURL.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.webhookBaseURL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.webhookBaseURL.ForeColor = System.Drawing.Color.White
        Me.webhookBaseURL.Location = New System.Drawing.Point(130, 55)
        Me.webhookBaseURL.Name = "webhookBaseURL"
        Me.webhookBaseURL.Size = New System.Drawing.Size(219, 20)
        Me.webhookBaseURL.TabIndex = 125
        '
        'webhookID
        '
        Me.webhookID.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.webhookID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.webhookID.ForeColor = System.Drawing.Color.White
        Me.webhookID.Location = New System.Drawing.Point(26, 55)
        Me.webhookID.Name = "webhookID"
        Me.webhookID.Size = New System.Drawing.Size(98, 20)
        Me.webhookID.TabIndex = 124
        '
        'sendWebhookBtn
        '
        Me.sendWebhookBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.sendWebhookBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.sendWebhookBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.sendWebhookBtn.ForeColor = System.Drawing.Color.White
        Me.sendWebhookBtn.Location = New System.Drawing.Point(26, 81)
        Me.sendWebhookBtn.Name = "sendWebhookBtn"
        Me.sendWebhookBtn.Size = New System.Drawing.Size(323, 30)
        Me.sendWebhookBtn.TabIndex = 123
        Me.sendWebhookBtn.Text = "Send Webhook"
        Me.sendWebhookBtn.UseVisualStyleBackColor = False
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label6.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label6.Location = New System.Drawing.Point(393, 37)
        Me.label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(130, 15)
        Me.label6.TabIndex = 122
        Me.label6.Text = "Global Variable Name:"
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label5.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label5.Location = New System.Drawing.Point(17, 303)
        Me.label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(119, 15)
        Me.label5.TabIndex = 121
        Me.label5.Text = "Data To Send In Log:"
        '
        'label3
        '
        Me.label3.AutoSize = True
        Me.label3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label3.Location = New System.Drawing.Point(23, 190)
        Me.label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(210, 15)
        Me.label3.TabIndex = 120
        Me.label3.Text = "User Variable Data: (For Setting Only)"
        '
        'label4
        '
        Me.label4.AutoSize = True
        Me.label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label4.Location = New System.Drawing.Point(23, 141)
        Me.label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(119, 15)
        Me.label4.TabIndex = 119
        Me.label4.Text = "User Variable Name:"
        '
        'varDataField
        '
        Me.varDataField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.varDataField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.varDataField.ForeColor = System.Drawing.Color.White
        Me.varDataField.Location = New System.Drawing.Point(26, 208)
        Me.varDataField.Name = "varDataField"
        Me.varDataField.Size = New System.Drawing.Size(323, 20)
        Me.varDataField.TabIndex = 118
        '
        'varField
        '
        Me.varField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.varField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.varField.ForeColor = System.Drawing.Color.White
        Me.varField.Location = New System.Drawing.Point(26, 159)
        Me.varField.Name = "varField"
        Me.varField.Size = New System.Drawing.Size(323, 20)
        Me.varField.TabIndex = 117
        '
        'fetchUserVarBtn
        '
        Me.fetchUserVarBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.fetchUserVarBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.fetchUserVarBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.fetchUserVarBtn.ForeColor = System.Drawing.Color.White
        Me.fetchUserVarBtn.Location = New System.Drawing.Point(194, 234)
        Me.fetchUserVarBtn.Name = "fetchUserVarBtn"
        Me.fetchUserVarBtn.Size = New System.Drawing.Size(155, 30)
        Me.fetchUserVarBtn.TabIndex = 116
        Me.fetchUserVarBtn.Text = "Fetch User Variable"
        Me.fetchUserVarBtn.UseVisualStyleBackColor = False
        '
        'setUserVarBtn
        '
        Me.setUserVarBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.setUserVarBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.setUserVarBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.setUserVarBtn.ForeColor = System.Drawing.Color.White
        Me.setUserVarBtn.Location = New System.Drawing.Point(26, 234)
        Me.setUserVarBtn.Name = "setUserVarBtn"
        Me.setUserVarBtn.Size = New System.Drawing.Size(155, 30)
        Me.setUserVarBtn.TabIndex = 115
        Me.setUserVarBtn.Text = "Set User Variable"
        Me.setUserVarBtn.UseVisualStyleBackColor = False
        '
        'globalVariableField
        '
        Me.globalVariableField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.globalVariableField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.globalVariableField.ForeColor = System.Drawing.Color.White
        Me.globalVariableField.Location = New System.Drawing.Point(396, 55)
        Me.globalVariableField.Name = "globalVariableField"
        Me.globalVariableField.Size = New System.Drawing.Size(323, 20)
        Me.globalVariableField.TabIndex = 114
        '
        'fetchGlobalVariableBtn
        '
        Me.fetchGlobalVariableBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.fetchGlobalVariableBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.fetchGlobalVariableBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.fetchGlobalVariableBtn.ForeColor = System.Drawing.Color.White
        Me.fetchGlobalVariableBtn.Location = New System.Drawing.Point(396, 81)
        Me.fetchGlobalVariableBtn.Name = "fetchGlobalVariableBtn"
        Me.fetchGlobalVariableBtn.Size = New System.Drawing.Size(323, 30)
        Me.fetchGlobalVariableBtn.TabIndex = 113
        Me.fetchGlobalVariableBtn.Text = "Fetch Global Variable"
        Me.fetchGlobalVariableBtn.UseVisualStyleBackColor = False
        '
        'checkSessionBtn
        '
        Me.checkSessionBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.checkSessionBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.checkSessionBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.checkSessionBtn.ForeColor = System.Drawing.Color.White
        Me.checkSessionBtn.Location = New System.Drawing.Point(20, 414)
        Me.checkSessionBtn.Name = "checkSessionBtn"
        Me.checkSessionBtn.Size = New System.Drawing.Size(323, 30)
        Me.checkSessionBtn.TabIndex = 112
        Me.checkSessionBtn.Text = "Check Session"
        Me.checkSessionBtn.UseVisualStyleBackColor = False
        '
        'sendLogDataBtn
        '
        Me.sendLogDataBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.sendLogDataBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.sendLogDataBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.sendLogDataBtn.ForeColor = System.Drawing.Color.White
        Me.sendLogDataBtn.Location = New System.Drawing.Point(20, 347)
        Me.sendLogDataBtn.Name = "sendLogDataBtn"
        Me.sendLogDataBtn.Size = New System.Drawing.Size(323, 30)
        Me.sendLogDataBtn.TabIndex = 111
        Me.sendLogDataBtn.Text = "Send Log"
        Me.sendLogDataBtn.UseVisualStyleBackColor = False
        '
        'logDataField
        '
        Me.logDataField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.logDataField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.logDataField.ForeColor = System.Drawing.Color.White
        Me.logDataField.Location = New System.Drawing.Point(20, 321)
        Me.logDataField.Name = "logDataField"
        Me.logDataField.Size = New System.Drawing.Size(323, 20)
        Me.logDataField.TabIndex = 110
        '
        'sendMsgBtn
        '
        Me.sendMsgBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.sendMsgBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.sendMsgBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.sendMsgBtn.ForeColor = System.Drawing.Color.White
        Me.sendMsgBtn.Location = New System.Drawing.Point(1119, 554)
        Me.sendMsgBtn.Name = "sendMsgBtn"
        Me.sendMsgBtn.Size = New System.Drawing.Size(94, 36)
        Me.sendMsgBtn.TabIndex = 109
        Me.sendMsgBtn.Text = "Send"
        Me.sendMsgBtn.UseVisualStyleBackColor = False
        '
        'timer1
        '
        Me.timer1.Interval = 1
        '
        'Sender
        '
        Me.Sender.HeaderText = "Sender"
        Me.Sender.Name = "Sender"
        Me.Sender.ReadOnly = True
        '
        'chatMsgField
        '
        Me.chatMsgField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.chatMsgField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.chatMsgField.Location = New System.Drawing.Point(761, 564)
        Me.chatMsgField.Name = "chatMsgField"
        Me.chatMsgField.Size = New System.Drawing.Size(352, 20)
        Me.chatMsgField.TabIndex = 108
        '
        'chatroomGrid
        '
        Me.chatroomGrid.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.chatroomGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.chatroomGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Sender, Me.Message, Me.Time})
        Me.chatroomGrid.GridColor = System.Drawing.Color.DodgerBlue
        Me.chatroomGrid.Location = New System.Drawing.Point(761, 39)
        Me.chatroomGrid.Name = "chatroomGrid"
        Me.chatroomGrid.ReadOnly = True
        Me.chatroomGrid.Size = New System.Drawing.Size(452, 509)
        Me.chatroomGrid.TabIndex = 107
        '
        'Message
        '
        Me.Message.HeaderText = "Message"
        Me.Message.Name = "Message"
        Me.Message.ReadOnly = True
        Me.Message.Width = 200
        '
        'Time
        '
        Me.Time.HeaderText = "Time"
        Me.Time.Name = "Time"
        Me.Time.ReadOnly = True
        '
        'onlineUsersField
        '
        Me.onlineUsersField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.onlineUsersField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.onlineUsersField.ForeColor = System.Drawing.Color.White
        Me.onlineUsersField.FormattingEnabled = True
        Me.onlineUsersField.Items.AddRange(New Object() {"Online Users:", ""})
        Me.onlineUsersField.Location = New System.Drawing.Point(20, 478)
        Me.onlineUsersField.Name = "onlineUsersField"
        Me.onlineUsersField.Size = New System.Drawing.Size(329, 106)
        Me.onlineUsersField.TabIndex = 106
        '
        'userDataField
        '
        Me.userDataField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.userDataField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.userDataField.ForeColor = System.Drawing.Color.White
        Me.userDataField.FormattingEnabled = True
        Me.userDataField.Location = New System.Drawing.Point(396, 478)
        Me.userDataField.Name = "userDataField"
        Me.userDataField.Size = New System.Drawing.Size(323, 106)
        Me.userDataField.TabIndex = 105
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.label2.Location = New System.Drawing.Point(16, 11)
        Me.label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(190, 19)
        Me.label2.TabIndex = 104
        Me.label2.Text = "KeyAuth Official C# Example"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Segoe UI Light", 10.0!)
        Me.label1.ForeColor = System.Drawing.Color.White
        Me.label1.Location = New System.Drawing.Point(5, 136)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(0, 19)
        Me.label1.TabIndex = 103
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1219, 596)
        Me.Controls.Add(Me.banBtn)
        Me.Controls.Add(Me.disableTfaBtn)
        Me.Controls.Add(Me.label11)
        Me.Controls.Add(Me.tfaField)
        Me.Controls.Add(Me.enableTfaBtn)
        Me.Controls.Add(Me.label10)
        Me.Controls.Add(Me.fileExtensionField)
        Me.Controls.Add(Me.label9)
        Me.Controls.Add(Me.filePathField)
        Me.Controls.Add(Me.downloadFileBtn)
        Me.Controls.Add(Me.minBtn)
        Me.Controls.Add(Me.closeBtn)
        Me.Controls.Add(Me.label8)
        Me.Controls.Add(Me.label7)
        Me.Controls.Add(Me.webhookBaseURL)
        Me.Controls.Add(Me.webhookID)
        Me.Controls.Add(Me.sendWebhookBtn)
        Me.Controls.Add(Me.label6)
        Me.Controls.Add(Me.label5)
        Me.Controls.Add(Me.label3)
        Me.Controls.Add(Me.label4)
        Me.Controls.Add(Me.varDataField)
        Me.Controls.Add(Me.varField)
        Me.Controls.Add(Me.fetchUserVarBtn)
        Me.Controls.Add(Me.setUserVarBtn)
        Me.Controls.Add(Me.globalVariableField)
        Me.Controls.Add(Me.fetchGlobalVariableBtn)
        Me.Controls.Add(Me.checkSessionBtn)
        Me.Controls.Add(Me.sendLogDataBtn)
        Me.Controls.Add(Me.logDataField)
        Me.Controls.Add(Me.sendMsgBtn)
        Me.Controls.Add(Me.chatMsgField)
        Me.Controls.Add(Me.chatroomGrid)
        Me.Controls.Add(Me.onlineUsersField)
        Me.Controls.Add(Me.userDataField)
        Me.Controls.Add(Me.label2)
        Me.Controls.Add(Me.label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Main"
        CType(Me.chatroomGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Private WithEvents banBtn As Button
    Private WithEvents disableTfaBtn As Button
    Private WithEvents label11 As Label
    Private WithEvents tfaField As TextBox
    Private WithEvents enableTfaBtn As Button
    Private WithEvents label10 As Label
    Private WithEvents fileExtensionField As TextBox
    Private WithEvents label9 As Label
    Private WithEvents filePathField As TextBox
    Private WithEvents downloadFileBtn As Button
    Private WithEvents minBtn As Button
    Private WithEvents closeBtn As Button
    Private WithEvents label8 As Label
    Private WithEvents label7 As Label
    Private WithEvents webhookBaseURL As TextBox
    Private WithEvents webhookID As TextBox
    Private WithEvents sendWebhookBtn As Button
    Private WithEvents label6 As Label
    Private WithEvents label5 As Label
    Private WithEvents label3 As Label
    Private WithEvents label4 As Label
    Private WithEvents varDataField As TextBox
    Private WithEvents varField As TextBox
    Private WithEvents fetchUserVarBtn As Button
    Private WithEvents setUserVarBtn As Button
    Private WithEvents globalVariableField As TextBox
    Private WithEvents fetchGlobalVariableBtn As Button
    Private WithEvents checkSessionBtn As Button
    Private WithEvents sendLogDataBtn As Button
    Private WithEvents logDataField As TextBox
    Private WithEvents sendMsgBtn As Button
    Private WithEvents timer1 As Timer
    Private WithEvents Sender As DataGridViewTextBoxColumn
    Private WithEvents chatMsgField As TextBox
    Private WithEvents chatroomGrid As DataGridView
    Private WithEvents Message As DataGridViewTextBoxColumn
    Private WithEvents Time As DataGridViewTextBoxColumn
    Private WithEvents onlineUsersField As ListBox
    Private WithEvents userDataField As ListBox
    Private WithEvents label2 As Label
    Private WithEvents label1 As Label
End Class
