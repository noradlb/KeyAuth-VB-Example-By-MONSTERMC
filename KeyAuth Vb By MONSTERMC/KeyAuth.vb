Imports System
Imports System.Security.Cryptography
Imports System.Collections.Specialized
Imports System.Text
Imports System.Net
Imports System.IO
Imports System.Runtime.Serialization
Imports System.Runtime.Serialization.Json
Imports System.Diagnostics
Imports System.Security.Principal
Imports System.Collections.Generic
Imports System.Security.Cryptography.X509Certificates
Imports System.Net.Security
Imports System.Threading
Imports Cryptographic
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports System.Threading.Tasks
Imports System.Net.Http
Imports System.Linq
Imports KeyAuth_Vb_By_MONSTERMC.Cryptographic

Namespace KeyAuth

    Public Class api

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function TerminateProcess(hProcess As IntPtr, uExitCode As UInteger) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Shared Function GetCurrentProcess() As IntPtr
        End Function

        <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Auto)>
        Private Shared Function GlobalAddAtom(lpString As String) As UShort
        End Function

        <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Auto)>
        Private Shared Function GlobalFindAtom(lpString As String) As UShort
        End Function

        Public name As String
        Public ownerid As String
        Public version As String
        Public path As String
        Public seed As String

        Public Sub New(name As String, ownerid As String, version As String, Optional path As String = Nothing)
            If ownerid.Length <> 10 Then
                Process.Start("https://youtube.com/watch?v=RfDTdiBq4_o")
                Process.Start("https://keyauth.cc/app/")
                Thread.Sleep(2000)
                [error]("Application not setup correctly. Please watch the YouTube video for setup.")
                TerminateProcess(GetCurrentProcess(), 1)
            End If
            Me.name = name
            Me.ownerid = ownerid
            Me.version = version
            Me.path = path
        End Sub

#Region "Structures"
        <DataContract>
        Private Class response_structure
            <DataMember> Public Property success As Boolean
            <DataMember> Public Property newSession As Boolean
            <DataMember> Public Property sessionid As String
            <DataMember> Public Property contents As String
            <DataMember> Public Property response As String
            <DataMember> Public Property message As String
            <DataMember> Public Property ownerid As String
            <DataMember> Public Property download As String
            <DataMember(IsRequired:=False, EmitDefaultValue:=False)> Public Property info As user_data_structure
            <DataMember(IsRequired:=False, EmitDefaultValue:=False)> Public Property appinfo As app_data_structure
            <DataMember> Public Property messages As List(Of msg)
            <DataMember> Public Property users As List(Of users)
            <DataMember(Name:="2fa", IsRequired:=False, EmitDefaultValue:=False)> Public Property twoFactor As TwoFactorData
        End Class

        Public Class msg
            Public Property message As String
            Public Property author As String
            Public Property timestamp As String
        End Class

        Public Class users
            Public Property credential As String
        End Class

        <DataContract>
        Private Class user_data_structure
            <DataMember> Public Property username As String
            <DataMember> Public Property ip As String
            <DataMember> Public Property hwid As String
            <DataMember> Public Property createdate As String
            <DataMember> Public Property lastlogin As String
            <DataMember> Public Property subscriptions As List(Of Data)
        End Class

        <DataContract>
        Private Class app_data_structure
            <DataMember> Public Property numUsers As String
            <DataMember> Public Property numOnlineUsers As String
            <DataMember> Public Property numKeys As String
            <DataMember> Public Property version As String
            <DataMember> Public Property customerPanelLink As String
            <DataMember> Public Property downloadLink As String
        End Class
