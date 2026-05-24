Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI.WebControls
Imports System.Xml.XPath

Public Class WebForm22

    Inherits System.Web.UI.Page

    ' Connection string - update with your actual connection string
    Private connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Initialize the search fields dropdown based on default category
            PopulateSearchFields("Inventory")

            ' Initialize sort fields
            PopulateSortFields("Inventory")
        End If
    End Sub

    Protected Sub ddlSearchCategory_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' Update search fields based on the selected category
        PopulateSearchFields(ddlSearchCategory.SelectedValue)

        ' Update sort fields
        PopulateSortFields(ddlSearchCategory.SelectedValue)

        ' Clear previous search results
        gvSearchResults.DataSource = Nothing
        gvSearchResults.DataBind()
    End Sub

    Private Sub PopulateSearchFields(category As String)
        ddlSearchField.Items.Clear()

        Select Case category
            Case "Inventory"
                ddlSearchField.Items.Add(New ListItem("Item Code", "ItemCode"))
                ddlSearchField.Items.Add(New ListItem("Item Name", "ItemName"))
                ddlSearchField.Items.Add(New ListItem("Category", "Category"))
                ddlSearchField.Items.Add(New ListItem("Specification", "Specification"))
            Case "Sales"
                ddlSearchField.Items.Add(New ListItem("Sale ID", "SaleID"))
                ddlSearchField.Items.Add(New ListItem("Customer Name", "CustomerName"))
                ddlSearchField.Items.Add(New ListItem("Product", "Product"))
                ddlSearchField.Items.Add(New ListItem("Item Code", "ItemCode"))
            Case "Purchases"
                ddlSearchField.Items.Add(New ListItem("Purchase ID", "PurchaseID"))
                ddlSearchField.Items.Add(New ListItem("Item Code", "ItemCode"))
                ddlSearchField.Items.Add(New ListItem("Item Type", "ItemType"))
                ddlSearchField.Items.Add(New ListItem("Vendor Source", "VendorSource"))
            Case "Requests"
                ddlSearchField.Items.Add(New ListItem("Request ID", "RequestID"))
                ddlSearchField.Items.Add(New ListItem("Customer Name", "CustomerName"))
                ddlSearchField.Items.Add(New ListItem("Item Name", "ItemName"))
                ddlSearchField.Items.Add(New ListItem("Item Code", "ItemCode"))
                ddlSearchField.Items.Add(New ListItem("Request Status", "RequestStatus"))
            Case "Documents"
                ddlSearchField.Items.Add(New ListItem("Document ID", "DocumentID"))
                ddlSearchField.Items.Add(New ListItem("File Name", "FileName"))
                ddlSearchField.Items.Add(New ListItem("Approval Status", "IsApproved"))
        End Select
    End Sub

    Private Sub PopulateSortFields(category As String)
        ddlSortBy.Items.Clear()

        Select Case category
            Case "Inventory"
                ddlSortBy.Items.Add(New ListItem("Item ID", "ItemID"))
                ddlSortBy.Items.Add(New ListItem("Item Name", "ItemName"))
                ddlSortBy.Items.Add(New ListItem("Category", "Category"))
                ddlSortBy.Items.Add(New ListItem("Quantity", "Quantity"))
                ddlSortBy.Items.Add(New ListItem("Date Added", "DateAndTime"))
            Case "Sales"
                ddlSortBy.Items.Add(New ListItem("Sale ID", "SaleID"))
                ddlSortBy.Items.Add(New ListItem("Customer Name", "CustomerName"))
                ddlSortBy.Items.Add(New ListItem("Amount Paid", "AmountPaid"))
                ddlSortBy.Items.Add(New ListItem("Sale Date", "SaleDateTime"))
            Case "Purchases"
                ddlSortBy.Items.Add(New ListItem("Purchase ID", "PurchaseID"))
                ddlSortBy.Items.Add(New ListItem("Item Type", "ItemType"))
                ddlSortBy.Items.Add(New ListItem("Price", "Price"))
                ddlSortBy.Items.Add(New ListItem("Purchase Date", "PurchaseDate"))
            Case "Requests"
                ddlSortBy.Items.Add(New ListItem("Request ID", "RequestID"))
                ddlSortBy.Items.Add(New ListItem("Customer Name", "CustomerName"))
                ddlSortBy.Items.Add(New ListItem("Priority", "Priority"))
                ddlSortBy.Items.Add(New ListItem("Request Date", "RequestDate"))
            Case "Documents"
                ddlSortBy.Items.Add(New ListItem("Document ID", "DocumentID"))
                ddlSortBy.Items.Add(New ListItem("File Name", "FileName"))
                ddlSortBy.Items.Add(New ListItem("Upload Date", "UploadDate"))
        End Select
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        PerformSearch()
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs)
        ' Clear all search fields
        txtSearchValue.Text = String.Empty
        ddlLocation.SelectedIndex = 0
        txtDateFrom.Text = String.Empty
        txtDateTo.Text = String.Empty
        ddlSortBy.SelectedIndex = 0
        ddlSortOrder.SelectedIndex = 0

        ' Clear the grid
        gvSearchResults.DataSource = Nothing
        gvSearchResults.DataBind()
    End Sub

    Protected Sub btnExport_Click(sender As Object, e As EventArgs)
        ExportToExcel()
    End Sub

    Protected Sub gvSearchResults_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvSearchResults.PageIndex = e.NewPageIndex
        PerformSearch()
    End Sub

    Private Sub PerformSearch()
        Dim searchCategory As String = ddlSearchCategory.SelectedValue
        Dim searchField As String = ddlSearchField.SelectedValue
        Dim searchValue As String = txtSearchValue.Text.Trim()
        Dim location As String = ddlLocation.SelectedValue
        Dim dateFrom As String = txtDateFrom.Text.Trim()
        Dim dateTo As String = txtDateTo.Text.Trim()
        Dim sortBy As String = ddlSortBy.SelectedValue
        Dim sortOrder As String = ddlSortOrder.SelectedValue

        Dim tableName As String = String.Empty
        Dim dateFieldName As String = String.Empty

        ' Set the table name based on the search category
        Select Case searchCategory
            Case "Inventory"
                tableName = "Inventory_Table"
                dateFieldName = "DateAndTime"
            Case "Sales"
                tableName = "Sales_Table"
                dateFieldName = "SaleDateTime"
            Case "Purchases"
                tableName = "Purchase_Table"
                dateFieldName = "PurchaseDate"
            Case "Requests"
                tableName = "Request_Table"
                dateFieldName = "RequestDate"
            Case "Documents"
                tableName = "Document_Table"
                dateFieldName = "UploadDate"
        End Select

        ' Build SQL query
        Dim sqlQuery As New StringBuilder("SELECT * FROM " & tableName & " WHERE 1=1")

        ' Add search value condition if provided
        If Not String.IsNullOrEmpty(searchValue) Then
            sqlQuery.Append(" AND " & searchField & " LIKE @searchValue")
        End If

        ' Add location condition if provided
        If Not String.IsNullOrEmpty(location) Then
            ' Check if the table has a Location field
            If searchCategory = "Inventory" OrElse searchCategory = "Requests" Then
                sqlQuery.Append(" AND [Location] = @location")
            End If
        End If

        ' Add date range conditions if provided
        If Not String.IsNullOrEmpty(dateFrom) Then
            sqlQuery.Append(" AND " & dateFieldName & " >= @dateFrom")
        End If

        If Not String.IsNullOrEmpty(dateTo) Then
            sqlQuery.Append(" AND " & dateFieldName & " <= @dateTo")
        End If

        ' Add sorting
        sqlQuery.Append(" ORDER BY " & sortBy & " " & sortOrder)

        ' Execute the query
        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(sqlQuery.ToString(), connection)
                ' Add parameters
                If Not String.IsNullOrEmpty(searchValue) Then
                    command.Parameters.AddWithValue("@searchValue", "%" & searchValue & "%")
                End If

                If Not String.IsNullOrEmpty(location) Then
                    command.Parameters.AddWithValue("@location", location)
                End If

                If Not String.IsNullOrEmpty(dateFrom) Then
                    command.Parameters.AddWithValue("@dateFrom", DateTime.Parse(dateFrom))
                End If

                If Not String.IsNullOrEmpty(dateTo) Then
                    command.Parameters.AddWithValue("@dateTo", DateTime.Parse(dateTo).AddDays(1).AddSeconds(-1))
                End If

                Try
                    connection.Open()
                    Dim adapter As New SqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Configure the grid columns based on the data
                    ConfigureGridColumns(dataTable, searchCategory)

                    ' Bind the data
                    gvSearchResults.DataSource = dataTable
                    gvSearchResults.DataBind()

                    ' Store the query results in session for export
                    Session("SearchResults") = dataTable

                Catch ex As Exception
                    litDebug.Text = "Error: " & ex.Message
                    litDebug.Visible = True
                End Try
            End Using
        End Using
    End Sub

    Private Sub ConfigureGridColumns(dataTable As DataTable, category As String)
        gvSearchResults.Columns.Clear()

        ' Add BoundField columns for each data column
        For Each column As DataColumn In dataTable.Columns
            ' Skip large binary fields like image
            If column.DataType = GetType(Byte()) Then
                Continue For
            End If

            Dim field As New BoundField()
            field.DataField = column.ColumnName
            field.HeaderText = FormatColumnHeader(column.ColumnName)

            ' Format date columns
            If column.DataType = GetType(DateTime) Then
                field.DataFormatString = "{0:MM/dd/yyyy hh:mm tt}"
                field.HtmlEncode = False
            End If

            ' Format boolean columns
            If column.DataType = GetType(Boolean) Then
                field.DataFormatString = "{0:Yes;No;-}"
                field.HtmlEncode = False
            End If

            gvSearchResults.Columns.Add(field)
        Next
    End Sub

    Private Function FormatColumnHeader(columnName As String) As String
        ' Splits camel case and adds spaces
        Dim result As String = columnName

        ' Add space before capital letters that aren't at the start
        For i As Integer = result.Length - 1 To 1 Step -1
            If Char.IsUpper(result(i)) AndAlso Not Char.IsUpper(result(i - 1)) Then
                result = result.Insert(i, " ")
            End If
        Next

        Return result
    End Function

    Private Sub ExportToExcel()
        ' Get the data from session
        If Session("SearchResults") IsNot Nothing Then
            Dim dataTable As DataTable = DirectCast(Session("SearchResults"), DataTable)

            If dataTable.Rows.Count > 0 Then
                ' Create Excel file
                Response.Clear()
                Response.Buffer = True
                Response.AddHeader("content-disposition", "attachment;filename=SearchResults.xls")
                Response.Charset = ""
                Response.ContentType = "application/vnd.ms-excel"

                Using sw As New StringWriter()
                    Using hw As New System.Web.UI.HtmlTextWriter(sw)
                        ' Create a table to contain the data
                        Dim table As New Table()
                        table.GridLines = GridLines.Both

                        ' Add header row
                        Dim headerRow As New TableRow()

                        For Each column As DataColumn In dataTable.Columns
                            ' Skip large binary fields like image
                            If column.DataType = GetType(Byte()) Then
                                Continue For
                            End If

                            Dim headerCell As New TableCell()
                            headerCell.Text = FormatColumnHeader(column.ColumnName)
                            headerCell.Style.Add("background-color", "#f2f2f2")
                            headerCell.Style.Add("font-weight", "bold")
                            headerRow.Cells.Add(headerCell)
                        Next

                        table.Rows.Add(headerRow)

                        ' Add data rows
                        For Each row As DataRow In dataTable.Rows
                            Dim tableRow As New TableRow()

                            For Each column As DataColumn In dataTable.Columns
                                ' Skip large binary fields like image
                                If column.DataType = GetType(Byte()) Then
                                    Continue For
                                End If

                                Dim cell As New TableCell()

                                ' Format values properly
                                If column.DataType = GetType(DateTime) Then
                                    If Not IsDBNull(row(column)) Then
                                        cell.Text = Convert.ToDateTime(row(column)).ToString("MM/dd/yyyy hh:mm tt")
                                    End If
                                ElseIf column.DataType = GetType(Boolean) Then
                                    cell.Text = If(Convert.ToBoolean(row(column)), "Yes", "No")
                                Else
                                    cell.Text = row(column).ToString()
                                End If

                                tableRow.Cells.Add(cell)
                            Next

                            table.Rows.Add(tableRow)
                        Next

                        ' Render the table to the writer
                        table.RenderControl(hw)

                        ' Write the string to the response
                        Response.Output.Write(sw.ToString())
                        Response.Flush()
                        Response.End()
                    End Using
                End Using
            End If
        End If
    End Sub
End Class