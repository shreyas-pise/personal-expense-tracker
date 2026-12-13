Imports System.Security.Cryptography
Imports System.Globalization

Friend NotInheritable Class PasswordHasher
    Private Const FormatName As String = "pbkdf2-sha256"
    Private Const Iterations As Integer = 210000
    Private Const MinimumIterations As Integer = 100000
    Private Const MaximumIterations As Integer = 1000000
    Private Const SaltLength As Integer = 16
    Private Const HashLength As Integer = 32

    Private Sub New()
    End Sub

    Friend Shared Function HashPassword(password As String) As String
        If password Is Nothing Then
            Throw New ArgumentNullException(NameOf(password))
        End If

        Dim salt(SaltLength - 1) As Byte
        RandomNumberGenerator.Fill(salt)

        Dim hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashLength)

        Return String.Join(
            "$",
            FormatName,
            Iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash))
    End Function

    Friend Shared Function VerifyPassword(password As String, encodedHash As String) As Boolean
        If String.IsNullOrEmpty(password) OrElse String.IsNullOrEmpty(encodedHash) Then
            Return False
        End If

        Dim parts = encodedHash.Split("$"c)
        Dim iterations As Integer

        If parts.Length <> 4 OrElse
           parts(0) <> FormatName OrElse
           Not Integer.TryParse(parts(1), NumberStyles.None, CultureInfo.InvariantCulture, iterations) OrElse
           iterations < MinimumIterations OrElse
           iterations > MaximumIterations Then
            Return False
        End If

        Try
            Dim salt = Convert.FromBase64String(parts(2))
            Dim expectedHash = Convert.FromBase64String(parts(3))

            If salt.Length <> SaltLength OrElse expectedHash.Length <> HashLength Then
                Return False
            End If

            Dim actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                HashLength)

            Return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash)
        Catch ex As FormatException
            Return False
        End Try
    End Function
End Class
