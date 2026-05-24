Imports System.IO
Imports System.Data.SqlClient
Imports System.Drawing

Public Class WebForm1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Optional: logic on page load
    End Sub

    Protected Sub CalculateTotalPrice(sender As Object, e As EventArgs)
        Dim quantity As Integer
        Dim pricePerItem As Decimal

        If Integer.TryParse(txtQuantity.Text, quantity) AndAlso Decimal.TryParse(txtPricePerItem.Text, pricePerItem) Then
            Dim total As Decimal = quantity * pricePerItem
            txtTotalPrice.Text = total.ToString("0.00")
        Else
            txtTotalPrice.Text = ""
        End If
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using con As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")
                con.Open()

                If String.IsNullOrWhiteSpace(txtItemName.Text) OrElse ddlCategory.SelectedIndex = 0 OrElse ddlLocation.SelectedIndex = 0 Then
                    Response.Write("<script>alert('Please fill in all required fields.');</script>")
                    Return
                End If

                ' Get the input values
                Dim itemID As String = "IT" & DateTime.Now.ToString("yyyyMMddHHmmss")
                Dim category As String = ddlCategory.SelectedValue
                Dim prefix As String = GetCategoryPrefix(category)
                Dim itemCode As String = GenerateItemCode(con, prefix) 

                Dim itemName As String = txtItemName.Text.Trim()
                Dim specification As String = txtSpecification.Text.Trim()
                Dim quantity As Integer = Convert.ToInt32(txtQuantity.Text)
                Dim pricePerItem As Decimal = Convert.ToDecimal(txtPricePerItem.Text)
                Dim totalPrice As Decimal = quantity * pricePerItem
                Dim location As String = ddlLocation.SelectedValue
                Dim dateAndTime As DateTime = DateTime.Now
                Dim updatedDateAndTime As DateTime = DateTime.Now

                ' Get the AdminID from session
                Dim adminID As String = Session("AdminID")?.ToString()
                If String.IsNullOrEmpty(adminID) Then
                    Response.Write("<script>alert('Admin not logged in.');</script>")
                    Return
                End If

                ' Convert uploaded image to binary
                Dim image As Byte() = Nothing
                If FileUpload1.HasFile Then
                    image = FileUpload1.FileBytes
                End If

                ' Insert into DB
                Dim cmd As New SqlCommand("sp_AddInventoryItem", con)
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ItemID", itemID)
                cmd.Parameters.AddWithValue("@ItemCode", itemCode)
                cmd.Parameters.AddWithValue("@AdminID", adminID)
                cmd.Parameters.AddWithValue("@ItemName", itemName)
                cmd.Parameters.AddWithValue("@Category", category)
                cmd.Parameters.AddWithValue("@Specification", specification)
                cmd.Parameters.AddWithValue("@Quantity", quantity)
                cmd.Parameters.AddWithValue("@PricePerItem", pricePerItem)
                cmd.Parameters.AddWithValue("@TotalPrice", totalPrice)
                cmd.Parameters.AddWithValue("@Image", If(image IsNot Nothing, image, DBNull.Value))
                cmd.Parameters.AddWithValue("@Location", location)
                cmd.Parameters.AddWithValue("@DateAndTime", dateAndTime)
                cmd.Parameters.AddWithValue("@UpdatedDateAndTime", updatedDateAndTime)

                cmd.ExecuteNonQuery()
                Response.Write("<script>alert('Item added successfully!');</script>")
            End Using
        Catch ex As Exception
            Response.Write("<script>alert('Error: " & ex.Message.Replace("'", "\'") & "');</script>")
        End Try
    End Sub

    ' Get prefix for selected category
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
            Case "Other" : Return "OTH"
            Case Else : Return "GEN"
        End Select
    End Function

    ' Generate ItemCode based on existing maximum value for the given prefix
    Private Function GenerateItemCode(con As SqlConnection, prefix As String) As String
        Dim count As Integer = 1
        Dim query As String = "SELECT MAX(ItemCode) FROM Inventory_Table WHERE ItemCode LIKE @Prefix + '%'"
        Using cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@Prefix", prefix)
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