#End Region

        Private Shared _sessionid As String
        Private _initialized As Boolean

        Public Async Function init() As Task
            Dim random As New Random()
            Dim length As Integer = random.Next(5, 51)
            Dim sb As New StringBuilder(length)
            For i As Integer = 0 To length - 1
                Dim randomChar As Char = ChrW(random.Next(32, 127))
                sb.Append(randomChar)
            Next
            seed = sb.ToString()
            checkAtom()

            Dim values_to_upload As New NameValueCollection From {
                {"type", "init"},
                {"ver", version},
                {"hash", checksum(Process.GetCurrentProcess().MainModule.FileName)},
                {"name", name},
                {"ownerid", ownerid}
            }

            If Not String.IsNullOrEmpty(path) Then
                values_to_upload.Add("token", File.ReadAllText(path))
                values_to_upload.Add("thash", TokenHash(path))
            End If

            Dim responseStr As String = Await req(values_to_upload)

            If responseStr = "KeyAuth_Invalid" Then
                [error]("Application not found")
                TerminateProcess(GetCurrentProcess(), 1)
            End If

            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
                If json.success Then
                    _sessionid = json.sessionid
                    _initialized = True
                ElseIf json.message = "invalidver" Then
                    app_data.downloadLink = json.download
                End If
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Private atomTimer As System.Threading.Timer

        Private Sub checkAtom()
            Dim capturedSeed As String = seed
            atomTimer = New System.Threading.Timer(
                Sub(state)
                    Dim foundAtom As UShort = GlobalFindAtom(capturedSeed)
                    If foundAtom = 0 Then
                        TerminateProcess(GetCurrentProcess(), 1)
                    End If
                End Sub, Nothing, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1))
        End Sub

        Public Shared Function TokenHash(tokenPath As String) As String
            Dim sha As SHA256 = SHA256.Create()
            Try
                Using s = File.OpenRead(tokenPath)
                    Dim bytes As Byte() = sha.ComputeHash(s)
                    Return BitConverter.ToString(bytes).Replace("-", String.Empty)
                End Using
            Finally
                sha.Dispose()
            End Try
        End Function

        Public Sub CheckInit()
            If Not _initialized Then
                [error]("You must run the function KeyAuthApp.init(); first")
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Sub

        Public Function expirydaysleft() As String
            Dim dtDateTime As New DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Local)
            dtDateTime = dtDateTime.AddSeconds(Long.Parse(user_data.subscriptions(0).expiry)).ToLocalTime()
            Dim difference As TimeSpan = dtDateTime - DateTime.Now
            Return Convert.ToString(difference.Days & " Days " & difference.Hours & " Hours Left")
        End Function

        Public Shared Function UnixTimeToDateTime(unixtime As Long) As DateTime
            Dim dtDateTime As New DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Local)
            Try
                dtDateTime = dtDateTime.AddSeconds(unixtime).ToLocalTime()
            Catch
                dtDateTime = DateTime.MaxValue
            End Try
            Return dtDateTime
        End Function

        Public Async Function register(username As String, pass As String, key As String, Optional email As String = "") As Task
            CheckInit()
            Dim hwid As String = WindowsIdentity.GetCurrent().User.Value
            Dim values_to_upload As New NameValueCollection From {
                {"type", "register"},
                {"username", username},
                {"pass", pass},
                {"key", key},
                {"email", email},
                {"hwid", hwid},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                GlobalAddAtom(seed)
                GlobalAddAtom(ownerid)
                load_response_struct(json)
                If json.success Then load_user_data(json.info)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function forgot(username As String, email As String) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "forgot"},
                {"username", username},
                {"email", email},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
        End Function

        Public Async Function login(username As String, pass As String, Optional code As String = Nothing) As Task
            CheckInit()
            Dim hwid As String = WindowsIdentity.GetCurrent().User.Value
            Dim values_to_upload As New NameValueCollection From {
                {"type", "login"},
                {"username", username},
                {"pass", pass},
                {"hwid", hwid},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid},
                {"code", If(code, "")}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                GlobalAddAtom(seed)
                GlobalAddAtom(ownerid)
                load_response_struct(json)
                If json.success Then load_user_data(json.info)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function logout() As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "logout"},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Sub button(buttonName As String)
            CheckInit()
            Dim listener As New HttpListener()
            Dim output As String = "http://localhost:1337/" & buttonName & "/"
            listener.Prefixes.Add(output)
            listener.Start()
            Dim context As HttpListenerContext = listener.GetContext()
            Dim responsepp As HttpListenerResponse = context.Response
            responsepp.AddHeader("Access-Control-Allow-Methods", "GET, POST")
            responsepp.AddHeader("Access-Control-Allow-Origin", "*")
            responsepp.StatusCode = 420
            responsepp.StatusDescription = "SHEESH"
            listener.AuthenticationSchemes = AuthenticationSchemes.Negotiate
            listener.UnsafeConnectionNtlmAuthentication = True
            listener.IgnoreWriteExceptions = True
            listener.Stop()
        End Sub

        Public Async Function upgrade(username As String, key As String) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "upgrade"},
                {"username", username},
                {"key", key},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                json.success = False
                load_response_struct(json)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function license(key As String, Optional code As String = Nothing) As Task
            CheckInit()
            Dim hwid As String = WindowsIdentity.GetCurrent().User.Value
            Dim values_to_upload As New NameValueCollection From {
                {"type", "license"},
                {"key", key},
                {"hwid", hwid},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid},
                {"code", If(code, "")}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                GlobalAddAtom(seed)
                GlobalAddAtom(ownerid)
                load_response_struct(json)
                If json.success Then load_user_data(json.info)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function check() As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "check"},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function disable2fa(code As String) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "2fadisable"},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid},
                {"code", code}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
        End Function

        Public Async Function enable2fa(Optional code As String = Nothing) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "2faenable"},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid},
                {"code", If(code, "")}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
            If json.success Then
                If code Is Nothing Then
                    Clipboard.SetText(json.twoFactor.SecretCode)
                    MessageBox.Show("Your 2FA Secret Code has been copied to your clipboard!" & vbCrLf & vbCrLf & ": " & json.twoFactor.SecretCode, "2FA Secret")
                Else
                    MessageBox.Show("2FA has been successfully enabled!", "2FA Setup")
                End If
            Else
                Thread.Sleep(3000)
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function setvar(varName As String, data As String) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "setvar"},
                {"var", varName},
                {"data", data},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function getvar(varName As String) As Task(Of String)
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "getvar"},
                {"var", varName},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
                If json.success Then Return json.response
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
            Return Nothing
        End Function

        Public Async Function ban(Optional reason As String = Nothing) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "ban"},
                {"reason", If(reason, "")},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
        End Function

        Public Async Function var(varid As String) As Task(Of String)
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "var"},
                {"varid", varid},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
                If json.success Then Return json.message
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
            Return Nothing
        End Function

        Public Async Function fetchOnline() As Task(Of List(Of users))
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "fetchOnline"},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
            If json.success Then Return json.users
            Return Nothing
        End Function

        Public Async Function fetchStats() As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "fetchStats"},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
            If json.success Then load_app_data(json.appinfo)
        End Function

        Public Async Function chatget(channelname As String) As Task(Of List(Of msg))
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "chatget"},
                {"channel", channelname},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
            If json.success Then Return json.messages
            Return Nothing
        End Function

        Public Async Function chatsend(msgText As String, channelname As String) As Task(Of Boolean)
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "chatsend"},
                {"message", msgText},
                {"channel", channelname},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
            Return json.success
        End Function

        Public Async Function checkblack() As Task(Of Boolean)
            CheckInit()
            Dim hwid As String = WindowsIdentity.GetCurrent().User.Value
            Dim values_to_upload As New NameValueCollection From {
                {"type", "checkblacklist"},
                {"hwid", hwid},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
                Return json.success
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
            Return True
        End Function

        Public Async Function webhook(webid As String, param As String, Optional body As String = "", Optional conttype As String = "") As Task(Of String)
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "webhook"},
                {"webid", webid},
                {"params", param},
                {"body", body},
                {"conttype", conttype},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            If json.ownerid = ownerid Then
                load_response_struct(json)
                If json.success Then Return json.response
            Else
                TerminateProcess(GetCurrentProcess(), 1)
            End If
            Return Nothing
        End Function

        Public Async Function download(fileid As String) As Task(Of Byte())
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "file"},
                {"fileid", fileid},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
            If json.success Then Return encryption.str_to_byte_arr(json.contents)
            Return Nothing
        End Function

        Public Async Function log(message As String) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "log"},
                {"pcuser", Environment.UserName},
                {"message", message},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Await req(values_to_upload)
        End Function

        Public Async Function changeUsername(username As String) As Task
            CheckInit()
            Dim values_to_upload As New NameValueCollection From {
                {"type", "changeUsername"},
                {"newUsername", username},
                {"sessionid", _sessionid},
                {"name", name},
                {"ownerid", ownerid}
            }
            Dim responseStr As String = Await req(values_to_upload)
            Dim json = response_decoder.string_to_generic(Of response_structure)(responseStr)
            load_response_struct(json)
        End Function

        Public Shared Function checksum(filename As String) As String
            Using md = MD5.Create()
                Using fileStream = File.OpenRead(filename)
                    Dim value As Byte() = md.ComputeHash(fileStream)
                    Return BitConverter.ToString(value).Replace("-", "").ToLowerInvariant()
                End Using
            End Using
        End Function

        Public Shared Sub [error](message As String)
            Dim folder As String = "Logs"
            Dim filePath As String = System.IO.Path.Combine(folder, "ErrorLogs.txt")

            If Not Directory.Exists(folder) Then
                Directory.CreateDirectory(folder)
            End If

            If Not File.Exists(filePath) Then
                Using stream = File.Create(filePath)
                End Using
                File.AppendAllText(filePath, DateTime.Now.ToString() & " > This is the start of your error logs file")
            End If

            File.AppendAllText(filePath, DateTime.Now.ToString() & " > " & message & Environment.NewLine)
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Environment.Exit(1)
        End Sub

        Private Shared Async Function req(post_data As NameValueCollection) As Task(Of String)
            Try
                If FileCheck("keyauth.win") Then
                    [error]("File manipulation detected. Terminating process.")
                    KeyAuthLogger.LogEvent("File manipulation detected.")
                    TerminateProcess(GetCurrentProcess(), 1)
                    Return ""
                End If

                Dim formData As New List(Of KeyValuePair(Of String, String))()
                For Each key As String In post_data
                    formData.Add(New KeyValuePair(Of String, String)(key, post_data(key)))
                Next

                Dim content = New FormUrlEncodedContent(formData)

                Dim handler As New HttpClientHandler With {
                    .Proxy = Nothing,
                    .ServerCertificateCustomValidationCallback =
                        Function(request, certificate, chain, sslPolicyErrors)
                            Return assertSSL(request, certificate, chain, sslPolicyErrors)
                        End Function
                }

                Using client As New HttpClient(handler)
                    client.Timeout = TimeSpan.FromSeconds(20)
                    Dim httpResponse As HttpResponseMessage = Await client.PostAsync("https://keyauth.win/api/1.3/", content)

                    If Not httpResponse.IsSuccessStatusCode Then
                        Select Case CInt(httpResponse.StatusCode)
                            Case 429
                                [error]("You're connecting too fast to loader, slow down")
                                KeyAuthLogger.LogEvent("You're connecting too fast to loader, slow down")
                                TerminateProcess(GetCurrentProcess(), 1)
                            Case Else
                                [error]("Connection failure. Please try again, or contact us for help.")
                                KeyAuthLogger.LogEvent("Connection failure. Please try again, or contact us for help.")
                                TerminateProcess(GetCurrentProcess(), 1)
                        End Select
                        Return ""
                    End If

                    Dim raw_response As String = Await httpResponse.Content.ReadAsStringAsync()
                    Dim headers As New WebHeaderCollection()

                    Dim signatureValues As IEnumerable(Of String) = Nothing
                    If httpResponse.Headers.TryGetValues("x-signature-ed25519", signatureValues) Then
                        headers("x-signature-ed25519") = signatureValues.FirstOrDefault()
                    End If

                    Dim timeStampValues As IEnumerable(Of String) = Nothing
                    If httpResponse.Headers.TryGetValues("x-signature-timestamp", timeStampValues) Then
                        headers("x-signature-timestamp") = timeStampValues.FirstOrDefault()
                    End If

                    sigCheck(raw_response, headers, post_data.Get(0))
                    KeyAuthLogger.LogEvent(raw_response & vbLf)
                    Return raw_response
                End Using
            Catch ex As Exception
                [error]("Connection failure. Exception: " & ex.Message)
                KeyAuthLogger.LogEvent("Connection failure. Exception: " & ex.Message)
                TerminateProcess(GetCurrentProcess(), 1)
                Return ""
            End Try
        End Function

        Private Shared Function FileCheck(domain As String) As Boolean
            Try
                Dim address = Dns.GetHostAddresses(domain)
                For Each addr In address
                    If IPAddress.IsLoopback(addr) OrElse IsPrivateIP(addr) Then
                        Return True
                    End If
                Next
                Return False
            Catch
                Return True
            End Try
        End Function

        Private Shared Function IsPrivateIP(ip As IPAddress) As Boolean
            Dim bytes As Byte() = ip.GetAddressBytes()
            If bytes(0) = 10 Then Return True
            If bytes(0) = 172 AndAlso bytes(1) >= 16 AndAlso bytes(1) < 32 Then Return True
            If bytes(0) = 192 AndAlso bytes(1) = 168 Then Return True
            Return False
        End Function

        Private Shared Function assertSSL(sender As Object, certificate As X509Certificate, chain As X509Chain, sslPolicyErrors As SslPolicyErrors) As Boolean
            If (Not certificate.Issuer.Contains("Google Trust Services") AndAlso
                Not certificate.Issuer.Contains("Let's Encrypt")) OrElse
               sslPolicyErrors <> SslPolicyErrors.None Then
                [error]("SSL assertion fail, make sure you're not debugging Network.")
                KeyAuthLogger.LogEvent("SSL assertion fail.")
                Return False
            End If
            Return True
        End Function

        Private Shared Sub sigCheck(resp As String, headers As WebHeaderCollection, type As String)
            If type = "log" OrElse type = "file" OrElse type = "2faenable" OrElse type = "2fadisable" Then
                Return
            End If
            Try
                Dim signature As String = headers("x-signature-ed25519")
                Dim timestamp As String = headers("x-signature-timestamp")
                Dim unixTimestamp As Long
                If Not Long.TryParse(timestamp, unixTimestamp) Then
                    [error]("Failed to parse the timestamp from the server.")
                    TerminateProcess(GetCurrentProcess(), 1)
                End If
                Dim timestampTime As DateTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).UtcDateTime
                Dim timeDifference As TimeSpan = DateTime.UtcNow - timestampTime
                If timeDifference.TotalSeconds > 20 Then
                    [error]("Date/Time settings aren't synced on your device.")
                    TerminateProcess(GetCurrentProcess(), 1)
                End If
                Dim byteSig As Byte() = encryption.str_to_byte_arr(signature)
                Dim byteKey As Byte() = encryption.str_to_byte_arr("5586b4bc69c7a4b487e4563a4cd96afd39140f919bd31cea7d1c6a1e8439422b")
                Dim body As String = timestamp & resp
                Dim byteBody As Byte() = Encoding.Default.GetBytes(body)
                Console.Write(" Authenticating")
                Dim signatureValid As Boolean = Ed25519.CheckValid(byteSig, byteBody, byteKey)
                If Not signatureValid Then
                    [error]("Signature checksum failed. Request was tampered with or session ended.")
                    KeyAuthLogger.LogEvent(resp & vbLf)
                    TerminateProcess(GetCurrentProcess(), 1)
                End If
            Catch
                [error]("Signature checksum failed. Request was tampered with or session ended.")
                KeyAuthLogger.LogEvent(resp & vbLf)
                TerminateProcess(GetCurrentProcess(), 1)
            End Try
        End Sub

