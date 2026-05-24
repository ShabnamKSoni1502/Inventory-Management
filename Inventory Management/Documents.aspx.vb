Imports System.Data
Imports System.Data.SqlClient
Imports System.IO

Partial Class WebForm18
    Inherits System.Web.UI.Page

    Dim con As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindDocuments()
            BindRequests()
        End If
    End Sub

    ' -------------------- DOCUMENT HANDLING -----------------------
    Protected Sub btnUpload_Click(sender As Object, e As EventArgs)
        If FileUpload1.HasFile Then
            Dim fileName As String = Path.GetFileName(FileUpload1.FileName)
            Dim filePath As String = "~/UploadedDocs/" & fileName
            Dim physicalPath As String = Server.MapPath(filePath)

            ' Save file
            FileUpload1.SaveAs(physicalPath)

            ' Generate DocumentID like DOC001
            Dim newDocId As String = "DOC001"
            Dim getMaxIdQuery As String = "SELECT MAX(DocumentID) FROM Document_Table"
            Using cmd As New SqlCommand(getMaxIdQuery, con)
                con.Open()
                Dim result = cmd.ExecuteScalar()
                con.Close()
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    Dim maxId As String = result.ToString()
                    Dim numericPart As Integer = Convert.ToInt32(maxId.Substring(3))
                    newDocId = "DOC" & (numericPart + 1).ToString("D3")
                End If
            End Using

            ' Save metadata
            Dim query As String = "INSERT INTO Document_Table (DocumentID, FileName, FilePath, UploadDate) VALUES (@DocumentID, @FileName, @FilePath, @UploadDate)"
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@DocumentID", newDocId)
                cmd.Parameters.AddWithValue("@FileName", fileName)
                cmd.Parameters.AddWithValue("@FilePath", filePath)
                cmd.Parameters.AddWithValue("@UploadDate", DateTime.Now)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            lblMessage.Text = "Document uploaded successfully."
            lblMessage.ForeColor = Drawing.Color.Green
            BindDocuments()
        Else
            lblMessage.Text = "Please select a file."
            lblMessage.ForeColor = Drawing.Color.Red
        End If
    End Sub

   
    Private Sub BindDocuments()
        Using conn As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")
            Dim sql As String = "SELECT * FROM Document_Table"
            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            gvDocuments.DataSource = dt
            gvDocuments.DataBind()
        End Using
    End Sub
    ' In code-behind, handle the RowDataBound event to set the label text
    Protected Sub gvDocuments_RowDataBound(sender As Object, e As GridViewRowEventArgs) _
    Handles gvDocuments.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            ' Read the IsApproved bit as Boolean
            Dim isApproved As Boolean = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsApproved"))
            ' Find the Label control in the TemplateField
            Dim lbl As Label = CType(e.Row.FindControl("lblApprovalStatus"), Label)
            ' Set text based on Boolean value
            lbl.Text = If(isApproved, "Accepted", "Rejected")
        End If
    End Sub

    Protected Sub gvDocuments_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ViewDoc" Then
            Dim filePath As String = e.CommandArgument.ToString()
            Dim extension As String = Path.GetExtension(filePath).ToLower()

            Select Case extension
                Case ".pdf"
                    Response.ContentType = "application/pdf"
                Case ".doc"
                    Response.ContentType = "application/msword"
                Case ".docx"
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                Case Else
                    Response.ContentType = "application/octet-stream"
            End Select

            Response.AppendHeader("Content-Disposition", "inline;filename=" & Path.GetFileName(filePath))
            Response.TransmitFile(Server.MapPath(filePath))
            Response.End()

        ElseIf e.CommandName = "DeleteDoc" Then
            Dim docId As String = e.CommandArgument.ToString()
            Dim filePath As String = ""

            Dim getPathQuery As String = "SELECT FilePath FROM Document_Table WHERE DocumentID = @DocumentID"
            Using cmd As New SqlCommand(getPathQuery, con)
                cmd.Parameters.AddWithValue("@DocumentID", docId)
                con.Open()
                Dim reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    filePath = reader("FilePath").ToString()
                End If
                con.Close()
            End Using

            If Not String.IsNullOrEmpty(filePath) Then
                Dim physicalPath As String = Server.MapPath(filePath)
                If File.Exists(physicalPath) Then
                    File.Delete(physicalPath)
                End If
            End If

            Dim deleteQuery As String = "DELETE FROM Document_Table WHERE DocumentID = @DocumentID"
            Using cmd As New SqlCommand(deleteQuery, con)
                cmd.Parameters.AddWithValue("@DocumentID", docId)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            lblMessage.Text = "Document deleted successfully."
            BindDocuments()
        End If
    End Sub

    ' -------------------- REQUEST HANDLING -----------------------

    Protected Sub BindRequests()
        Dim query As String = "SELECT * FROM Request_Table WHERE RequestStatus = 'Pending' AND IsApproved = '1'"
        Dim da As New SqlDataAdapter(query, con)
        Dim dt As New DataTable()
        da.Fill(dt)
        gvRequests.DataSource = dt
        gvRequests.DataBind()
    End Sub


    Protected Sub gvRequests_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        Dim index As Integer = Convert.ToInt32(e.CommandArgument)
        Dim requestId As String = gvRequests.DataKeys(index).Value.ToString()

        If e.CommandName = "AcceptRequest" Then
            ' SQL query to update request status
            Dim query As String = "UPDATE Request_Table SET RequestStatus = @Status, ActionDate = @ActionDate WHERE RequestID = @RequestID"
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Status", "Accepted")
                cmd.Parameters.AddWithValue("@ActionDate", DateTime.Now)
                cmd.Parameters.AddWithValue("@RequestID", requestId)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            lblMessage.Text = "Request accepted successfully."
            lblMessage.ForeColor = System.Drawing.Color.Green
            BindRequests()
        End If
    End Sub

    Protected Sub btnSubmitRejection_Click(sender As Object, e As EventArgs)
        ' Get RequestID from the hidden field
        Dim requestID As String = hdnRequestIDToReject.Value
        ' Get rejection reason
        Dim reason As String = txtRejectionReason.Text.Trim()

        If Not String.IsNullOrEmpty(requestID) Then
            ' Update request status, action date, and rejection reason
            Dim query As String = "UPDATE Request_Table SET RequestStatus = @Status, ActionDate = @ActionDate, ReasonForRejection = @RejectionReason WHERE RequestID = @RequestID"
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Status", "Rejected")
                cmd.Parameters.AddWithValue("@ActionDate", DateTime.Now)
                cmd.Parameters.AddWithValue("@RejectionReason", reason)
                cmd.Parameters.AddWithValue("@RequestID", requestID)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            lblMessage.Text = "Request rejected successfully."
            lblMessage.ForeColor = System.Drawing.Color.Red

            ' Clear modal fields
            txtRejectionReason.Text = ""
            hdnRequestIDToReject.Value = ""

            ' Refresh the grid
            BindRequests()
        Else
            lblMessage.Text = "Request ID not found."
            lblMessage.ForeColor = System.Drawing.Color.Red
        End If
    End Sub

    Protected Sub gvRequests_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lnkReject As LinkButton = CType(e.Row.FindControl("lnkReject"), LinkButton)
            Dim hfRequestID As HiddenField = CType(e.Row.FindControl("hfRequestID"), HiddenField)
            If lnkReject IsNot Nothing AndAlso hfRequestID IsNot Nothing Then
                lnkReject.OnClientClick = $"showRejectionModal('{hfRequestID.Value}'); return false;"
            End If
        End If
    End Sub

End Class