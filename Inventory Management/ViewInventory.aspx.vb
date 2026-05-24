Imports System
Imports System.Web
Imports System.Web.UI

Public Class ViewInventory
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

    End Sub

    Protected Sub Category_Click(sender As Object, e As EventArgs)
        Dim btn As LinkButton = CType(sender, LinkButton)
        Session("SelectedCategory") = btn.CommandArgument
        Response.Redirect("InventoryDetails.aspx")
    End Sub
End Class
