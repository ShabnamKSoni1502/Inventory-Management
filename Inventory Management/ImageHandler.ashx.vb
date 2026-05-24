Imports System.Web
Imports System.Data.SqlClient
Imports System.IO

Public Class ImageHandler
    Implements IHttpHandler

    ' Handle image requests
    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        Dim itemID As String = context.Request.QueryString("id")

        If Not String.IsNullOrEmpty(itemID) Then
            ' Connect to the database to fetch the image by ItemID
            Dim connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"
            Using conn As New SqlConnection(connectionString)
                Dim cmd As New SqlCommand("SELECT Image FROM Inventory_Table WHERE ItemID = @ItemID", conn)
                cmd.Parameters.AddWithValue("@ItemID", itemID)

                conn.Open()
                Dim imgBytes As Byte() = CType(cmd.ExecuteScalar(), Byte())
                If imgBytes IsNot Nothing Then
                    context.Response.ContentType = "image/jpeg" ' Or other type based on your image format
                    context.Response.BinaryWrite(imgBytes)
                Else
                    context.Response.StatusCode = 404
                    context.Response.Write("Image not found.")
                End If
            End Using
        End If
    End Sub

    ' Not used in this example, but required
    Public ReadOnly Property IsReusable As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property
End Class
