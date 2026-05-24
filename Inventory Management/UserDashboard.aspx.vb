Imports System.Data
Imports System.Data.SqlClient
Public Class Userdashboard
    Inherits System.Web.UI.Page
    ' Define connection string (adjust this to your actual connection string)
    Private connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"
    Public Function GetStatusCss(status As String) As String
        Select Case status
            Case "Accepted"
                Return "badge bg-success text-white"
            Case "Rejected"
                Return "badge bg-danger text-white"
            Case "Pending"
                Return "badge bg-secondary text-white"
            Case Else
                Return String.Empty
        End Select
    End Function
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Check if user is logged in
            If Session("UserID") Is Nothing Then
                Response.Redirect("WebForm19.aspx") ' Redirect to login page if not logged in
            Else
                BindRequests()
            End If
        End If
    End Sub
    Private Sub BindRequests()
        ' Get the current user's ID from session
        Dim currentUserID As String = Session("UserID").ToString()

        Using con As New SqlConnection(connectionString)
            ' Modified query to filter by CustomerID matching the logged-in user's ID
            Dim query As String = "SELECT [RequestID], [ItemID], [ItemName], " &
                                  "[Category], [Quantity], [Purpose], [Priority], [RequestDate], " &
                                  "[RequestStatus], [ActionDate], [ReasonForRejection], [IsApproved], " &
                                  "CASE WHEN IsApproved = 1 THEN 'Approved' " &
                                  "WHEN IsApproved = 0 THEN 'Rejected' ELSE 'Pending' END AS ApprovalStatus " &
                                  "FROM [DroneInventoryDB].[dbo].[Request_Table] " &
                                  "WHERE [CustomerID] = @CustomerID"

            Using cmd As New SqlCommand(query, con)
                ' Add parameter for CustomerID
                cmd.Parameters.AddWithValue("@CustomerID", currentUserID)

                Using da As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    gvUserRequests.DataSource = dt
                    gvUserRequests.DataBind()
                End Using
            End Using
        End Using
    End Sub
End Class