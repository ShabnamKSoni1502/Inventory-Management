Public Class WebForm6
    Inherits System.Web.UI.Page

    Protected Sub Category_Click(sender As Object, e As EventArgs)
        Dim btn As LinkButton = CType(sender, LinkButton)
        Session("SelectedCategory") = btn.CommandArgument
        Response.Redirect("EditInventory.aspx")
    End Sub
End Class
