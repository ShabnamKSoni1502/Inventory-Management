Imports System.Data.SqlClient
Imports System.Drawing

Public Class WebForm9
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            divOtherProduct.Visible = False
        End If
    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim name As String = txtCustomerName.Text.Trim()
        Dim contact As String = txtContact.Text.Trim()
        Dim address As String = txtAddress.Text.Trim()
        Dim saleDate As Date = Date.Parse(txtDate.Text)
        Dim category As String = DropDownList1.SelectedValue
        Dim product As String = If(category = "Others", txtOtherProduct.Text.Trim(), category)
        Dim prefix As String = GetCategoryPrefix(category)
        Dim spec As String = txtSpec.Text.Trim()
        Dim price As Decimal = Decimal.Parse(txtPrice.Text)
        Dim quantity As Integer = Integer.Parse(txtQty.Text)
        Dim paidAmount As Decimal = Decimal.Parse(txtPaidAmount.Text)
        Dim discount As Decimal = If(String.IsNullOrWhiteSpace(txtDiscount.Text), 0, Decimal.Parse(txtDiscount.Text))
        Dim paymentMethod As String = ddlPaymentMethod.SelectedValue
        Dim itemCode As String = ""
        Dim amountLeft As Decimal = 0

        Try
            Using con As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")
                con.Open()

                ' Generate Item Code
                itemCode = GenerateItemCode(con, prefix)

                ' Calculate Amount Left
                Dim totalAmount As Decimal = (price * quantity) - discount
                amountLeft = totalAmount - paidAmount
                txtAmountLeft.Text = amountLeft.ToString("0.00")

                ' Save to database using stored procedure
                Using cmd As New SqlCommand("sp_AddNewSale1", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CustomerName", name)
                    cmd.Parameters.AddWithValue("@ContactNo", contact)
                    cmd.Parameters.AddWithValue("@Address", address)
                    cmd.Parameters.AddWithValue("@SaleDateTime", saleDate)
                    cmd.Parameters.AddWithValue("@Product", product)
                    cmd.Parameters.AddWithValue("@ItemCode", itemCode)
                    cmd.Parameters.AddWithValue("@Specification", spec)
                    cmd.Parameters.AddWithValue("@Price", price)
                    cmd.Parameters.AddWithValue("@Quantity", quantity)
                    cmd.Parameters.AddWithValue("@AmountPaid", paidAmount)
                    cmd.Parameters.AddWithValue("@Discount", discount)
                    cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod)


                    cmd.ExecuteNonQuery()
                End Using
                con.Close()
            End Using

            lblMessage.Text = $"Sale entry recorded for {name}. Payment method: {paymentMethod}. Amount left: ₹{amountLeft:N2}"
            lblMessage.ForeColor = System.Drawing.Color.Green
            ClearFields()

        Catch ex As Exception
            lblMessage.Text = "Error: " & ex.Message
            lblMessage.ForeColor = System.Drawing.Color.Red
        End Try
    End Sub

    Protected Sub ddlProduct_SelectedIndexChanged(sender As Object, e As EventArgs)
        If DropDownList1.SelectedValue = "Others" Then
            divOtherProduct.Visible = True
        Else
            divOtherProduct.Visible = False
            txtOtherProduct.Text = ""
        End If
    End Sub

    Private Sub ClearFields()
        txtCustomerName.Text = ""
        txtContact.Text = ""
        txtAddress.Text = ""
        txtDate.Text = ""
        DropDownList1.SelectedIndex = 0
        txtOtherProduct.Text = ""
        txtSpec.Text = ""
        txtPrice.Text = ""
        txtQty.Text = ""
        txtPaidAmount.Text = ""
        txtDiscount.Text = ""
        ddlPaymentMethod.SelectedIndex = 0
        txtAmountLeft.Text = ""
        divOtherProduct.Visible = False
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
        Dim query As String = "SELECT MAX(ItemCode) FROM Sales_Table WHERE ItemCode LIKE @Prefix + '%'"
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
