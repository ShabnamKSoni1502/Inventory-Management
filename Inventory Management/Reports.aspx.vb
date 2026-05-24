Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Configuration

Public Class WebForm17
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadInventoryReport()
        End If
    End Sub

    Private Sub LoadInventoryReport()
        Try
            Dim connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

            Dim reportData As New DataTable()

            ' Add columns to match the GridView
            reportData.Columns.Add("SerialNo", GetType(Integer))
            reportData.Columns.Add("Category", GetType(String))
            reportData.Columns.Add("DateAdded", GetType(String))
            reportData.Columns.Add("StockBefore", GetType(Integer))
            reportData.Columns.Add("TotalSales", GetType(Integer))
            reportData.Columns.Add("StockInHand", GetType(Integer))
            reportData.Columns.Add("TotalPurchased", GetType(Integer))
            reportData.Columns.Add("SalesRevenue", GetType(Decimal))
            reportData.Columns.Add("PurchaseRevenue", GetType(Decimal))
            reportData.Columns.Add("ProfitPercent", GetType(Decimal))
            reportData.Columns.Add("LossPercent", GetType(Decimal))
            reportData.Columns.Add("Date", GetType(String))

            Using connection As New SqlConnection(connectionString)
                connection.Open()

                ' Query to get distinct categories from Inventory
                Dim categoriesCmd As New SqlCommand("SELECT DISTINCT Category FROM Inventory_Table", connection)
                Dim categoriesReader As SqlDataReader = categoriesCmd.ExecuteReader()

                Dim categories As New List(Of String)()
                While categoriesReader.Read()
                    categories.Add(categoriesReader("Category").ToString())
                End While
                categoriesReader.Close()

                Dim serialNo As Integer = 1

                ' For each category, calculate required metrics
                For Each category As String In categories
                    ' Get inventory data
                    Dim inventoryCmd As New SqlCommand("SELECT SUM(Quantity) AS TotalStock, MIN(DateAndTime) AS DateAdded FROM Inventory_Table WHERE Category = @Category", connection)
                    inventoryCmd.Parameters.AddWithValue("@Category", category)
                    Dim inventoryReader As SqlDataReader = inventoryCmd.ExecuteReader()

                    Dim stockInHand As Integer = 0
                    Dim dateAdded As String = String.Empty

                    If inventoryReader.Read() Then
                        stockInHand = If(inventoryReader("TotalStock") IsNot DBNull.Value, Convert.ToInt32(inventoryReader("TotalStock")), 0)
                        dateAdded = If(inventoryReader("DateAdded") IsNot DBNull.Value, Convert.ToDateTime(inventoryReader("DateAdded")).ToString("yyyy-MM-dd"), String.Empty)
                    End If
                    inventoryReader.Close()

                    ' Get sales data
                    Dim salesCmd As New SqlCommand("SELECT SUM(Quantity) AS TotalSales, SUM(Price * Quantity) AS SalesRevenue FROM Sales_Table WHERE Product = @Category", connection)
                    salesCmd.Parameters.AddWithValue("@Category", category)
                    Dim salesReader As SqlDataReader = salesCmd.ExecuteReader()

                    Dim totalSales As Integer = 0
                    Dim salesRevenue As Decimal = 0

                    If salesReader.Read() Then
                        totalSales = If(salesReader("TotalSales") IsNot DBNull.Value, Convert.ToInt32(salesReader("TotalSales")), 0)
                        salesRevenue = If(salesReader("SalesRevenue") IsNot DBNull.Value, Convert.ToDecimal(salesReader("SalesRevenue")), 0)
                    End If
                    salesReader.Close()

                    ' Get purchase data
                    Dim purchaseCmd As New SqlCommand("SELECT SUM(Quantity) AS TotalPurchased, SUM(Price * Quantity) AS PurchaseRevenue FROM Purchase_Table WHERE Category = @Category", connection)
                    purchaseCmd.Parameters.AddWithValue("@Category", category)
                    Dim purchaseReader As SqlDataReader = purchaseCmd.ExecuteReader()

                    Dim totalPurchased As Integer = 0
                    Dim purchaseRevenue As Decimal = 0

                    If purchaseReader.Read() Then
                        totalPurchased = If(purchaseReader("TotalPurchased") IsNot DBNull.Value, Convert.ToInt32(purchaseReader("TotalPurchased")), 0)
                        purchaseRevenue = If(purchaseReader("PurchaseRevenue") IsNot DBNull.Value, Convert.ToDecimal(purchaseReader("PurchaseRevenue")), 0)
                    End If
                    purchaseReader.Close()

                    ' Calculate metrics
                    Dim stockBefore As Integer = stockInHand + totalSales - totalPurchased
                    If stockBefore < 0 Then stockBefore = 0 ' Ensure we don't have negative stock

                    ' Calculate profit/loss percentages
                    Dim profitPercent As Decimal = 0
                    Dim lossPercent As Decimal = 0

                    If purchaseRevenue > 0 Then
                        If salesRevenue > purchaseRevenue Then
                            profitPercent = Math.Round(((salesRevenue - purchaseRevenue) / purchaseRevenue) * 100, 2)
                        ElseIf purchaseRevenue > salesRevenue Then
                            lossPercent = Math.Round(((purchaseRevenue - salesRevenue) / purchaseRevenue) * 100, 2)
                        End If
                    End If

                    ' Add row to report data
                    Dim row As DataRow = reportData.NewRow()
                    row("SerialNo") = serialNo
                    row("Category") = category
                    row("DateAdded") = dateAdded
                    row("StockBefore") = stockBefore
                    row("TotalSales") = totalSales
                    row("StockInHand") = stockInHand
                    row("TotalPurchased") = totalPurchased
                    row("SalesRevenue") = salesRevenue
                    row("PurchaseRevenue") = purchaseRevenue
                    row("ProfitPercent") = profitPercent
                    row("LossPercent") = lossPercent
                    row("Date") = DateTime.Now.ToString("yyyy-MM-dd")

                    reportData.Rows.Add(row)
                    serialNo += 1
                Next
            End Using

            ' Bind data to GridView
            gvReport.DataSource = reportData
            gvReport.DataBind()

            ' Format the currency columns
            For Each row As GridViewRow In gvReport.Rows
                row.Cells(7).Text = String.Format("{0:C}", Decimal.Parse(row.Cells(7).Text)) ' SalesRevenue
                row.Cells(8).Text = String.Format("{0:C}", Decimal.Parse(row.Cells(8).Text)) ' PurchaseRevenue
                row.Cells(9).Text = String.Format("{0:0.00}%", Decimal.Parse(row.Cells(9).Text)) ' ProfitPercent
                row.Cells(10).Text = String.Format("{0:0.00}%", Decimal.Parse(row.Cells(10).Text)) ' LossPercent
            Next

        Catch ex As Exception
            ' Log the error and display a message
            System.Diagnostics.Debug.WriteLine("Error loading inventory report: " & ex.Message)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Error loading inventory report. Please try again later.');", True)
        End Try
    End Sub

    Protected Sub btnExportExcel_Click(sender As Object, e As EventArgs)
        Try
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=InventoryReport_" & DateTime.Now.ToString("yyyyMMdd") & ".xls")
            Response.Charset = ""
            Response.ContentType = "application/vnd.ms-excel"

            Dim sw As New StringWriter()
            Dim hw As New HtmlTextWriter(sw)

            ' Create a table to render to Excel with better formatting
            Dim table As New Table()
            table.CssClass = "report-table"

            ' Add header row
            Dim headerRow As New TableRow()
            headerRow.BackColor = System.Drawing.ColorTranslator.FromHtml("#2c3e50")
            headerRow.ForeColor = System.Drawing.Color.White
            headerRow.Font.Bold = True

            ' Add header cells
            Dim headers As String() = {"S.No", "Category", "Date Added", "Stock Before", "Total Sales",
                                       "Stock In Hand", "Total Purchased", "Sales Revenue",
                                       "Purchase Revenue", "Profit %", "Loss %", "Date"}

            For Each header As String In headers
                Dim cell As New TableCell()
                cell.Text = header
                headerRow.Cells.Add(cell)
            Next

            table.Rows.Add(headerRow)

            ' Add data rows from GridView
            For Each gvRow As GridViewRow In gvReport.Rows
                Dim row As New TableRow()

                ' Add all cells from the GridView row
                For i As Integer = 0 To gvRow.Cells.Count - 1
                    Dim cell As New TableCell()
                    cell.Text = gvRow.Cells(i).Text

                    ' Format currency cells (Sales Revenue and Purchase Revenue)
                    If i = 7 Or i = 8 Then
                        cell.HorizontalAlign = HorizontalAlign.Right
                        ' The currency format is already applied in the LoadInventoryReport method
                    End If

                    ' Format percentage cells (Profit % and Loss %)
                    If i = 9 Or i = 10 Then
                        cell.HorizontalAlign = HorizontalAlign.Right
                        ' The percentage format is already applied in the LoadInventoryReport method
                    End If

                    row.Cells.Add(cell)
                Next

                table.Rows.Add(row)
            Next

            ' Render the table to the output stream
            table.RenderControl(hw)

            ' Write the HTML to the response
            Response.Output.Write(sw.ToString())
            Response.Flush()
            Response.End()

        Catch ex As Exception
            ' Log the error and display a message
            System.Diagnostics.Debug.WriteLine("Error exporting to Excel: " & ex.Message)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Error exporting to Excel. Please try again later.');", True)
        End Try
    End Sub

    ' Override this method to allow the GridView to render in Excel export
    Public Overrides Sub VerifyRenderingInServerForm(control As Control)
        ' Do nothing, this is required for GridView Excel export
    End Sub
End Class