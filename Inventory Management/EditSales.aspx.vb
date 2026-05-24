Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Web.UI
Partial Class WebForm11
    Inherits System.Web.UI.Page

    Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadSalesData()
        End If
    End Sub

    Private Sub LoadSalesData()
        Dim dt As New DataTable()

        Try
            Using con As New SqlConnection(conStr)
                Dim cmd As New SqlCommand("SELECT SaleID, CustomerName, Address AS CustomerAddress, ContactNo AS Contact, Product AS Category,  Specification AS ItemDescription, Quantity, AmountPaid, AmountLeft, PaymentMethod, Discount, IsReturned AS ReturnStatus FROM Sales_Table ORDER BY SaleDateTime DESC", con)
                Using sda As New SqlDataAdapter(cmd)
                    sda.Fill(dt)
                End Using
            End Using

            gvEditSales.DataSource = dt
            gvEditSales.DataBind()

        Catch ex As Exception
            Response.Write("<script>alert('Error loading data: " & ex.Message & "');</script>")
        End Try
    End Sub

    Protected Sub gvEditSales_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        gvEditSales.EditIndex = e.NewEditIndex
        LoadSalesData()
    End Sub

    Protected Sub gvEditSales_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        gvEditSales.EditIndex = -1
        LoadSalesData()
    End Sub

    Protected Sub gvEditSales_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim row As GridViewRow = gvEditSales.Rows(e.RowIndex)
        Dim saleId As String = gvEditSales.DataKeys(e.RowIndex).Value.ToString()

        ' Safely get each control
        Dim customerName As String = CType(row.FindControl("txtCustomerName"), TextBox).Text
        Dim address As String = CType(row.FindControl("txtAddress"), TextBox).Text
        Dim contact As String = CType(row.FindControl("txtContact"), TextBox).Text
        Dim category As String = CType(row.FindControl("txtCategory"), TextBox).Text
        Dim itemDesc As String = CType(row.FindControl("txtItemDesc"), TextBox).Text
        Dim quantity As Integer = Integer.Parse(CType(row.FindControl("txtQuantity"), TextBox).Text)
        Dim amountPaid As Decimal = Decimal.Parse(CType(row.FindControl("txtAmountPaid"), TextBox).Text)
        Dim amountLeft As Decimal = Decimal.Parse(CType(row.FindControl("txtAmountLeft"), TextBox).Text)
        Dim paymentMethod As String = CType(row.FindControl("txtPaymentMethod"), TextBox).Text
        Dim discount As Decimal = Decimal.Parse(CType(row.FindControl("txtDiscount"), TextBox).Text)
        Dim returnStatus As String = CType(row.FindControl("txtReturnStatus"), TextBox).Text

        Using con As New SqlConnection(conStr)
            Dim query As String = "UPDATE Sales_Table SET CustomerName=@CustomerName, Address=@Address, ContactNo=@Contact, Product=@Category, Specification=@ItemDesc, Quantity=@Quantity, AmountPaid=@AmountPaid, PaymentMethod=@PaymentMethod, Discount=@Discount, IsReturned=@ReturnStatus , ReturnDateTime=@ReturnDateTime  WHERE SaleID=@SaleID"
            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@SaleID", saleId)
                cmd.Parameters.AddWithValue("@CustomerName", customerName)
                cmd.Parameters.AddWithValue("@Address", address)
                cmd.Parameters.AddWithValue("@Contact", contact)
                cmd.Parameters.AddWithValue("@Category", category)
                cmd.Parameters.AddWithValue("@ItemDesc", itemDesc)
                cmd.Parameters.AddWithValue("@Quantity", quantity)
                cmd.Parameters.AddWithValue("@AmountPaid", amountPaid)
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod)
                cmd.Parameters.AddWithValue("@Discount", discount)
                cmd.Parameters.AddWithValue("@ReturnStatus", returnStatus)
                cmd.Parameters.AddWithValue("@ReturnDateTime", DateTime.Now)

                con.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Record updated successfully!');", True)


        gvEditSales.EditIndex = -1
        LoadSalesData()
    End Sub



    Protected Sub gvEditSales_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Dim saleID As Integer = Convert.ToInt32(gvEditSales.DataKeys(e.RowIndex).Values("SaleID"))

        Try
            Using con As New SqlConnection(conStr)
                Dim cmd As New SqlCommand("DELETE FROM Sales_Table WHERE SaleID=@SaleID", con)
                cmd.Parameters.AddWithValue("@SaleID", saleID)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            LoadSalesData()

        Catch ex As Exception
            Response.Write("<script>alert('Delete failed: " & ex.Message & "');</script>")
        End Try
    End Sub
End Class
