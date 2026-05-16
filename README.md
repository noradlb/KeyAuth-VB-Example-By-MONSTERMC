# KeyAuth-VB-Example-By-MONSTERMC
KeyAuth VB Example By MONSTERMC

# KeyAuth VB.NET Example — By MONSTERMC

> Official VB.NET Windows Forms example for [KeyAuth](https://keyauth.cc) license management system.  
> Ported from the original C# example to VB.NET with full feature support.

---

## 📋 Table of Contents

- [About](#about)
- [Features](#features)
- [Requirements](#requirements)
- [Project Structure](#project-structure)
- [Setup](#setup)
- [KeyAuthApp Instance](#keyauthapp-instance)
- [Functions Reference](#functions-reference)
- [Controls Reference](#controls-reference)
- [License](#license)

---

## About

This is a **VB.NET Windows Forms** implementation of the KeyAuth API.  
It allows developers to integrate license key management, user authentication, and many other features into their VB.NET applications using the [KeyAuth](https://keyauth.cc) platform.

Originally written in C# — converted and maintained for VB.NET by **MONSTERMC**.

---

## ✨ Features

| Feature | Description |
|---|---|
| 🔐 Login | Authenticate users with username & password |
| 📝 Register | Create new accounts with license key |
| 🔑 License Login | Login using license key only |
| 🔄 Auto Update | Automatic version checking and update |
| 💬 Chat | Send and receive messages in real-time |
| 📊 User Data | Display username, HWID, IP, subscription info |
| 🌐 Webhooks | Send secure webhook requests |
| 📁 File Download | Secure file download via KeyAuth proxy |
| 🔒 2FA | Enable / Disable two-factor authentication |
| 📌 Variables | Get and set user/global variables |
| 🚫 Ban | Ban the current logged-in user |
| 🖱️ Draggable Window | Borderless form drag support |
| ✅ Ed25519 | Signature verification for all API responses |

---

## ⚙️ Requirements

- **Visual Studio** 2019 or later
- **.NET Framework** 4.8
- **VB.NET** Windows Forms project
- A [KeyAuth](https://keyauth.cc) account with an application set up

---

## 📁 Project Structure

```
📦 KeyAuth-VB-Example
 ┣ 📄 KeyAuth.vb          — Main API class (all KeyAuth functions)
 ┣ 📄 Ed25519.vb          — Ed25519 signature verification
 ┣ 📄 Drag.vb             — Borderless window drag helper
 ┣ 📄 Login.vb            — Login form logic
 ┣ 📄 Login.Designer.vb   — Login form UI (auto-generated)
 ┣ 📄 Main.vb             — Main form logic (post-login)
 ┣ 📄 Main.Designer.vb    — Main form UI (auto-generated)
 ┗ 📄 README.md
```

---

## 🚀 Setup

**1.** Clone or download the repository

**2.** Open the solution in Visual Studio

**3.** In `Login.vb`, update your application credentials:

```vb
Public Shared KeyAuthApp As New api(
    name:="Your App Name",       ' Application name from KeyAuth dashboard
    ownerid:="Your OwnerID",     ' Your OwnerID from account settings
    version:="1.0"               ' Must match the version in KeyAuth dashboard
)
```

**4.** Build and run the project

> ⚠️ The `ownerid` must be exactly **10 characters** or the application will not start.

---

## 🔧 KeyAuthApp Instance Definition

```vb
Public Shared KeyAuthApp As New api(
    name:="AppName",
    ownerid:="OwnerID",
    version:="1.0",
    path:="C:\token.txt"   ' Optional: token file path
)
```

| Parameter | Required | Description |
|---|---|---|
| `name` | ✅ | Your application name on KeyAuth |
| `ownerid` | ✅ | Your account OwnerID (10 characters) |
| `version` | ✅ | App version — must match dashboard |
| `path` | ❌ | Optional path for token file |

---

## 📖 Functions Reference

### Initialization
```vb
Await KeyAuthApp.init()
```

### Login
```vb
Await KeyAuthApp.login(username, password)
Await KeyAuthApp.login(username, password, twoFactorCode)
```

### Register
```vb
Await KeyAuthApp.register(username, password, licenseKey)
Await KeyAuthApp.register(username, password, licenseKey, email)
```

### License Only Login
```vb
Await KeyAuthApp.license(licenseKey)
Await KeyAuthApp.license(licenseKey, twoFactorCode)
```

### Logout
```vb
Await KeyAuthApp.logout()
```

### Forgot Password
```vb
Await KeyAuthApp.forgot(username, email)
```

### Upgrade User
```vb
Await KeyAuthApp.upgrade(username, licenseKey)
```

### Check Session
```vb
Await KeyAuthApp.check()
```

### Variables
```vb
' Global variable (read-only)
Dim value As String = Await KeyAuthApp.var("variableID")

' User variable (read)
Await KeyAuthApp.getvar("variableName")

' User variable (write)
Await KeyAuthApp.setvar("variableName", "value")
```

### Chat
```vb
' Get messages
Dim messages = Await KeyAuthApp.chatget("channelName")

' Send message
Await KeyAuthApp.chatsend("message", "channelName")
```

### File Download
```vb
Dim fileBytes As Byte() = Await KeyAuthApp.download("fileID")
```

### Webhook
```vb
Await KeyAuthApp.webhook("webhookID", "params")
Await KeyAuthApp.webhook("webhookID", "params", "body", "contentType")
```

### Logging
```vb
Await KeyAuthApp.log("message")
```

### 2FA
```vb
' Enable
Await KeyAuthApp.enable2fa()         ' Step 1: get secret
Await KeyAuthApp.enable2fa(code)     ' Step 2: confirm

' Disable
Await KeyAuthApp.disable2fa(code)
```

### Ban
```vb
Await KeyAuthApp.ban("reason")
```

### Check Response
```vb
If KeyAuthApp.response.success Then
    ' success
End If
MessageBox.Show(KeyAuthApp.response.message)
```

### User Data
```vb
Login.KeyAuthApp.user_data.username
Login.KeyAuthApp.user_data.ip
Login.KeyAuthApp.user_data.hwid
Login.KeyAuthApp.user_data.CreationDate
Login.KeyAuthApp.user_data.LastLoginDate
Login.KeyAuthApp.user_data.subscriptions(0).key
Login.KeyAuthApp.user_data.subscriptions(0).subscription
Login.KeyAuthApp.user_data.subscriptions(0).expiration
Login.KeyAuthApp.expirydaysleft()
```

### Check Subscription
```vb
' In Login.vb
If Login.SubExist("SubName") Then
    ' user has this subscription
End If

' In Main.vb
If Main.SubExist("SubName", Login.KeyAuthApp.user_data.subscriptions.Count) Then
    ' user has this subscription
End If
```

---

## 🖥️ Controls Reference

### Login Form Controls

| Control Name | Type | Purpose |
|---|---|---|
| `usernameField` | TextBox | Username input |
| `passwordField` | TextBox | Password input |
| `keyField` | TextBox | License key input |
| `emailField` | TextBox | Email input |
| `tfaField` | TextBox | 2FA code input |
| `loginBtn` | Button | Login |
| `registerBtn` | Button | Register |
| `licenseBtn` | Button | License login |
| `closeBtn` | Button | Close app |
| `minBtn` | Button | Minimize |
| `linkLabel1` | LinkLabel | Forgot password |
| `linkLabel2` | LinkLabel | Upgrade key |

### Main Form Controls

| Control Name | Type | Purpose |
|---|---|---|
| `userDataField` | ListBox | Display user info |
| `onlineUsersField` | ListBox | Online users list |
| `chatroomGrid` | DataGridView | Chat messages (3 columns: Author, Message, Time) |
| `timer1` | Timer | Auto-refresh chat every 15 seconds |
| `webhookID` | TextBox | Webhook ID |
| `webhookBaseURL` | TextBox | Webhook params |
| `varField` | TextBox | Variable name |
| `varDataField` | TextBox | Variable value |
| `logDataField` | TextBox | Log message |
| `globalVariableField` | TextBox | Global variable ID |
| `chatMsgField` | TextBox | Chat message input |
| `filePathField` | TextBox | Download file path |
| `fileExtensionField` | TextBox | Download file name |
| `tfaField` | TextBox | 2FA code |
| `sendWebhookBtn` | Button | Send webhook |
| `setUserVarBtn` | Button | Set user variable |
| `fetchUserVarBtn` | Button | Get user variable |
| `sendLogDataBtn` | Button | Send log |
| `checkSessionBtn` | Button | Check session |
| `fetchGlobalVariableBtn` | Button | Get global variable |
| `sendMsgBtn` | Button | Send chat message |
| `downloadFileBtn` | Button | Download file |
| `enableTfaBtn` | Button | Enable 2FA |
| `disableTfaBtn` | Button | Disable 2FA |
| `banBtn` | Button | Ban user |
| `closeBtn` | Button | Logout & close |
| `minBtn` | Button | Minimize |

---

## 📜 License

This project is open-source and free to use.  
Based on the official [KeyAuth C# Example](https://github.com/KeyAuth/KeyAuth-CSHARP-Example).

---

<div align="center">

Made with ❤️ by **MONSTERMC**  
[YouTube](https://www.youtube.com/@monstermc12/videos) • [KeyAuth](https://keyauth.cc)

</div>
