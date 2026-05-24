Imports System.Data.SqlClient
Imports System.Configuration
Partial Class WebForm13
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Ensure admin is logged in
            If Session("AdminID") Is Nothing Then
                Response.Redirect("~/Login.aspx")
            End If
        End If
    End Sub
    Protected Sub rblItemType_SelectedIndexChanged(sender As Object, e As EventArgs)
        divSingleCategory.Visible = rblItemType.SelectedValue = "Single"
        divMultiCategory.Visible = rblItemType.SelectedValue = "Composite"
    End Sub
    Protected Sub CategoryChanged(sender As Object, e As EventArgs)
        Dim showOther As Boolean = False
        If rblItemType.SelectedValue = "Single" Then
            showOther = ddlCategory.SelectedValue = "Other"
        Else
            For Each item As ListItem In cblCategory.Items
                If item.Selected AndAlso item.Text = "Other" Then
                    showOther = True
                    Exit For
                End If
            Next
        End If
        divOtherItem.Visible = showOther
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As EventArgs)
        ' Check if admin is logged in
        If Session("AdminID") Is Nothing Then
            Response.Redirect("~/Login.aspx")
            Return
        End If

        Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"
        Using con As New SqlConnection(conStr)
            Dim cmd As New SqlCommand("sp_InsertPurchase", con)
            cmd.CommandType = CommandType.StoredProcedure

            ' Generate purchase ID automatically
            Dim purchaseID As String = GeneratePurchaseID()

            ' Get admin ID from session
            Dim adminID As String = Session("AdminID").ToString()

            Dim itemType As String = rblItemType.SelectedValue
            Dim category As String = If(itemType = "Single", ddlCategory.SelectedValue,
                                    String.Join(", ", cblCategory.Items.Cast(Of ListItem)().Where(Function(i) i.Selected).Select(Function(i) i.Text)))

            If category.Contains("Other") AndAlso Not String.IsNullOrWhiteSpace(txtOtherItem.Text) Then
                category = category.Replace("Other", txtOtherItem.Text.Trim())
            End If

            Dim prefix As String = GetCategoryPrefix(category)

            Try
                con.Open()

                ' Generate ItemCode after connection is open
                Dim itemCode As String = GenerateItemCode(con, prefix)

                ' Add parameters
                cmd.Parameters.AddWithValue("@PurchaseID", purchaseID)
                cmd.Parameters.AddWithValue("@AdminID", adminID)
                cmd.Parameters.AddWithValue("@ItemType", itemType)
                cmd.Parameters.AddWithValue("@Category", category)
                cmd.Parameters.AddWithValue("@ItemCode", itemCode)
                cmd.Parameters.AddWithValue("@Specification", txtSpecification.Text.Trim())
                cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text))
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text))
                cmd.Parameters.AddWithValue("@VendorSource", txtVendor.Text.Trim())
                cmd.Parameters.AddWithValue("@PaymentMethod", ddlPaymentMethod.SelectedValue)
                cmd.Parameters.AddWithValue("@PurchaseDate", Convert.ToDateTime(txtDate.Text))

                cmd.ExecuteNonQuery()
                lblMessage.Text = "Purchase entry saved successfully. Purchase ID: " & purchaseID
                ClearForm()
            Catch ex As Exception
                lblMessage.Text = "Error saving purchase: " & ex.Message
            Finally
                con.Close()
            End Try
        End Using
    End Sub


    Private Function GeneratePurchaseID() As String
        Dim newID As String = "PR"
        Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

        Using con As New SqlConnection(conStr)
            Try
                Dim cmd As New SqlCommand("SELECT COUNT(*) FROM Purchase_Table", con)
                con.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar()) + 1
                newID &= count.ToString("D4") ' e.g., PR0001, PR0002
            Catch ex As Exception
                ' If there's an error, use timestamp as fallback
                newID &= DateTime.Now.ToString("yyMMddHHmmss")
            Finally
                If con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End Using

        Return newID
    End Function

    Private Sub ClearForm()
        ' Reset form fields after successful submission
        txtSpecification.Text = String.Empty
        txtQuantity.Text = String.Empty
        txtPrice.Text = String.Empty
        txtVendor.Text = String.Empty
        txtDate.Text = String.Empty
        txtOtherItem.Text = String.Empty

        If rblItemType.Items.Count > 0 Then
            rblItemType.SelectedIndex = 0
        End If

        If ddlCategory.Items.Count > 0 Then
            ddlCategory.SelectedIndex = 0
        End If

        For Each item As ListItem In cblCategory.Items
            item.Selected = False
        Next

        divSingleCategory.Visible = True
        divMultiCategory.Visible = False
        divOtherItem.Visible = False
    End Sub
    Private Function GetCategoryPrefix(category As String) As String
        Select Case category
            Case "Flight Controller" : Return "FC"
            Case "ESC" : Return "ESC"
            Case "Motor" : Return "MTR"
            Case "Frame" : Return "FRM"
            Case "GPS Module" : Return "GPS"
            Case "Battery" : Return "BAT"
            Case "Propeller" : Return "PRP"
            Case "Transmitter" : Return "TX"
            Case "Receiver" : Return "RX"
            Case "Camera" : Return "CAM"
            Case "Gimbal" : Return "GMB"
            Case "Others" : Return "OTH"
            Case Else : Return "GEN"
        End Select
    End Function

    Private Function GenerateItemCode(con As SqlConnection, prefix As String) As String
        Dim count As Integer = 1
        Dim query As String = "SELECT MAX(ItemCode) FROM Purchase_Table WHERE ItemCode LIKE @Prefix + '%'"
        Using cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@Prefix", prefix)

            ' Open the connection if it's not already open
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                Dim lastCode As String = result.ToString()
                Dim numericPart As String = New String(lastCode.SkipWhile(Function(c) Not Char.IsDigit(c)).ToArray())
                If Integer.TryParse(numericPart, count) Then
                    count += 1
                End If
            End If
        End Using
        Return prefix & count.ToString("D4")
    End Function

End Class