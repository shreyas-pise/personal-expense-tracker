Imports Microsoft.Data.SqlClient

Friend Module DatabaseConfiguration
    Private Const DefaultConnectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=userreg;Integrated Security=True;TrustServerCertificate=True"

    Friend Function CreateConnection() As SqlConnection
        Dim connectionString = Environment.GetEnvironmentVariable("PET_CONNECTION_STRING")

        If String.IsNullOrWhiteSpace(connectionString) Then
            connectionString = DefaultConnectionString
        End If

        Return New SqlConnection(connectionString)
    End Function
End Module
