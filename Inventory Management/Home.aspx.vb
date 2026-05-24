Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Web.UI.DataVisualization.Charting

Public Class WebForm2
    Inherits System.Web.UI.Page

    Dim conn As New SqlConnection("Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True")

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadDashboardData("All", "All")
        End If
    End Sub

    Protected Sub btnApplyFilter_Click(sender As Object, e As EventArgs)
        Dim dateRange As String = ddlDateRange.SelectedValue
        Dim category As String = ddlCategory.SelectedValue
        LoadDashboardData(dateRange, category)
    End Sub

    Protected Sub btnResetFilter_Click(sender As Object, e As EventArgs)
        ddlDateRange.SelectedValue = "All"
        ddlCategory.SelectedValue = "All"
        LoadDashboardData("All", "All")
    End Sub

    Private Sub LoadDashboardData(dateRange As String, category As String)
        LoadSummaryData(dateRange, category)
        LoadInventoryData(dateRange, category)
        LoadSalesData(dateRange, category)
        LoadPurchasesData(dateRange, category)
        LoadRequestsData(dateRange, category)
        LoadInventoryChart(category)
        LoadSalesChart(dateRange)
    End Sub

    Private Sub LoadSummaryData(dateRange As String, category As String)
        Dim whereClause As String = GetWhereClause(dateRange, category, "Category", "DateAndTime")

        ' Total inventory items
        Dim inventoryQuery As String = $"SELECT COUNT(*) FROM Inventory_Table {whereClause}"
        Dim totalItems As Integer = ExecuteScalar(inventoryQuery)
        lblTotalInventory.Text = $"Total Inventory: {totalItems} items"

        ' Total sales amount
        Dim dateField As String = "SaleDateTime"
        Dim salesWhereClause As String = GetWhereClause(dateRange, category, "Category", dateField)
        Dim salesQuery As String = $"SELECT ISNULL(SUM(AmountPaid), 0) FROM Sales_Table {salesWhereClause}"
        Dim totalSales As Decimal = Convert.ToDecimal(ExecuteScalar(salesQuery))
        lblTotalSales.Text = $"Total Sales: {totalSales.ToString("C")}"

        ' Pending requests
        Dim requestsQuery As String = "SELECT COUNT(*) FROM Request_Table WHERE RequestStatus = 'Pending'"
        If category <> "All" Then
            requestsQuery += $" AND Category = '{category}'"
        End If
        Dim pendingRequests As Integer = ExecuteScalar(requestsQuery)
        lblPendingRequests.Text = $"Pending Requests: {pendingRequests}"

        ' Low stock items (less than 10)
        Dim lowStockQuery As String = $"SELECT COUNT(*) FROM Inventory_Table WHERE Quantity < 10 {If(category <> "All", $" AND Category = '{category}'", "")}"
        Dim lowStockItems As Integer = ExecuteScalar(lowStockQuery)
        lblLowStock.Text = $"Low Stock Items: {lowStockItems}"

        ' Recent purchases
        Dim purchaseWhereClause As String = GetWhereClause(dateRange, category, "Category", "PurchaseDate")
        Dim purchaseQuery As String = $"SELECT COUNT(*) FROM Purchase_Table {purchaseWhereClause}"
        Dim totalPurchases As Integer = ExecuteScalar(purchaseQuery)
        lblTotalPurchases.Text = $"Recent Purchases: {totalPurchases}"

        ' Recent returns
        Dim returnQuery As String = $"SELECT COUNT(*) FROM Sales_Table WHERE IsReturned = 1 {If(category <> "All", $" AND Product IN (SELECT ItemName FROM Inventory_Table WHERE Category = '{category}')", "")}"
        If dateRange <> "All" Then
            returnQuery += GetDateRangeCondition(dateRange, "ReturnDateTime")
        End If
        Dim totalReturns As Integer = ExecuteScalar(returnQuery)
        lblTotalReturns.Text = $"Recent Returns: {totalReturns}"
    End Sub

    Private Sub LoadInventoryData(dateRange As String, category As String)
        Dim whereClause As String = GetWhereClause(dateRange, category, "Category", "UpdatedDateAndTime")
        Dim query As String = $"SELECT TOP 10 ItemID, ItemName, Category, Quantity, PricePerItem, TotalPrice, Location, UpdatedDateAndTime FROM Inventory_Table {whereClause} ORDER BY UpdatedDateAndTime DESC"

        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter(query, conn)
            adapter.Fill(dt)
        End Using

        gvInventory.DataSource = dt
        gvInventory.DataBind()
    End Sub

    Private Sub LoadSalesData(dateRange As String, category As String)
        Dim whereClause As String = ""
        If category <> "All" Then
            whereClause = $" WHERE Product IN (SELECT ItemName FROM Inventory_Table WHERE Category = '{category}')"
        Else
            whereClause = " WHERE 1=1"
        End If

        If dateRange <> "All" Then
            whereClause += GetDateRangeCondition(dateRange, "SaleDateTime")
        End If

        Dim query As String = $"SELECT TOP 10 SaleID, CustomerName, Product, ItemCode, Quantity, Price, AmountPaid, SaleDateTime, IsReturned FROM Sales_Table {whereClause} ORDER BY SaleDateTime DESC"

        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter(query, conn)
            adapter.Fill(dt)
        End Using

        gvSales.DataSource = dt
        gvSales.DataBind()
    End Sub

    Private Sub LoadPurchasesData(dateRange As String, category As String)
        Dim whereClause As String = GetWhereClause(dateRange, category, "Category", "PurchaseDate")
        Dim query As String = $"SELECT TOP 10 PurchaseID, ItemType, ItemCode, Category, Quantity, Price, VendorSource, PurchaseDate, ReturnStatus, ReturnQuantity FROM Purchase_Table {whereClause} ORDER BY PurchaseDate DESC"

        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter(query, conn)
            adapter.Fill(dt)
        End Using

        gvPurchases.DataSource = dt
        gvPurchases.DataBind()
    End Sub

    Private Sub LoadRequestsData(dateRange As String, category As String)
        Dim whereClause As String = ""
        If category <> "All" Then
            whereClause = $" WHERE Category = '{category}'"
        Else
            whereClause = " WHERE 1=1"
        End If

        If dateRange <> "All" Then
            whereClause += GetDateRangeCondition(dateRange, "RequestDate")
        End If

        Dim query As String = $"SELECT TOP 10 RequestID, CustomerName, ItemName, Category, Quantity, Priority, RequestDate, RequestStatus, ReasonForRejection FROM Request_Table {whereClause} ORDER BY RequestDate DESC"

        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter(query, conn)
            adapter.Fill(dt)
        End Using

        gvRequests.DataSource = dt
        gvRequests.DataBind()
    End Sub

    Private Sub LoadInventoryChart(category As String)
        Dim whereClause As String = If(category <> "All", $" WHERE Category = '{category}'", "")
        Dim query As String = $"SELECT Category, SUM(Quantity) AS TotalQuantity FROM Inventory_Table {whereClause} GROUP BY Category"

        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter(query, conn)
            adapter.Fill(dt)
        End Using

        InventoryChart.Series("Inventory").Points.Clear()

        If dt.Rows.Count > 0 Then
            Dim totalQuantity As Integer = dt.AsEnumerable().Sum(Function(r) Convert.ToInt32(r("TotalQuantity")))

            For Each row As DataRow In dt.Rows
                category = row("Category").ToString()
                Dim quantity As Integer = Convert.ToInt32(row("TotalQuantity"))
                Dim percentage As Double = Math.Round((quantity / totalQuantity) * 100, 1)

                Dim point As DataPoint = InventoryChart.Series("Inventory").Points.Add(percentage)
                point.LegendText = $"{category} ({percentage}%)"
                point.Label = $"{percentage}%"

                ' Set different colors for each category
                AssignChartColor(point, category)
            Next
        End If
    End Sub

    Private Sub LoadSalesChart(dateRange As String)
        Dim groupBy As String = "CONVERT(date, SaleDateTime)"
        Dim format As String = "yyyy-MM-dd"

        Select Case dateRange
            Case "Today"
                groupBy = "DATEPART(HOUR, SaleDateTime)"
                format = "HH:00"
            Case "Week"
                groupBy = "CONVERT(date, SaleDateTime)"
                format = "yyyy-MM-dd"
            Case "Month"
                groupBy = "DAY(SaleDateTime)"
                format = "Day dd"
            Case "Year"
                groupBy = "MONTH(SaleDateTime)"
                format = "MMM"
            Case Else
                groupBy = "MONTH(SaleDateTime)"
                format = "MMM yyyy"
        End Select

        Dim dateCondition As String = GetDateRangeCondition(dateRange, "SaleDateTime")
        Dim query As String = $"SELECT {groupBy} AS DateGroup, SUM(AmountPaid) AS TotalSales FROM Sales_Table WHERE 1=1 {dateCondition} GROUP BY {groupBy} ORDER BY {groupBy}"

        Dim dt As New DataTable()
        Using adapter As New SqlDataAdapter(query, conn)
            adapter.Fill(dt)
        End Using

        SalesChart.Series("Sales").Points.Clear()
        SalesChart.ChartAreas("ChartArea1").AxisX.LabelStyle.Format = format

        For Each row As DataRow In dt.Rows
            Dim dateGroup As Object = row("DateGroup")
            Dim salesAmount As Decimal = Convert.ToDecimal(row("TotalSales"))

            Dim point As DataPoint = SalesChart.Series("Sales").Points.Add(salesAmount)

            ' Format X-axis label based on date range
            If dateRange = "Today" Then
                point.AxisLabel = $"{dateGroup}:00"
            ElseIf dateRange = "Month" Then
                point.AxisLabel = $"Day {dateGroup}"
            ElseIf dateRange = "Year" Then
                Dim monthName As String = New DateTime(DateTime.Now.Year, Convert.ToInt32(dateGroup), 1).ToString("MMM")
                point.AxisLabel = monthName
            Else
                ' Try to format as date if possible
                Try
                    If TypeOf dateGroup Is DateTime Then
                        point.AxisLabel = CType(dateGroup, DateTime).ToString(format)
                    Else
                        point.AxisLabel = dateGroup.ToString()
                    End If
                Catch
                    point.AxisLabel = dateGroup.ToString()
                End Try
            End If
        Next

        SalesChart.Series("Sales").Color = ColorTranslator.FromHtml("#4e73df")
    End Sub

    Private Function GetWhereClause(dateRange As String, category As String, categoryField As String, dateField As String) As String
        Dim whereClause As String = ""

        If category <> "All" Then
            whereClause = $" WHERE {categoryField} = '{category}'"
        Else
            whereClause = " WHERE 1=1"
        End If

        If dateRange <> "All" Then
            whereClause += GetDateRangeCondition(dateRange, dateField)
        End If

        Return whereClause
    End Function

    Private Function GetDateRangeCondition(dateRange As String, dateField As String) As String
        Select Case dateRange
            Case "Today"
                Return $" AND CONVERT(date, {dateField}) = CONVERT(date, GETDATE())"
            Case "Week"
                Return $" AND {dateField} >= DATEADD(DAY, -7, GETDATE())"
            Case "Month"
                Return $" AND {dateField} >= DATEADD(MONTH, -1, GETDATE())"
            Case "Year"
                Return $" AND {dateField} >= DATEADD(YEAR, -1, GETDATE())"
            Case Else
                Return ""
        End Select
    End Function

    Private Function ExecuteScalar(query As String) As Object
        Try
            Using cmd As New SqlCommand(query, conn)
                conn.Open()
                Dim result As Object = cmd.ExecuteScalar()
                Return If(result Is DBNull.Value, 0, result)
            End Using
        Catch ex As Exception
            ' Log error or handle it appropriately
            Return 0
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Function

    Protected Function GetSaleStatus(isReturned As Object) As String
        If isReturned IsNot Nothing AndAlso isReturned IsNot DBNull.Value Then
            If Convert.ToBoolean(isReturned) Then
                Return "<span style='color:red;font-weight:bold'>Returned</span>"
            Else
                Return "<span style='color:green;font-weight:bold'>Completed</span>"
            End If
        Else
            ' Handle the case where the value is DBNull (no data)
            Return "<span style='color:gray;font-weight:bold'>No Data</span>"
        End If
    End Function


    Protected Function GetReturnStatus(returnStatus As Object, returnQuantity As Object) As String
        If returnStatus IsNot Nothing AndAlso returnStatus.ToString() = "1" Then
            Dim quantity As Integer = If(returnQuantity IsNot Nothing, Convert.ToInt32(returnQuantity), 0)
            Return $"<span style='color:red;font-weight:bold'>Returned ({quantity})</span>"
        Else
            Return "<span style='color:green;font-weight:bold'>No Returns</span>"
        End If
    End Function

    Protected Sub gvRequests_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim status As String = DataBinder.Eval(e.Row.DataItem, "RequestStatus").ToString()

            Select Case status.ToLower()
                Case "pending"
                    e.Row.CssClass = "status-pending"
                Case "accepted"
                    e.Row.CssClass = "status-accepted"
                Case "rejected"
                    e.Row.CssClass = "status-rejected"
            End Select
        End If
    End Sub

    Private Sub AssignChartColor(point As DataPoint, category As String)
        Select Case category.ToLower()
            Case "drones"
                point.Color = ColorTranslator.FromHtml("#4e73df") ' Blue
            Case "batteries"
                point.Color = ColorTranslator.FromHtml("#1cc88a") ' Green
            Case "motors"
                point.Color = ColorTranslator.FromHtml("#36b9cc") ' Cyan
            Case "propellers"
                point.Color = ColorTranslator.FromHtml("#f6c23e") ' Yellow
            Case "camera"
                point.Color = ColorTranslator.FromHtml("#e74a3b") ' Red
            Case "controllers"
                point.Color = ColorTranslator.FromHtml("#858796") ' Gray
            Case "accessories"
                point.Color = ColorTranslator.FromHtml("#5a5c69") ' Dark Gray
            Case Else
                ' Generate a random color for other categories
                Dim rand As New Random()
                point.Color = Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256))
        End Select
    End Sub
End Class