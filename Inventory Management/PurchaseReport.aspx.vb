Imports System.Data.SqlClient

Public Class WebForm16
    Inherits System.Web.UI.Page

    Private connectionString As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True" ' Update as needed

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadPurchaseReport()
        End If
    End Sub

    Private Sub LoadPurchaseReport()
        Dim dt As New DataTable()

        Using con As New SqlConnection(connectionString)
            Dim query As String = "SELECT  
                                       PurchaseID ,
                                       ItemType,
                                       Category AS ItemName,
                                       Specification,
                                       Quantity,
                                       PurchaseDate AS [Date],
                                       Price,
                                       PaymentMethod,
                                       VendorSource AS Source,
                                       ReturnStatus,
                                       RefundStatus,
                                       RefundDate
                                   FROM Purchase_Table"

            Using cmd As New SqlCommand(query, con)
                con.Open()
                Dim da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using

        gvPurchaseReport.DataSource = dt
        gvPurchaseReport.DataBind()
    End Sub

    Protected Sub btnExportExcel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename=PurchaseReport.xls")
        Response.Charset = ""
        Response.ContentType = "application/vnd.ms-excel"

        Dim sw As New System.IO.StringWriter()
        Dim hw As New HtmlTextWriter(sw)
        gvPurchaseReport.RenderControl(hw)
        Response.Output.Write(sw.ToString())
        Response.Flush()
        Response.[End]()
    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(control As Control)
        ' Required for Export to Excel
    End Sub
End Class
