Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class InventoryDetails
    Inherits System.Web.UI.Page

    Dim connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    ' Check if logged-in user is Admin
    Protected Function IsAdmin() As Boolean
        Return Session("UserRole") IsNot Nothing AndAlso Session("UserRole").ToString() = "Admin"
    End Function

    ' Check if logged-in user is User
    Protected Function IsUser() As Boolean
        Return Session("UserRole") IsNot Nothing AndAlso Session("UserRole").ToString() = "User"
    End Function

    ' Generate automatic request ID with RQ prefix
    Private Function GenerateRequestID() As String
        Dim timestamp As String = DateTime.Now.ToString("yyMMddHHmm")
        Dim random As New Random()
        Dim randomDigits As String = random.Next(1000, 9999).ToString()
        Return "RQ" & timestamp & randomDigits
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim category As String = Request.QueryString("category")
            If String.IsNullOrEmpty(category) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "alert('No category specified.'); window.location='ViewInventory.aspx';", True)
                Return
            End If

            lblCategory.Text = category
            LoadInventoryItems(category)
        End If
    End Sub

    Private Sub LoadInventoryItems(ByVal category As String)
        Try
            Using conn As New SqlConnection(connectionString)
                Dim cmd As New SqlCommand("SELECT ItemID, ItemName, Specification, Location, PricePerItem, Quantity, Category FROM Inventory_Table WHERE Category = @Category", conn)
                cmd.Parameters.AddWithValue("@Category", category)

                Dim adapter As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                gvInventory.DataSource = dt
                gvInventory.DataBind()
            End Using
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "LoadFail", $"alert('Error loading inventory: {ex.Message.Replace("'", "\'")}');", True)
        End Try
    End Sub

    Private Sub DisableRequestButtons()
        For Each row As GridViewRow In gvInventory.Rows
            Dim btnRequest As Button = TryCast(row.FindControl("btnRequest"), Button)
            If btnRequest IsNot Nothing Then
                btnRequest.Enabled = False
                btnRequest.CssClass = "btn btn-request disabled"
                btnRequest.ToolTip = "Admins cannot make requests."
            End If
        Next
    End Sub

    Private Sub EnableRequestButtons()
        For Each row As GridViewRow In gvInventory.Rows
            Dim btnRequest As Button = TryCast(row.FindControl("btnRequest"), Button)
            If btnRequest IsNot Nothing Then
                btnRequest.Enabled = True
                btnRequest.ToolTip = "Request this item."
            End If
        Next
    End Sub

    Protected Function IsRequestButtonEnabled(item As Object) As Boolean
        If Session("UserRole") IsNot Nothing AndAlso Session("UserRole").ToString() = "Admin" Then
            Return False
        End If
        Return True
    End Function

    ' Change button style
    Protected Function GetRequestButtonCss(item As Object) As String
        If Not IsRequestButtonEnabled(item) Then
            Return "btn btn-request disabled"
        End If
        Return "btn btn-request"
    End Function

    ' Set tooltip
    Protected Function GetRequestTooltip() As String
        If Session("UserRole") IsNot Nothing AndAlso Session("UserRole").ToString() = "Admin" Then
            Return "Admins cannot request items."
        End If
        Return "Click to request this item"
    End Function

    Protected Sub btnBack_Click(sender As Object, e As EventArgs)
        Response.Redirect("ViewInventory.aspx")
    End Sub

    Protected Sub gvInventory_DataBound(sender As Object, e As EventArgs)
        ' Apply permissions after data binding
        If IsAdmin() Then
            DisableRequestButtons()
        ElseIf IsUser() Then
            EnableRequestButtons()
        End If
    End Sub

    ' Declare the controls at class level
    Protected WithEvents lblRequestID As Label
    Protected WithEvents hdnRequestID As HiddenField

    Protected Sub gvInventory_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Request" Then
            ' Check if the user is an admin - if so, don't open the panel
            If IsAdmin() Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "AdminRequest", "alert('Admins cannot make requests.');", True)
                Return
            End If

            Dim values() As String = e.CommandArgument.ToString().Split(","c)

            If values.Length >= 3 Then
                Try
                    hdnItemID.Value = values(0)
                    hdnItemName.Value = values(1)
                    hdnCategory.Value = values(2)

                    txtQuantity.Text = "1"
                    txtPurpose.Text = ""
                    ddlPriority.SelectedIndex = 1

                    lblItemDetails.Text = $"{values(1)} ({values(2)})"

                    ' Generate and display the request ID
                    Dim requestID As String = GenerateRequestID()

                    ' First check if controls exist
                    If lblRequestID IsNot Nothing Then
                        lblRequestID.Text = requestID
                    End If

                    If hdnRequestID IsNot Nothing Then
                        hdnRequestID.Value = requestID
                    End If

                    ' Store in session as backup method
                    Session("CurrentRequestID") = requestID

                    pnlRequestModal.Visible = True
                    pnlModalOverlay.Visible = True
                Catch ex As Exception
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "FormatError", "alert('Invalid item data.');", True)
                End Try
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "DataError", "alert('Invalid item information.');", True)
            End If
        End If
    End Sub

    Protected Sub btnCancelRequest_Click(sender As Object, e As EventArgs)
        ' Hide modal
        pnlRequestModal.Visible = False
        pnlModalOverlay.Visible = False
    End Sub

    Protected Sub btnSubmitRequest_Click(sender As Object, e As EventArgs)
        If Not Page.IsValid Then Exit Sub

        Try
            ' Add extra validation to ensure values are correctly formatted
            If String.IsNullOrEmpty(hdnItemID.Value.Trim()) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "IDError", "alert('Invalid Item ID.');", True)
                Return
            End If

            If String.IsNullOrEmpty(txtQuantity.Text) OrElse Not Integer.TryParse(txtQuantity.Text.Trim(), Nothing) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "QuantityError", "alert('Invalid quantity format.');", True)
                Return
            End If

            If Session("Username") Is Nothing Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SessionError", "alert('User session not found. Please log in again.');", True)
                Return
            End If

            ' Get ItemID as string (not converting to integer)
            Dim itemID As String = hdnItemID.Value.Trim()
            Dim itemName As String = hdnItemName.Value
            Dim category As String = hdnCategory.Value
            Dim quantity As Integer = Convert.ToInt32(txtQuantity.Text.Trim())
            Dim priority As String = ddlPriority.SelectedValue
            Dim purpose As String = txtPurpose.Text
            Dim requestedBy As String = Session("Username").ToString()

            ' Get request ID from hidden field or from session if control not found
            Dim requestID As String = ""
            If hdnRequestID IsNot Nothing Then
                requestID = hdnRequestID.Value
            End If

            ' Fallback to session if hidden field is empty
            If String.IsNullOrEmpty(requestID) AndAlso Session("CurrentRequestID") IsNot Nothing Then
                requestID = Session("CurrentRequestID").ToString()
            End If

            ' Generate new ID if still not available
            If String.IsNullOrEmpty(requestID) Then
                requestID = GenerateRequestID()
            End If

            ' Get customer details
            Dim customerInfo = GetCustomerInfo(requestedBy)
            Dim customerID As String = customerInfo.Item1
            Dim customerName As String = customerInfo.Item2
            Dim location As String = customerInfo.Item3

            If String.IsNullOrEmpty(customerID) OrElse String.IsNullOrEmpty(customerName) OrElse String.IsNullOrEmpty(location) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "CustomerError", "alert('Could not retrieve complete customer details.');", True)
                Return
            End If

            ' Fetch ItemCode before inserting request
            Dim itemCode As String = String.Empty
            Using conn As New SqlConnection(connectionString)
                Dim itemCodeCmd As New SqlCommand("SELECT ItemCode FROM Inventory_Table WHERE ItemID = @ItemID", conn)
                itemCodeCmd.Parameters.AddWithValue("@ItemID", itemID)

                conn.Open()

                ' Fetch ItemCode
                itemCode = Convert.ToString(itemCodeCmd.ExecuteScalar())

                conn.Close()
            End Using

            ' Insert into Request_Table
            Using conn As New SqlConnection(connectionString)
                Dim cmd As New SqlCommand("INSERT INTO Request_Table (RequestID, ItemID, ItemCode, ItemName, Category, Quantity, Priority, Purpose, CustomerName, RequestDate, CustomerID, Location) VALUES (@RequestID, @ItemID, @ItemCode, @ItemName, @Category, @Quantity, @Priority, @Purpose, @CustomerName, GETDATE(), @CustomerID, @Location)", conn)

                cmd.Parameters.AddWithValue("@CustomerID", customerID)
                cmd.Parameters.AddWithValue("@CustomerName", customerName)
                cmd.Parameters.AddWithValue("@RequestID", requestID)
                cmd.Parameters.AddWithValue("@ItemID", itemID)
                cmd.Parameters.AddWithValue("@ItemCode", itemCode) ' Use the fetched ItemCode
                cmd.Parameters.AddWithValue("@ItemName", itemName)
                cmd.Parameters.AddWithValue("@Category", category)
                cmd.Parameters.AddWithValue("@Quantity", quantity)
                cmd.Parameters.AddWithValue("@Priority", priority)
                cmd.Parameters.AddWithValue("@Purpose", purpose)
                cmd.Parameters.AddWithValue("@Location", location)

                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End Using

            ' Close Modal and display confirmation message
            pnlRequestModal.Visible = False
            pnlModalOverlay.Visible = False
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Success", "alert('Request submitted successfully.');", True)

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SubmitError", $"alert('Error submitting request: {ex.Message.Replace("'", "\'")}');", True)
        End Try
    End Sub

    Private Function GetCustomerInfo(ByVal email As String) As (String, String, String)
        Dim customerID As String = String.Empty
        Dim customerName As String = String.Empty
        Dim location As String = String.Empty

        Try
            Using conn As New SqlConnection(connectionString)
                Dim cmd As New SqlCommand("SELECT UserID, UserName, Location FROM User_Table WHERE Email = @Email", conn)
                cmd.Parameters.AddWithValue("@Email", email)

                conn.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        customerID = reader("UserID").ToString()
                        customerName = reader("UserName").ToString()
                        location = reader("Location").ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"Error fetching user info: {ex.Message}")
        End Try

        Return (customerID, customerName, location)
    End Function
End Class
