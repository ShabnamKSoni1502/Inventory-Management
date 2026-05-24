Imports System.Data.SqlClient

Public Class WebForm4
    Inherits System.Web.UI.Page

    Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindUserGrid()
        End If
    End Sub

    Private Sub BindUserGrid()
        Using con As New SqlConnection(conStr)
            Dim query As String = "SELECT UserID, Email, UserName, Location, Password, RegistrationDate, IsApproved FROM User_Table"
            Dim cmd As New SqlCommand(query, con)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            gvUsers.DataSource = dt
            gvUsers.DataBind()
        End Using
    End Sub

    ' Set button text based on IsApproved field
    Protected Sub gvUsers_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim btnApprove As Button = CType(e.Row.FindControl("btnApprove"), Button)
            Dim btnReject As Button = CType(e.Row.FindControl("btnReject"), Button)
            Dim isApproved As Boolean = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsApproved"))

            If isApproved Then
                btnApprove.Text = "Approved"
                btnApprove.Enabled = False ' Disable the button if already approved
                btnReject.Text = "Reject"
                btnReject.Enabled = True ' Enable the reject button
            Else
                btnApprove.Text = "Approve"
                btnApprove.Enabled = True ' Enable the approve button
                btnReject.Text = "Rejected"
                btnReject.Enabled = False ' Disable the button if already rejected
            End If
        End If
    End Sub

    Protected Sub gvUsers_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim userID As String = e.CommandArgument.ToString()
        If e.CommandName = "Approve" Then
            UpdateApprovalStatus(userID, 1)
        ElseIf e.CommandName = "Reject" Then
            UpdateApprovalStatus(userID, 0)
        End If
    End Sub

    Private Sub UpdateApprovalStatus(userID As String, status As Integer)
        Try
            Using con As New SqlConnection(conStr)
                Dim query As String = "UPDATE User_Table SET IsApproved = @Status WHERE UserID = @UserID"
                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Status", status)
                cmd.Parameters.AddWithValue("@UserID", userID)
                con.Open()
                Dim rowsAffected = cmd.ExecuteNonQuery()
                If rowsAffected = 0 Then
                    ' No rows were updated, log or display an error
                    Response.Write("No records were updated. UserID may not exist.")
                End If
            End Using
        Catch ex As Exception
            Response.Write("Error: " & ex.Message)
        End Try
        BindUserGrid()
    End Sub
End Class