#Region "app_data"
        Public app_data As New app_data_class()

        Public Class app_data_class
            Public Property numUsers As String
            Public Property numOnlineUsers As String
            Public Property numKeys As String
            Public Property version As String
            Public Property customerPanelLink As String
            Public Property downloadLink As String
        End Class

        Private Sub load_app_data(data As app_data_structure)
            app_data.numUsers = data.numUsers
            app_data.numOnlineUsers = data.numOnlineUsers
            app_data.numKeys = data.numKeys
            app_data.version = data.version
            app_data.customerPanelLink = data.customerPanelLink
        End Sub
#End Region

#Region "user_data"
        Public user_data As New user_data_class()

        Public Class user_data_class
            Public Property username As String
            Public Property ip As String
            Public Property hwid As String
            Public Property createdate As String
            Public Property lastlogin As String
            Public Property subscriptions As List(Of Data)

            Public ReadOnly Property CreationDate As DateTime
                Get
                    Return KeyAuth.api.UnixTimeToDateTime(Long.Parse(createdate))
                End Get
            End Property

            Public ReadOnly Property LastLoginDate As DateTime
                Get
                    Return KeyAuth.api.UnixTimeToDateTime(Long.Parse(lastlogin))
                End Get
            End Property
        End Class

        Public Class Data
            Public Property subscription As String
            Public Property expiry As String
            Public Property timeleft As String
            Public Property key As String

            Public ReadOnly Property expiration As DateTime
                Get
                    Return KeyAuth.api.UnixTimeToDateTime(Long.Parse(expiry))
                End Get
            End Property
        End Class

        Private Sub load_user_data(data As user_data_structure)
            user_data.username = data.username
            user_data.ip = data.ip
            user_data.hwid = data.hwid
            user_data.createdate = data.createdate
            user_data.lastlogin = data.lastlogin
            user_data.subscriptions = data.subscriptions
        End Sub
