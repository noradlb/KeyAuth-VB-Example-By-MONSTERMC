<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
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
        Me.label8 = New System.Windows.Forms.Label()
        Me.tfaField = New System.Windows.Forms.TextBox()
        Me.minBtn = New System.Windows.Forms.Button()
        Me.closeBtn = New System.Windows.Forms.Button()
        Me.licenseBtn = New System.Windows.Forms.Button()
        Me.registerBtn = New System.Windows.Forms.Button()
        Me.loginBtn = New System.Windows.Forms.Button()
        Me.label7 = New System.Windows.Forms.Label()
        Me.label6 = New System.Windows.Forms.Label()
        Me.label5 = New System.Windows.Forms.Label()
        Me.label4 = New System.Windows.Forms.Label()
        Me.emailField = New System.Windows.Forms.TextBox()
        Me.keyField = New System.Windows.Forms.TextBox()
        Me.passwordField = New System.Windows.Forms.TextBox()
        Me.usernameField = New System.Windows.Forms.TextBox()
        Me.linkLabel2 = New System.Windows.Forms.LinkLabel()
        Me.linkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.label3 = New System.Windows.Forms.Label()
        Me.label2 = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'label8
        '
        Me.label8.AutoSize = True
        Me.label8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label8.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label8.Location = New System.Drawing.Point(475, 263)
        Me.label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label8.Name = "label8"
        Me.label8.Size = New System.Drawing.Size(180, 15)
        Me.label8.TabIndex = 116
        Me.label8.Text = "2FA (Two Factor Authentication)"
        '
        'tfaField
        '
        Me.tfaField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.tfaField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.tfaField.ForeColor = System.Drawing.Color.White
        Me.tfaField.Location = New System.Drawing.Point(478, 281)
        Me.tfaField.Name = "tfaField"
        Me.tfaField.Size = New System.Drawing.Size(286, 20)
        Me.tfaField.TabIndex = 115
        '
        'minBtn
        '
        Me.minBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.minBtn.ForeColor = System.Drawing.Color.White
        Me.minBtn.Location = New System.Drawing.Point(713, 15)
        Me.minBtn.Name = "minBtn"
        Me.minBtn.Size = New System.Drawing.Size(43, 23)
        Me.minBtn.TabIndex = 114
        Me.minBtn.Text = "-"
        Me.minBtn.UseVisualStyleBackColor = True
        '
        'closeBtn
        '
        Me.closeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.closeBtn.ForeColor = System.Drawing.Color.White
        Me.closeBtn.Location = New System.Drawing.Point(762, 15)
        Me.closeBtn.Name = "closeBtn"
        Me.closeBtn.Size = New System.Drawing.Size(43, 23)
        Me.closeBtn.TabIndex = 113
        Me.closeBtn.Text = "X"
        Me.closeBtn.UseVisualStyleBackColor = True
        '
        'licenseBtn
        '
        Me.licenseBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.licenseBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.licenseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.licenseBtn.ForeColor = System.Drawing.Color.White
        Me.licenseBtn.Location = New System.Drawing.Point(478, 377)
        Me.licenseBtn.Name = "licenseBtn"
        Me.licenseBtn.Size = New System.Drawing.Size(286, 23)
        Me.licenseBtn.TabIndex = 112
        Me.licenseBtn.Text = "License Log In/Register"
        Me.licenseBtn.UseVisualStyleBackColor = False
        '
        'registerBtn
        '
        Me.registerBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.registerBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.registerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.registerBtn.ForeColor = System.Drawing.Color.White
        Me.registerBtn.Location = New System.Drawing.Point(478, 348)
        Me.registerBtn.Name = "registerBtn"
        Me.registerBtn.Size = New System.Drawing.Size(286, 23)
        Me.registerBtn.TabIndex = 111
        Me.registerBtn.Text = "Register"
        Me.registerBtn.UseVisualStyleBackColor = False
        '
        'loginBtn
        '
        Me.loginBtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.loginBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.loginBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.loginBtn.ForeColor = System.Drawing.Color.White
        Me.loginBtn.Location = New System.Drawing.Point(478, 319)
        Me.loginBtn.Name = "loginBtn"
        Me.loginBtn.Size = New System.Drawing.Size(286, 23)
        Me.loginBtn.TabIndex = 110
        Me.loginBtn.Text = "Log In"
        Me.loginBtn.UseVisualStyleBackColor = False
        '
        'label7
        '
        Me.label7.AutoSize = True
        Me.label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label7.Location = New System.Drawing.Point(475, 215)
        Me.label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label7.Name = "label7"
        Me.label7.Size = New System.Drawing.Size(40, 15)
        Me.label7.TabIndex = 109
        Me.label7.Text = "Email:"
        '
        'label6
        '
        Me.label6.AutoSize = True
        Me.label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label6.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label6.Location = New System.Drawing.Point(478, 170)
        Me.label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(48, 15)
        Me.label6.TabIndex = 108
        Me.label6.Text = "License:"
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label5.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label5.Location = New System.Drawing.Point(478, 125)
        Me.label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(62, 15)
        Me.label5.TabIndex = 107
        Me.label5.Text = "Password:"
        '
        'label4
        '
        Me.label4.AutoSize = True
        Me.label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label4.Location = New System.Drawing.Point(478, 80)
        Me.label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(65, 15)
        Me.label4.TabIndex = 106
        Me.label4.Text = "Username:"
        '
        'emailField
        '
        Me.emailField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.emailField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.emailField.ForeColor = System.Drawing.Color.White
        Me.emailField.Location = New System.Drawing.Point(478, 233)
        Me.emailField.Name = "emailField"
        Me.emailField.Size = New System.Drawing.Size(286, 20)
        Me.emailField.TabIndex = 105
        '
        'keyField
        '
        Me.keyField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.keyField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.keyField.ForeColor = System.Drawing.Color.White
        Me.keyField.Location = New System.Drawing.Point(478, 188)
        Me.keyField.Name = "keyField"
        Me.keyField.Size = New System.Drawing.Size(286, 20)
        Me.keyField.TabIndex = 104
        '
        'passwordField
        '
        Me.passwordField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.passwordField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.passwordField.ForeColor = System.Drawing.Color.White
        Me.passwordField.Location = New System.Drawing.Point(481, 143)
        Me.passwordField.Name = "passwordField"
        Me.passwordField.Size = New System.Drawing.Size(286, 20)
        Me.passwordField.TabIndex = 103
        '
        'usernameField
        '
        Me.usernameField.BackColor = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(29, Byte), Integer), CType(CType(39, Byte), Integer))
        Me.usernameField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.usernameField.ForeColor = System.Drawing.Color.White
        Me.usernameField.Location = New System.Drawing.Point(481, 98)
        Me.usernameField.Name = "usernameField"
        Me.usernameField.Size = New System.Drawing.Size(286, 20)
        Me.usernameField.TabIndex = 102
        '
        'linkLabel2
        '
        Me.linkLabel2.AutoSize = True
        Me.linkLabel2.LinkColor = System.Drawing.Color.DodgerBlue
        Me.linkLabel2.Location = New System.Drawing.Point(713, 423)
        Me.linkLabel2.Name = "linkLabel2"
        Me.linkLabel2.Size = New System.Drawing.Size(54, 13)
        Me.linkLabel2.TabIndex = 101
        Me.linkLabel2.TabStop = True
        Me.linkLabel2.Text = "Upgrade?"
        '
        'linkLabel1
        '
        Me.linkLabel1.AutoSize = True
        Me.linkLabel1.LinkColor = System.Drawing.Color.DodgerBlue
        Me.linkLabel1.Location = New System.Drawing.Point(478, 423)
        Me.linkLabel1.Name = "linkLabel1"
        Me.linkLabel1.Size = New System.Drawing.Size(92, 13)
        Me.linkLabel1.TabIndex = 100
        Me.linkLabel1.TabStop = True
        Me.linkLabel1.Text = "Forgot Password?"
        '
        'label3
        '
        Me.label3.AutoSize = True
        Me.label3.Font = New System.Drawing.Font("Segoe UI Semibold", 26.0!, System.Drawing.FontStyle.Bold)
        Me.label3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.label3.Location = New System.Drawing.Point(39, 183)
        Me.label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(328, 47)
        Me.label3.TabIndex = 99
        Me.label3.Text = "Official C# Example"
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.Font = New System.Drawing.Font("Segoe UI Semibold", 26.0!, System.Drawing.FontStyle.Bold)
        Me.label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(28, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.label2.Location = New System.Drawing.Point(39, 136)
        Me.label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(155, 47)
        Me.label2.TabIndex = 98
        Me.label2.Text = "KeyAuth"
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Segoe UI Light", 10.0!)
        Me.label1.ForeColor = System.Drawing.Color.White
        Me.label1.Location = New System.Drawing.Point(-4, 139)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(0, 19)
        Me.label1.TabIndex = 97
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.label8)
        Me.Controls.Add(Me.tfaField)
        Me.Controls.Add(Me.minBtn)
        Me.Controls.Add(Me.closeBtn)
        Me.Controls.Add(Me.licenseBtn)
        Me.Controls.Add(Me.registerBtn)
        Me.Controls.Add(Me.loginBtn)
        Me.Controls.Add(Me.label7)
        Me.Controls.Add(Me.label6)
        Me.Controls.Add(Me.label5)
        Me.Controls.Add(Me.label4)
        Me.Controls.Add(Me.emailField)
        Me.Controls.Add(Me.keyField)
        Me.Controls.Add(Me.passwordField)
        Me.Controls.Add(Me.usernameField)
        Me.Controls.Add(Me.linkLabel2)
        Me.Controls.Add(Me.linkLabel1)
        Me.Controls.Add(Me.label3)
        Me.Controls.Add(Me.label2)
        Me.Controls.Add(Me.label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Login"
        Me.Text = "Login"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Private WithEvents label8 As Label
    Private WithEvents tfaField As TextBox
    Private WithEvents minBtn As Button
    Private WithEvents closeBtn As Button
    Private WithEvents licenseBtn As Button
    Private WithEvents registerBtn As Button
    Private WithEvents loginBtn As Button
    Private WithEvents label7 As Label
    Private WithEvents label6 As Label
    Private WithEvents label5 As Label
    Private WithEvents label4 As Label
    Private WithEvents emailField As TextBox
    Private WithEvents keyField As TextBox
    Private WithEvents passwordField As TextBox
    Private WithEvents usernameField As TextBox
    Private WithEvents linkLabel2 As LinkLabel
    Private WithEvents linkLabel1 As LinkLabel
    Private WithEvents label3 As Label
    Private WithEvents label2 As Label
    Private WithEvents label1 As Label
End Class
