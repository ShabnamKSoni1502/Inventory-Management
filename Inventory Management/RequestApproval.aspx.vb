Imports System
Imports System.Data
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient

Public Class WebForm20
    Inherits Page

    ' Define connection string
    Private connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    ' Page Load - Bind GridView with Pending Requests
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindRequestsGrid()
        End If
    End Sub

    ' Method to bind the GridView with data from the Request Table
    Private Sub BindRequestsGrid()
        Dim query As String = "SELECT RequestID, CustomerID, CustomerName, ItemCode, ItemName, Category, Quantity, Purpose, Priority, RequestDate FROM Request_Table WHERE RequestStatus = 'Pending'"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                conn.Open()
                Dim dt As New DataTable()
                dt.Load(cmd.ExecuteReader())
                gvRequests.DataSource = dt
                gvRequests.DataBind()
            End Using
        End Using
    End Sub

    ' RowCommand event to handle Approve/Reject actions
    Protected Sub gvRequests_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        ' Ensure requestID is treated as a string
        Dim requestID As String = e.CommandArgument.ToString()

        ' Check if it's an approval or rejection action
        If e.CommandName = "Approve" Then
            UpdateApprovalStatus(requestID, 1)
        ElseIf e.CommandName = "Reject" Then
            UpdateApprovalStatus(requestID, 0)
        End If
    End Sub

    ' Method to update the approval status in the database
    Private Sub UpdateApprovalStatus(requestID As String, isApproved As Boolean)
        Try
            Using con As New SqlConnection(connectionString)
                Dim query As String = "UPDATE Request_Table SET IsApproved = @Status WHERE RequestID = @RequestID"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Status", isApproved)
                cmd.Parameters.AddWithValue("@RequestID", requestID)
                con.Open()
                Dim rowsAffected = cmd.ExecuteNonQuery()
                If rowsAffected = 0 Then
                    ' No rows were updated, log or display an error
                    Response.Write("No records were updated. RequestID may not exist.")
                End If
            End Using
        Catch ex As Exception
            Response.Write("Error: " & ex.Message)
        End Try
        BindRequestsGrid()
    End Sub

End Class
