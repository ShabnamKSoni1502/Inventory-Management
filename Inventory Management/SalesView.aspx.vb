Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Web.UI
Partial Class WebForm10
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
                Using cmd As New SqlCommand("
                    SELECT 
                        SaleID AS SalesID,
                        CustomerName,
                        Address AS CustomerAddress,
                        ContactNo AS Contact,
                        Product AS Category,
                        'ITEM' + CAST(SaleID AS VARCHAR) AS ItemID,
                        Specification AS ItemDescription,
                        Quantity,
                        AmountPaid,
                        AmountLeft,
                        PaymentMethod,
                        CASE 
                            WHEN AmountLeft = 0 THEN 'Paid'
                            ELSE 'Pending'
                        END AS PaymentStatus,
                        Discount,
                        CASE 
                            WHEN IsReturned = 1 THEN 'Returned'
                            ELSE 'Not Returned'
                        END AS ReturnStatus
                    FROM Sales_Table
                    ORDER BY SaleDateTime DESC", con)

                    Using sda As New SqlDataAdapter(cmd)
                        sda.Fill(dt)
                    End Using
                End Using
            End Using

            gvSales.DataSource = dt
            gvSales.DataBind()

        Catch ex As Exception
            Response.Write("<script>alert('Error loading sales data: " & ex.Message & "');</script>")
        End Try
    End Sub
End Class
