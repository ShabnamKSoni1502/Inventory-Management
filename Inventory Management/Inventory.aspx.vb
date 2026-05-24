Imports System.Data.SqlClient

Public Class WebForm5
    Inherits System.Web.UI.Page

    Dim conStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Try a single simple grid first
            LoadAllCategories()
        End If
    End Sub

    Private Sub LoadFrameGrid()
        Try
            Using con As New SqlConnection(conStr)
                ' Simple query without any JOINs or complex calculations
                Dim query As String = "SELECT ItemCode, ItemName, Quantity AS Stock FROM Inventory_Table WHERE Category = 'Frame'"

                Dim cmd As New SqlCommand(query, con)
                con.Open()

                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                ' Check if we got data
                If dt.Rows.Count > 0 Then
                    gvFrame.DataSource = dt
                    gvFrame.DataBind()

                    ' Make sure parent div is visible
                    Dim parent As Control = gvFrame.Parent
                    If parent IsNot Nothing Then
                        parent.Visible = True
                    End If
                End If
            End Using
        Catch ex As Exception
            ' Add a literal control to display the error
            Dim errorLiteral As New Literal()
            errorLiteral.Text = "<div style='color:red; padding:10px; margin:10px; border:1px solid red;'>" &
                                "Error: " & ex.Message & "</div>"
            Page.Form.Controls.Add(errorLiteral)
        End Try
    End Sub

    ' Once the basic grid works, you can add this method to load all categories
    Private Sub LoadAllCategories()
        ' First make sure all category sections are visible
        SetAllSectionsVisible()

        LoadSimpleCategoryData("Frame", gvFrame)
        LoadSimpleCategoryData("Motor", gvMotor)
        LoadSimpleCategoryData("ESC", gvESC)
        LoadSimpleCategoryData("Flight Controller", gvFlightController)
        LoadSimpleCategoryData("GPS Module", gvGPS)
        LoadSimpleCategoryData("Battery", gvBattery)
        LoadSimpleCategoryData("Propeller", gvPropeller)
        LoadSimpleCategoryData("Transmitter", gvTransmitter)
        LoadSimpleCategoryData("Receiver", gvReceiver)
        LoadSimpleCategoryData("Camera", gvCamera)
        LoadSimpleCategoryData("Gimbal", gvGimbal)
        LoadSimpleCategoryData("Other", gvOther)
    End Sub

    Private Sub SetAllSectionsVisible()
        Dim content As Control = Master.FindControl("MainContent1")
        If content IsNot Nothing Then
            For Each control As Control In content.Controls
                If TypeOf control Is System.Web.UI.HtmlControls.HtmlGenericControl Then
                    Dim div As HtmlGenericControl = CType(control, HtmlGenericControl)
                    If div.Attributes("class") = "category-section" Then
                        div.Visible = True
                    End If
                End If
            Next
        End If
    End Sub


    Private Sub LoadSimpleCategoryData(ByVal category As String, ByVal gridView As GridView)
        Try
            Using con As New SqlConnection(conStr)
                Dim query As String = "
                SELECT 
                    i.ItemCode, 
                    i.ItemName, 
                    i.Quantity - ISNULL(SUM(r.Quantity), 0) AS Stock
                FROM 
                    Inventory_Table i
                LEFT JOIN 
                    Request_Table r ON i.ItemID = r.ItemID AND r.IsApproved = 1
                WHERE 
                    i.Category = @Category
                GROUP BY 
                    i.ItemCode, i.ItemName, i.Quantity"

                Dim cmd As New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Category", category)

                con.Open()
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                gridView.DataSource = dt
                gridView.DataBind()
            End Using
        Catch ex As Exception
            ' You can log or display the error here
        End Try
    End Sub

End Class