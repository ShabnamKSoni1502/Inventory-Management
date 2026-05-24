Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Web.UI
Public Class WebForm8
    Inherits System.Web.UI.Page
    ' Update with your actual SQL Server connection string
    Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadInventoryDataWithRequestDifference()
        End If
    End Sub

    Private Sub LoadInventoryDataWithRequestDifference()
        Dim dt As New DataTable()
        Try
            Using con As New SqlConnection(conStr)
                Using cmd As New SqlCommand("
                    SELECT 
                        i.ItemID,
                        i.ItemCode
                        i.ItemName, 
                        i.Category, 
                        i.Specification, 
                        i.Quantity AS TotalQuantity,
                        ISNULL(SUM(r.Quantity), 0) AS RequestedQuantity,
                        (i.Quantity - ISNULL(SUM(r.Quantity), 0)) AS AvailableQuantity,
                        i.PricePerItem,
                        i.Location,
                        i.DateAndTime,
                        i.UpdatedDateAndTime,
                        i.TotalPrice
                    FROM Inventory_Table i
                    LEFT JOIN Request_Table r ON i.ItemID = r.ItemID AND r.RequestStatus = 'Pending'
                    GROUP BY 
                        i.ItemID, 
                        i.ItemName, 
                        i.Category, 
                        i.Specification, 
                        i.Quantity,
                        i.PricePerItem,
                        i.Location,
                        i.DateAndTime,
                        i.UpdatedDateAndTime,
                        i.TotalPrice
                    ORDER BY i.UpdatedDateAndTime DESC", con)
                    Using sda As New SqlDataAdapter(cmd)
                        sda.Fill(dt)
                    End Using
                End Using
            End Using

            ' Add a column to show status
            dt.Columns.Add("Status", GetType(String))

            ' Calculate status for each row
            For Each row As DataRow In dt.Rows
                Dim availableQty As Integer = Convert.ToInt32(row("AvailableQuantity"))
                Dim totalQty As Integer = Convert.ToInt32(row("TotalQuantity"))

                If availableQty <= 0 Then
                    row("Status") = "Out of Stock"
                ElseIf availableQty < (totalQty * 0.2) Then
                    ' Less than 20% of total quantity remains
                    row("Status") = "Low Stock"
                Else
                    row("Status") = "In Stock"
                End If
            Next

            ' Bind and store in ViewState
            gvReport.DataSource = dt
            gvReport.DataBind()
            ViewState("InventoryData") = dt
        Catch ex As Exception
            Response.Write("<script>alert('Error loading inventory: " & ex.Message & "');</script>")
        End Try
    End Sub

    Protected Sub btnExportExcel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dt As DataTable = CType(ViewState("InventoryData"), DataTable)
        If dt IsNot Nothing Then
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=InventoryReport.xls")
            Response.Charset = ""
            Response.ContentType = "application/vnd.ms-excel"
            Using sw As New StringWriter()
                Dim hw As New HtmlTextWriter(sw)
                Dim gvExport As New GridView()
                gvExport.DataSource = dt
                gvExport.DataBind()

                ' Customize styling for Excel
                gvExport.HeaderStyle.BackColor = System.Drawing.Color.LightGray
                gvExport.HeaderStyle.Font.Bold = True

                ' Apply conditional formatting based on Status
                For Each row As GridViewRow In gvExport.Rows
                    Dim status As String = dt.Rows(row.RowIndex)("Status").ToString()
                    If status = "Out of Stock" Then
                        row.Cells(7).BackColor = System.Drawing.Color.Red ' Assuming AvailableQuantity is cell 7
                    ElseIf status = "Low Stock" Then
                        row.Cells(7).BackColor = System.Drawing.Color.Orange
                    End If
                Next

                gvExport.RenderControl(hw)
                Response.Output.Write(sw.ToString())
                Response.Flush()
                Response.End()
            End Using
        End If
    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(control As Control)
        ' Required for exporting GridView to Excel
    End Sub
End Class