#End Region

        <DataContract>
        Private Class TwoFactorData
            <DataMember(Name:="secret_code")> Public Property SecretCode As String
            <DataMember(Name:="QRCode")> Public Property QRCode As String
        End Class

#Region "response_struct"
        Public response As New response_class()

        Public Class response_class
            Public Property success As Boolean
            Public Property message As String
        End Class

        Private Sub load_response_struct(data As response_structure)
            response.success = data.success
            response.message = data.message
        End Sub
#End Region

        Private response_decoder As New json_wrapper(New response_structure())

    End Class

    '====================================================
    ' Logger - renamed to KeyAuthLogger to avoid conflict
    '====================================================
    Public Module KeyAuthLogger
        Public Property IsLoggingEnabled As Boolean = False

        Public Sub LogEvent(content As String)
            If Not IsLoggingEnabled Then Return
            Dim exeName As String = System.IO.Path.GetFileNameWithoutExtension(
                System.Reflection.Assembly.GetEntryAssembly().Location)
            Dim logDirectory As String = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "KeyAuth", "debug", exeName)
            If Not Directory.Exists(logDirectory) Then
                Directory.CreateDirectory(logDirectory)
            End If
            Dim logFilePath As String = System.IO.Path.Combine(logDirectory,
                DateTime.Now.ToString("MMM_dd_yyyy") & "_logs.txt")
            Try
                content = RedactField(content, "sessionid")
                content = RedactField(content, "ownerid")
                content = RedactField(content, "app")
                content = RedactField(content, "version")
                content = RedactField(content, "fileid")
                content = RedactField(content, "webhooks")
                content = RedactField(content, "nonce")
                Using writer = File.AppendText(logFilePath)
                    writer.WriteLine("[" & DateTime.Now.ToString() & "] [" &
                                     AppDomain.CurrentDomain.FriendlyName & "] " & content)
                End Using
            Catch ex As Exception
                Console.WriteLine("Error logging data: " & ex.Message)
            End Try
        End Sub

        Private Function RedactField(content As String, fieldName As String) As String
            Dim pattern As String = """" & fieldName & """:""[^""]*"""
            Dim replacement As String = """" & fieldName & """:""REDACTED"""
            Return System.Text.RegularExpressions.Regex.Replace(content, pattern, replacement)
        End Function
    End Module

    '====================================================
    ' Encryption Module
    '====================================================
    Public Module encryption

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Function TerminateProcess(hProcess As IntPtr, uExitCode As UInteger) As Boolean
        End Function

        <DllImport("kernel32.dll", SetLastError:=True)>
        Private Function GetCurrentProcess() As IntPtr
        End Function

        Public Function HashHMAC(enckey As String, resp As String) As String
            Dim key As Byte() = Encoding.UTF8.GetBytes(enckey)
            Dim message As Byte() = Encoding.UTF8.GetBytes(resp)
            Dim hash As New HMACSHA256(key)
            Return byte_arr_to_str(hash.ComputeHash(message))
        End Function

        Public Function byte_arr_to_str(ba As Byte()) As String
            Dim hex As New StringBuilder(ba.Length * 2)
            For Each b As Byte In ba
                hex.AppendFormat("{0:x2}", b)
            Next
            Return hex.ToString()
        End Function

        Public Function str_to_byte_arr(hex As String) As Byte()
            Try
                Dim NumberChars As Integer = hex.Length
                Dim bytes(NumberChars \ 2 - 1) As Byte
                For i As Integer = 0 To NumberChars - 1 Step 2
                    bytes(i \ 2) = Convert.ToByte(hex.Substring(i, 2), 16)
                Next
                Return bytes
            Catch
                api.[error]("The session has ended, open program again.")
                TerminateProcess(GetCurrentProcess(), 1)
                Return Nothing
            End Try
        End Function

        Public Function iv_key() As String
            Return Guid.NewGuid().ToString().Substring(0, 16)
        End Function

    End Module

    '====================================================
    ' JSON Wrapper
    '====================================================
    Public Class json_wrapper
        Public Shared Function is_serializable(to_check As Type) As Boolean
            Return to_check.IsSerializable OrElse to_check.IsDefined(GetType(DataContractAttribute), True)
        End Function

        Public Sub New(obj_to_work_with As Object)
            current_object = obj_to_work_with
            Dim object_type = current_object.GetType()
            serializer = New DataContractJsonSerializer(object_type)
            If Not is_serializable(object_type) Then
                Throw New Exception("the object " & current_object.ToString() & " isn't serializable")
            End If
        End Sub

        Public Function string_to_object(json As String) As Object
            Dim buffer As Byte() = Encoding.Default.GetBytes(json)
            Using mem_stream As New MemoryStream(buffer)
                Return serializer.ReadObject(mem_stream)
            End Using
        End Function

        Public Function string_to_generic(Of T)(json As String) As T
            Return CType(string_to_object(json), T)
        End Function

        Private serializer As DataContractJsonSerializer
        Private current_object As Object
    End Class

End Namespace