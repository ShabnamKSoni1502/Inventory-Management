Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Class WebForm12
    Inherits System.Web.UI.Page

    ' Define the connection string (make sure it matches your DB configuration)
    Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    ' Page Load event handler
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Load the sales data when the page is first loaded
            LoadSalesReportData()
        End If
    End Sub

    ' Method to retrieve data and bind to GridView
    Private Sub LoadSalesReportData()
        Dim dt As New DataTable()

        Try
            ' Establish connection to the database
            Using con As New SqlConnection(conStr)
                ' Define the SQL query to get all the sales data
                Dim query As String = "SELECT * FROM [Sales_Table]"

                ' Create a SqlCommand with the query and connection
                Using cmd As New SqlCommand(query, con)
                    ' Use a SqlDataAdapter to fill the DataTable with the data from the database
                    Using sda As New SqlDataAdapter(cmd)
                        sda.Fill(dt)
                    End Using
                End Using
            End Using

            ' Bind the data to the GridView
            gvSalesReport.DataSource = dt
            gvSalesReport.DataBind()
            ViewState("SalesData") = dt
        Catch ex As Exception
            ' Handle any errors that occur during data retrieval
            Response.Write("<script>alert('Error loading data: " & ex.Message & "');</script>")
        End Try
    End Sub

    ' Export to Excel functionality (can be implemented later)
    Protected Sub btnExportExcel_Click(sender As Object, e As EventArgs)

        Dim dt As DataTable = CType(ViewState("SalesData"), DataTable)
        If dt IsNot Nothing Then
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=SalesReport.xls")
            Response.Charset = ""
            Response.ContentType = "application/vnd.ms-excel"

            Using sw As New StringWriter()
                Dim hw As New HtmlTextWriter(sw)
                Dim gvExport As New GridView()
                gvExport.DataSource = dt
                gvExport.DataBind()

                gvExport.RenderControl(hw)
                Response.Output.Write(sw.ToString())
                Response.Flush()
                Response.End()
            End Using
        End If

    End Sub
End Class
