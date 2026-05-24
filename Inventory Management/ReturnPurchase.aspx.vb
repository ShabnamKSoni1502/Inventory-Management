Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Class WebForm15
    Inherits System.Web.UI.Page

    ' Connection string (Replace with your connection string)
    Private connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    ' Page Load to bind data to GridView
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindPurchasesGrid()
        End If
    End Sub

    ' Method to bind data to the GridView
    Private Sub BindPurchasesGrid()
        ' Corrected SQL query to select only specific columns
        Dim query As String = "SELECT [PurchaseID], [ItemType], [Category], [Specification], [Quantity], [Price], [PaymentMethod], [VendorSource], [ReturnStatus], [RefundStatus] FROM [DroneInventoryDB].[dbo].[Purchase_Table]"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                conn.Open()
                Dim dt As New DataTable()
                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
                gvPurchases.DataSource = dt
                gvPurchases.DataBind()

                ' Update button text based on status
                For Each row As GridViewRow In gvPurchases.Rows
                    Dim returnStatus As String = dt.Rows(row.RowIndex)("ReturnStatus").ToString()
                    Dim refundStatus As String = dt.Rows(row.RowIndex)("RefundStatus").ToString()

                    Dim btnReturn As Button = CType(row.FindControl("btnReturn"), Button)
                    Dim btnRefund As Button = CType(row.FindControl("btnRefund"), Button)

                    If returnStatus = "Returned" Then
                        btnReturn.Text = "Returned"
                        btnReturn.Enabled = False
                    End If

                    If refundStatus = "Refunded" Then
                        btnRefund.Text = "Refunded"
                        btnRefund.Enabled = False
                    End If
                Next
            End Using
        End Using
    End Sub

    ' Handle Row Command for Purchase Return
    Protected Sub gvPurchases_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "ReturnItem" Then
            Dim index As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = gvPurchases.Rows(index)

            ' Get the purchase details
            Dim purchaseID As String = row.Cells(0).Text
            Dim itemName As String = row.Cells(2).Text

            ' Display selected product
            lblSelectedProduct.Text = "Returning: " & itemName
            returnForm.Visible = True

            ' Store the PurchaseID in a hidden field for later use
            hfPurchaseID.Value = purchaseID

            ' Update button text
            Dim btnReturn As Button = CType(row.FindControl("btnReturn"), Button)
            btnReturn.Text = "Returned"
            btnReturn.Enabled = False

        ElseIf e.CommandName = "RefundItem" Then
            ' Process refund when Refund button is clicked
            Dim index As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = gvPurchases.Rows(index)
            Dim purchaseID As String = row.Cells(0).Text

            ' Update the database to set RefundStatus as "Refunded" and add RefundDate
            Using conn As New SqlConnection(connectionString)
                Dim query As String = "UPDATE [DroneInventoryDB].[dbo].[Purchase_Table] 
                                      SET [RefundStatus] = 'Refunded', [RefundDate] = GETDATE()
                                      WHERE [PurchaseID] = @PurchaseID"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@PurchaseID", purchaseID)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Update button text
            Dim btnRefund As Button = CType(row.FindControl("btnRefund"), Button)
            btnRefund.Text = "Refunded"
            btnRefund.Enabled = False

            ' Refresh the GridView to show updated data
            BindPurchasesGrid()

            ' Show success message
            Response.Write("<script>alert('Refund processed successfully.');</script>")
        End If
    End Sub

    ' Handle Submit Return button click
    Protected Sub btnSubmitReturn_Click(sender As Object, e As EventArgs)
        ' Get the PurchaseID from the hidden field
        Dim purchaseID As String = hfPurchaseID.Value

        ' Get the return details from the form
        Dim returnQty As Integer = Convert.ToInt32(txtReturnQty.Text)
        Dim reason As String = txtReason.Text
        Dim refundRequired As String = ddlRefund.SelectedValue

        ' SQL to update the Return details in the database
        Dim query As String = "UPDATE [DroneInventoryDB].[dbo].[Purchase_Table] 
                               SET [ReturnQuantity] = @ReturnQuantity, [ReasonForReturn] = @ReasonForReturn, [ReturnStatus] = 'Returned', [RefundStatus] = @RefundStatus, [ReturnDate] = GETDATE()
                               WHERE [PurchaseID] = @PurchaseID"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@PurchaseID", purchaseID)
                cmd.Parameters.AddWithValue("@ReturnQuantity", returnQty)
                cmd.Parameters.AddWithValue("@ReasonForReturn", reason)
                cmd.Parameters.AddWithValue("@RefundStatus", If(refundRequired = "Yes", "Pending", "No"))

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' After updating, refresh the GridView to show the changes
        BindPurchasesGrid()

        ' Show success message
        lblMessage.Text = "Return request submitted successfully."
        lblMessage.ForeColor = Drawing.Color.Green

        ' Hide the return form
        returnForm.Visible = False
    End Sub

    ' Handle Cancel Return button click
    Protected Sub btnCancelReturn_Click(sender As Object, e As EventArgs)
        returnForm.Visible = False
        lblMessage.Text = "Return process cancelled."
        lblMessage.ForeColor = Drawing.Color.Red
    End Sub

    ' Load Data from Purchase Table (Similar to LoadSalesData)
    Private Sub LoadPurchasesData()
        Dim dt As New DataTable()

        Try
            Using con As New SqlConnection(connectionString)
                Dim cmd As New SqlCommand("SELECT [PurchaseID], [ItemType], [Category], [Specification], [Quantity], [Price], [PaymentMethod], [VendorSource], [ReturnStatus], [RefundStatus] FROM [DroneInventoryDB].[dbo].[Purchase_Table] ORDER BY PurchaseDate DESC", con)
                Using sda As New SqlDataAdapter(cmd)
                    sda.Fill(dt)
                End Using
            End Using

            gvPurchases.DataSource = dt
            gvPurchases.DataBind()

            ' Update button text based on status
            For Each row As GridViewRow In gvPurchases.Rows
                Dim returnStatus As String = dt.Rows(row.RowIndex)("ReturnStatus").ToString()
                Dim refundStatus As String = dt.Rows(row.RowIndex)("RefundStatus").ToString()

                Dim btnReturn As Button = CType(row.FindControl("btnReturn"), Button)
                Dim btnRefund As Button = CType(row.FindControl("btnRefund"), Button)

                If returnStatus = "Returned" Then
                    btnReturn.Text = "Returned"
                    btnReturn.Enabled = False
                End If

                If refundStatus = "Refunded" Then
                    btnRefund.Text = "Refunded"
                    btnRefund.Enabled = False
                End If
            Next

        Catch ex As Exception
            Response.Write("<script>alert('Error loading data: " & ex.Message & "');</script>")
        End Try
    End Sub

    ' Handle Row Editing (Similar to Sales Edit)
    Protected Sub gvPurchases_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        gvPurchases.EditIndex = e.NewEditIndex
        LoadPurchasesData()
    End Sub

    ' Handle Row Cancel Editing (Similar to Sales Cancel Edit)
    Protected Sub gvPurchases_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        gvPurchases.EditIndex = -1
        LoadPurchasesData()
    End Sub

    ' Handle Row Updating (Similar to Sales Update)
    Protected Sub gvPurchases_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim row As GridViewRow = gvPurchases.Rows(e.RowIndex)
        Dim purchaseID As String = gvPurchases.DataKeys(e.RowIndex).Value.ToString()

        ' Safely get each control
        Dim itemType As String = CType(row.FindControl("txtItemType"), TextBox).Text
        Dim category As String = CType(row.FindControl("txtCategory"), TextBox).Text
        Dim specification As String = CType(row.FindControl("txtSpecification"), TextBox).Text
        Dim quantity As Integer = Integer.Parse(CType(row.FindControl("txtQuantity"), TextBox).Text)
        Dim price As Decimal = Decimal.Parse(CType(row.FindControl("txtPrice"), TextBox).Text)
        Dim paymentMethod As String = CType(row.FindControl("txtPaymentMethod"), TextBox).Text
        Dim vendorSource As String = CType(row.FindControl("txtVendorSource"), TextBox).Text

        Using con As New SqlConnection(connectionString)
            Dim query As String = "UPDATE [DroneInventoryDB].[dbo].[Purchase_Table] 
                                   SET [ItemType] = @ItemType, [Category] = @Category, [Specification] = @Specification, [Quantity] = @Quantity, [Price] = @Price, [PaymentMethod] = @PaymentMethod, [VendorSource] = @VendorSource
                                   WHERE [PurchaseID] = @PurchaseID"

            Using cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@PurchaseID", purchaseID)
                cmd.Parameters.AddWithValue("@ItemType", itemType)
                cmd.Parameters.AddWithValue("@Category", category)
                cmd.Parameters.AddWithValue("@Specification", specification)
                cmd.Parameters.AddWithValue("@Quantity", quantity)
                cmd.Parameters.AddWithValue("@Price", price)
                cmd.Parameters.AddWithValue("@PaymentMethod", paymentMethod)
                cmd.Parameters.AddWithValue("@VendorSource", vendorSource)

                con.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

        gvPurchases.EditIndex = -1
        LoadPurchasesData()
    End Sub

    ' Handle Row Deleting (Similar to Sales Delete)
    Protected Sub gvPurchases_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Dim purchaseID As String = gvPurchases.DataKeys(e.RowIndex).Values("PurchaseID").ToString()

        Try
            Using con As New SqlConnection(connectionString)
                Dim cmd As New SqlCommand("DELETE FROM [DroneInventoryDB].[dbo].[Purchase_Table] WHERE [PurchaseID] = @PurchaseID", con)
                cmd.Parameters.AddWithValue("@PurchaseID", purchaseID)
                con.Open()
                cmd.ExecuteNonQuery()
            End Using

            LoadPurchasesData()

        Catch ex As Exception
            Response.Write("<script>alert('Delete failed: " & ex.Message & "');</script>")
        End Try
    End Sub
End Class