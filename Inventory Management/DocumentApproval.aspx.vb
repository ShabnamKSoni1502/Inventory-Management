Imports System
Imports System.Data.SqlClient
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Class WebForm21
    Inherits Page

    ' Connection string (update with your actual connection details)
    Private connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindGridView()
        End If
    End Sub

    ' Fetch documents from the database and bind to GridView
    Private Sub BindGridView()
        Dim query As String = "SELECT [DocumentID], [FileName], [FilePath], [UploadDate], [IsApproved], [RejectionReason] FROM [dbo].[Document_Table]"

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand(query, conn)
            conn.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            ' Create a DataTable to hold the data
            Dim dt As New DataTable()
            dt.Load(reader)

            ' Handle DBNull for IsApproved before binding to the GridView
            For Each row As DataRow In dt.Rows
                ' Check for DBNull and convert to a boolean value (False if DBNull)
                If IsDBNull(row("IsApproved")) Then
                    row("IsApproved") = False ' Default to False if IsApproved is DBNull
                End If
            Next

            ' Set the DataSource to the DataTable
            gvDocuments.DataSource = dt
            gvDocuments.DataBind()
        End Using
    End Sub

    ' Handle RowCommand for Approve and Reject actions
    Protected Sub gvDocuments_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        If e.CommandName = "Approve" Then
            Dim documentID As String = e.CommandArgument.ToString() ' DocumentID is a string
            ApproveDocument(documentID)
            BindGridView() ' Rebind to show updated status
        ElseIf e.CommandName = "Reject" Then
            ' Make sure to set the correct DocumentID in the hidden field
            Dim documentID As String = e.CommandArgument.ToString() ' DocumentID is a string
            hfRejectDocID.Value = documentID

            ' Open rejection modal using Bootstrap 5 syntax
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "OpenModal", "openRejectionModal();", True)
        End If
    End Sub

    ' Approve the document
    Private Sub ApproveDocument(ByVal documentID As String)
        Dim query As String = "UPDATE [dbo].[Document_Table] SET [IsApproved] = 1 WHERE [DocumentID] = @DocumentID"

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@DocumentID", documentID)
            conn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Handle the rejection logic
    Protected Sub btnConfirmReject_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            ' Fetch the document ID from the hidden field
            Dim documentID As String = hfRejectDocID.Value

            ' Get the rejection reason from the TextBox
            Dim reason As String = txtRejectionReason.Text.Trim()

            ' Call method to reject the document
            RejectDocument(documentID, reason)

            ' Close the modal after rejection is confirmed
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "CloseModal", "var modalElement = document.getElementById('rejectionModal'); var modal = bootstrap.Modal.getInstance(modalElement); if(modal) modal.hide();", True)

            ' Show success message
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SuccessAlert", "alert('Document rejected successfully!');", True)

            ' Rebind the GridView to update the status
            BindGridView()
        Catch ex As Exception
            ' Log the error
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ErrorAlert", "alert('Error: " + ex.Message.Replace("'", "\\'") + "');", True)
        End Try
    End Sub

    ' Reject the document and store the reason
    Private Sub RejectDocument(ByVal documentID As String, ByVal reason As String)
        ' Make sure document ID is not empty
        If String.IsNullOrEmpty(documentID) Then
            Throw New Exception("Document ID is missing")
        End If

        ' Make sure reason is not empty
        If String.IsNullOrEmpty(reason) Then
            reason = "No reason provided" ' Set a default if empty
        End If

        Dim query As String = "UPDATE [dbo].[Document_Table] SET [IsApproved] = 0, [RejectionReason] = @RejectionReason WHERE [DocumentID] = @DocumentID"

        Using conn As New SqlConnection(connectionString)
            Try
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@DocumentID", documentID)
                cmd.Parameters.AddWithValue("@RejectionReason", reason)
                conn.Open()
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                ' Check if any rows were affected
                If rowsAffected = 0 Then
                    Throw New Exception("No document found with ID: " & documentID)
                End If
            Catch ex As Exception
                Throw New Exception("Database error: " & ex.Message)
            End Try
        End Using
    End Sub
End Class