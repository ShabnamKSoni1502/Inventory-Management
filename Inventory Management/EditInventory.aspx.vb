Imports System.Data.SqlClient
Imports System.IO
Imports System.Data
Imports System.Web.UI

Public Class WebForm7
    Inherits System.Web.UI.Page

    ' Ensure controls are declared at class level
    Protected WithEvents gvInventory As GridView
    Protected WithEvents lblCategory As Label

    Dim con As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim category As String = Request.QueryString("category")
            BindInventoryData(category)
        End If
    End Sub

    Private Sub BindInventoryData(ByVal category As String)
        Dim query As String = "SELECT ItemID,ItemCode, ItemName, Specification, Location, PricePerItem, Quantity, Image FROM Inventory_Table WHERE Category = @Category ORDER BY DateAndTime"

        Using cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@Category", category)
            Dim adapter As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            If dt.Rows.Count > 0 Then
                gvInventory.DataSource = dt
                gvInventory.DataBind()
                lblCategory.Text = category
            Else
                lblCategory.Text = "No data found for " & category
            End If
        End Using
    End Sub

    Protected Sub gvInventory_RowEditing(sender As Object, e As GridViewEditEventArgs)
        gvInventory.EditIndex = e.NewEditIndex
        Dim category As String = Request.QueryString("category")
        BindInventoryData(category)
    End Sub

    Protected Sub gvInventory_RowUpdating(sender As Object, e As GridViewUpdateEventArgs)
        Dim row As GridViewRow = gvInventory.Rows(e.RowIndex)
        Dim itemID As Integer = Convert.ToInt32(gvInventory.DataKeys(e.RowIndex).Value)

        Dim itemCode As String = CType(row.FindControl("txtItemCode"), TextBox).Text
        Dim specification As String = CType(row.FindControl("txtSpecification"), TextBox).Text
        Dim location As String = CType(row.FindControl("txtLocation"), TextBox).Text
        Dim pricePerItem As Decimal = Convert.ToDecimal(CType(row.FindControl("txtPricePerItem"), TextBox).Text)
        Dim quantity As Integer = Convert.ToInt32(CType(row.FindControl("txtQuantity"), TextBox).Text)

        Dim fileUpload As FileUpload = CType(row.FindControl("fuImage"), FileUpload)


        Dim con As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")
        con.Open()

        Dim query As String = "UPDATE Inventory_Table SET ItemCode=@ItemCode, Specification=@Specification, Location=@Location, PricePerItem=@Price, Quantity=@Quantity WHERE ItemID=@ItemID"

        Using cmd As New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@ItemCode", itemCode)
            cmd.Parameters.AddWithValue("@Specification", specification)
            cmd.Parameters.AddWithValue("@Location", location)
            cmd.Parameters.AddWithValue("@Price", pricePerItem)
            cmd.Parameters.AddWithValue("@Quantity", quantity)
            cmd.Parameters.AddWithValue("@ItemID", itemID)
            cmd.ExecuteNonQuery()
        End Using

        ' Optional: Update image if a new file is uploaded
        If fileUpload.HasFile Then
            Dim imageBytes(fileUpload.PostedFile.ContentLength - 1) As Byte
            fileUpload.PostedFile.InputStream.Read(imageBytes, 0, imageBytes.Length)

            Dim imgQuery As String = "UPDATE Inventory_Table SET ItemImage=@Image WHERE ItemID=@ItemID"
            Using imgCmd As New SqlCommand(imgQuery, con)
                imgCmd.Parameters.AddWithValue("@Image", imageBytes)
                imgCmd.Parameters.AddWithValue("@ItemID", itemID)
                imgCmd.ExecuteNonQuery()
            End Using
        End If

        con.Close()
        Dim category As String = Request.QueryString("category")
        gvInventory.EditIndex = -1
        BindInventoryData(category)
    End Sub

    Protected Sub gvInventory_RowCancelingEdit(sender As Object, e As GridViewCancelEditEventArgs)
        gvInventory.EditIndex = -1
        Dim category As String = Request.QueryString("category")
        BindInventoryData(category)
    End Sub

    Protected Sub gvInventory_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim itemID As String = gvInventory.DataKeys(e.RowIndex).Value.ToString()

        Dim cmd As New SqlCommand("DELETE FROM Inventory_Table WHERE ItemID = @ItemID", con)
        cmd.Parameters.AddWithValue("@ItemID", itemID)

        Try
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            lblCategory.Text = "Error: " & ex.Message
        End Try

        Dim category As String = Request.QueryString("category")
        BindInventoryData(category)
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs)
        Response.Redirect("UpdateInventory.aspx")
    End Sub
End Class
