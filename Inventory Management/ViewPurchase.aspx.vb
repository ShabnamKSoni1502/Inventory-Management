Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Web.UI

Public Class WebForm14
    Inherits System.Web.UI.Page

    ' Update with your actual SQL Server connection string
    Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            LoadPurchaseData()
        End If
    End Sub


    ' Method to load purchase data into the GridView
    Private Sub LoadPurchaseData()
        Dim dt As New DataTable()

        Try
            ' Open connection to the database
            Using con As New SqlConnection(conStr)
                ' SQL query to fetch data excluding certain columns
                Using cmd As New SqlCommand("
                        SELECT 
                            PurchaseID,
                            ItemType,
                            Category AS ItemName,
                            Specification,
                            Quantity,
                            PurchaseDate AS [Date],
                            Price,
                            PaymentMethod,
                            VendorSource AS Source
                        FROM Purchase_Table
                        ORDER BY PurchaseDate DESC", con)

                    ' Fill the DataTable with data
                    Using sda As New SqlDataAdapter(cmd)
                        sda.Fill(dt)
                    End Using
                End Using
            End Using

            ' Bind the data to GridView
            gvPurchases.DataSource = dt
            gvPurchases.DataBind()

        Catch ex As Exception
            ' Handle any errors that occur during data retrieval
            Response.Write("<script>alert('Error loading purchase data: " & ex.Message & "');</script>")
        End Try
    End Sub
End Class

