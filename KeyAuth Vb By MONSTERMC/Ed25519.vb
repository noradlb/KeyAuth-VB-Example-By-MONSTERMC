Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Numerics
Imports System.Security.Cryptography

Namespace Cryptographic

    Public Class Ed25519

        Private Shared Function ComputeHash(m As Byte()) As Byte()
            Dim sha As SHA512 = SHA512.Create()
            Try
                Return sha.ComputeHash(m)
            Finally
                sha.Dispose()
            End Try
        End Function

        Private Shared Function ExpMod(number As BigInteger, exponent As BigInteger, modulo As BigInteger) As BigInteger
            Dim result As BigInteger = BigInteger.One
            Dim baseVal As BigInteger = BigIntMod(number, modulo)
            Dim exp As BigInteger = exponent
            While exp > BigInteger.Zero
                If Not exp.IsEven Then
                    result = BigIntMod(result * baseVal, modulo)
                End If
                baseVal = BigIntMod(baseVal * baseVal, modulo)
                exp = BigInteger.Divide(exp, New BigInteger(2))
            End While
            Return result
        End Function

        Private Shared ReadOnly InverseCache As New Dictionary(Of BigInteger, BigInteger)()

        Private Shared Function Inv(x As BigInteger) As BigInteger
            If Not InverseCache.ContainsKey(x) Then
                InverseCache(x) = ExpMod(x, Qm2, Q)
            End If
            Return InverseCache(x)
        End Function

        Private Shared Function RecoverX(y As BigInteger) As BigInteger
            Dim y2 As BigInteger = y * y
            Dim xx As BigInteger = (y2 - BigInteger.One) * Inv(D * y2 + BigInteger.One)
            Dim x As BigInteger = ExpMod(xx, BigInteger.Divide(Qp3, Eight), Q)
            If Not BigIntMod(x * x - xx, Q).Equals(BigInteger.Zero) Then
                x = BigIntMod(x * I, Q)
            End If
            If Not x.IsEven Then
                x = Q - x
            End If
            Return x
        End Function

        Private Shared Function Edwards(px As BigInteger, py As BigInteger, qx As BigInteger, qy As BigInteger) As Tuple(Of BigInteger, BigInteger)
            Dim xx12 As BigInteger = px * qx
            Dim yy12 As BigInteger = py * qy
            Dim dtemp As BigInteger = D * xx12 * yy12
            Dim x3 As BigInteger = (px * qy + qx * py) * Inv(BigInteger.One + dtemp)
            Dim y3 As BigInteger = (py * qy + xx12) * Inv(BigInteger.One - dtemp)
            Return New Tuple(Of BigInteger, BigInteger)(BigIntMod(x3, Q), BigIntMod(y3, Q))
        End Function

        Private Shared Function EdwardsSquare(x As BigInteger, y As BigInteger) As Tuple(Of BigInteger, BigInteger)
            Dim xx As BigInteger = x * x
            Dim yy As BigInteger = y * y
            Dim dtemp As BigInteger = D * xx * yy
            Dim x3 As BigInteger = (New BigInteger(2) * x * y) * Inv(BigInteger.One + dtemp)
            Dim y3 As BigInteger = (yy + xx) * Inv(BigInteger.One - dtemp)
            Return New Tuple(Of BigInteger, BigInteger)(BigIntMod(x3, Q), BigIntMod(y3, Q))
        End Function

        Private Shared Function ScalarMul(point As Tuple(Of BigInteger, BigInteger), scalar As BigInteger) As Tuple(Of BigInteger, BigInteger)
            Dim result As New Tuple(Of BigInteger, BigInteger)(BigInteger.Zero, BigInteger.One)
            Dim basePoint As Tuple(Of BigInteger, BigInteger) = point
            Dim sc As BigInteger = scalar
            While sc > BigInteger.Zero
                If Not sc.IsEven Then
                    result = Edwards(result.Item1, result.Item2, basePoint.Item1, basePoint.Item2)
                End If
                basePoint = EdwardsSquare(basePoint.Item1, basePoint.Item2)
                sc >>= 1
            End While
            Return result
        End Function

        Public Shared Function EncodeInt(y As BigInteger) As Byte()
            Dim nin As Byte() = y.ToByteArray()
            Dim nout(Math.Max(nin.Length, 32) - 1) As Byte
            Array.Copy(nin, nout, nin.Length)
            Return nout
        End Function

        Public Shared Function EncodePoint(x As BigInteger, y As BigInteger) As Byte()
            Dim nout As Byte() = EncodeInt(y)
            If x.IsEven Then
                nout(nout.Length - 1) = nout(nout.Length - 1) Or CByte(0)
            Else
                nout(nout.Length - 1) = nout(nout.Length - 1) Or CByte(&H80)
            End If
            Return nout
        End Function

        Private Shared Function GetBit(h As Byte(), i As Integer) As Integer
            Return CInt(h(i \ 8)) >> (i Mod 8) And 1
        End Function

        Public Shared Function PublicKey(signingKey As Byte()) As Byte()
            Dim h As Byte() = ComputeHash(signingKey)
            Dim a As BigInteger = TwoPowBitLengthMinusTwo
            For i As Integer = 3 To (BitLength - 3)
                If GetBit(h, i) <> 0 Then
                    a += TwoPowCache(i)
                End If
            Next
            Dim bigA = ScalarMul(B, a)
            Return EncodePoint(bigA.Item1, bigA.Item2)
        End Function

        Private Shared Function HashInt(m As Byte()) As BigInteger
            Dim h As Byte() = ComputeHash(m)
            Dim hsum As BigInteger = BigInteger.Zero
            For i As Integer = 0 To 2 * BitLength - 1
                If GetBit(h, i) <> 0 Then
                    hsum += TwoPowCache(i)
                End If
            Next
            Return hsum
        End Function

        Public Shared Function Signature(message As Byte(), signingKey As Byte(), publicKey As Byte()) As Byte()
            Dim h As Byte() = ComputeHash(signingKey)
            Dim a As BigInteger = TwoPowBitLengthMinusTwo
            For i As Integer = 3 To (BitLength - 3)
                If GetBit(h, i) <> 0 Then
                    a += TwoPowCache(i)
                End If
            Next
            Dim r As BigInteger
            Using rsub As New MemoryStream((BitLength \ 8) + message.Length)
                rsub.Write(h, BitLength \ 8, BitLength \ 4 - BitLength \ 8)
                rsub.Write(message, 0, message.Length)
                r = HashInt(rsub.ToArray())
            End Using
            Dim bigR = ScalarMul(B, r)
            Dim s As BigInteger
            Dim encodedBigR As Byte() = EncodePoint(bigR.Item1, bigR.Item2)
            Using stemp As New MemoryStream(32 + publicKey.Length + message.Length)
                stemp.Write(encodedBigR, 0, encodedBigR.Length)
                stemp.Write(publicKey, 0, publicKey.Length)
                stemp.Write(message, 0, message.Length)
                s = BigIntMod(r + HashInt(stemp.ToArray()) * a, L)
            End Using
            Using nout As New MemoryStream(64)
                nout.Write(encodedBigR, 0, encodedBigR.Length)
                Dim encBytes As Byte() = EncodeInt(s)
                nout.Write(encBytes, 0, encBytes.Length)
                Return nout.ToArray()
            End Using
        End Function

        Private Shared Function IsOnCurve(x As BigInteger, y As BigInteger) As Boolean
            Dim xx As BigInteger = x * x
            Dim yy As BigInteger = y * y
            Dim dxxyy As BigInteger = D * yy * xx
            Return BigIntMod(yy - xx - dxxyy - BigInteger.One, Q).Equals(BigInteger.Zero)
        End Function

        Private Shared Function DecodeIntFromBytes(s As Byte()) As BigInteger
            Dim bi As BigInteger = New BigInteger(s)
            Return bi And Un
        End Function

        Private Shared Function DecodePoint(pointBytes As Byte()) As Tuple(Of BigInteger, BigInteger)
            Dim yTemp As BigInteger = New BigInteger(pointBytes)
            Dim y As BigInteger = yTemp And Un
            Dim x As BigInteger = RecoverX(y)
            If (If(x.IsEven, 0, 1)) <> GetBit(pointBytes, BitLength - 1) Then
                x = Q - x
            End If
            If Not IsOnCurve(x, y) Then
                Throw New ArgumentException("Decoding point that is not on curve")
            End If
            Return New Tuple(Of BigInteger, BigInteger)(x, y)
        End Function

        Public Shared Function CheckValid(signature As Byte(), message As Byte(), publicKey As Byte()) As Boolean
            Console.Write(".")
            If signature.Length <> BitLength \ 4 Then Throw New ArgumentException("Signature length is wrong")
            If publicKey.Length <> BitLength \ 8 Then Throw New ArgumentException("Public key length is wrong")

            Dim rByte As Byte() = BytesCopyOfRange(signature, 0, BitLength \ 8)
            Dim rPoint = DecodePoint(rByte)
            Dim aPoint = DecodePoint(publicKey)

            Dim sigBytes As Byte() = BytesCopyOfRange(signature, BitLength \ 8, BitLength \ 4)
            Dim s As BigInteger = DecodeIntFromBytes(sigBytes)
            Dim hVal As BigInteger

            Using stemp As New MemoryStream(32 + publicKey.Length + message.Length)
                Dim ep As Byte() = EncodePoint(rPoint.Item1, rPoint.Item2)
                stemp.Write(ep, 0, ep.Length)
                stemp.Write(publicKey, 0, publicKey.Length)
                stemp.Write(message, 0, message.Length)
                hVal = HashInt(stemp.ToArray())
            End Using

            Console.Write(".")
            Dim ra = ScalarMul(B, s)
            Console.Write(".")
            Dim ah = ScalarMul(aPoint, hVal)
            Dim rb = Edwards(rPoint.Item1, rPoint.Item2, ah.Item1, ah.Item2)
            If Not ra.Item1.Equals(rb.Item1) OrElse Not ra.Item2.Equals(rb.Item2) Then
                Return False
            End If
            Return True
        End Function

        ' ---- Helper: Mod that handles negatives ----
        Public Shared Function BigIntMod(num As BigInteger, modulo As BigInteger) As BigInteger
            Dim result As BigInteger = num Mod modulo
            If result < BigInteger.Zero Then
                Return result + modulo
            End If
            Return result
        End Function

        ' ---- Helper: CopyOfRange ----
        Public Shared Function BytesCopyOfRange(original As Byte(), fromIndex As Integer, toIndex As Integer) As Byte()
            Dim length As Integer = toIndex - fromIndex
            Dim result(length - 1) As Byte
            Array.Copy(original, fromIndex, result, 0, length)
            Return result
        End Function

        ' ---- Constants ----
        Private Const BitLength As Integer = 256
        Private Shared ReadOnly TwoPowBitLengthMinusTwo As BigInteger = BigInteger.Pow(2, BitLength - 2)
        Private Shared ReadOnly TwoPowCache As BigInteger() = Enumerable.Range(0, 2 * BitLength).[Select](Function(i) BigInteger.Pow(2, i)).ToArray()
        Private Shared ReadOnly Q As BigInteger = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819949")
        Private Shared ReadOnly Qm2 As BigInteger = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819947")
        Private Shared ReadOnly Qp3 As BigInteger = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819952")
        Private Shared ReadOnly L As BigInteger = BigInteger.Parse("7237005577332262213973186563042994240857116359379907606001950938285454250989")
        Private Shared ReadOnly D As BigInteger = BigInteger.Parse("-4513249062541557337682894930092624173785641285191125241628941591882900924598840740")
        Private Shared ReadOnly I As BigInteger = BigInteger.Parse("19681161376707505956807079304988542015446066515923890162744021073123829784752")
        Private Shared ReadOnly ByVal_Const As BigInteger = BigInteger.Parse("46316835694926478169428394003475163141307993866256225615783033603165251855960")
        Private Shared ReadOnly Bx As BigInteger = BigInteger.Parse("15112221349535400772501151409588531511454012693041857206046113283949847762202")
        Private Shared ReadOnly Q_Const As BigInteger = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819949")
        Private Shared ReadOnly B As New Tuple(Of BigInteger, BigInteger)(
            BigIntMod(BigInteger.Parse("15112221349535400772501151409588531511454012693041857206046113283949847762202"),
                      BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819949")),
            BigIntMod(BigInteger.Parse("46316835694926478169428394003475163141307993866256225615783033603165251855960"),
                      BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819949")))
        Private Shared ReadOnly Un As BigInteger = BigInteger.Parse("57896044618658097711785492504343953926634992332820282019728792003956564819967")
        Private Shared ReadOnly Eight As New BigInteger(8)

    End Class

End Namespace