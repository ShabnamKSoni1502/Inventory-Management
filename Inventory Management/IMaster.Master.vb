Imports System.Data.SqlClient
Imports System.Web.UI.HtmlControls
Public Class Site1
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            ' Check if current page is login or register page
            Dim currentPage As String = System.IO.Path.GetFileName(Request.Url.AbsolutePath).ToLower()
            Dim isLoginPage As Boolean = (currentPage = "login.aspx" Or currentPage = "webform19.aspx")

            ' Freeze menu when on login/register pages
            If isLoginPage Then
                DisableAllMenuOptions()
            Else
                ' Check if user is logged in
                If Session("Username") IsNot Nothing Then
                    ' Show logout and hide login - add null checks
                    If LinkButton3 IsNot Nothing Then LinkButton3.Visible = True ' Logout button
                    If LinkButton5 IsNot Nothing Then LinkButton5.Visible = False ' Login button

                    ' Set dynamic home link based on user type
                    Dim userType As String = Convert.ToString(Session("UserType"))
                    Dim imgTag As String = "<img src='home.png' style='width: 22px; height: 22px; vertical-align: middle; margin-right: 10px;' />"
                    Dim link As String = ""

                    ' Determine the home link based on user type
                    If userType = "User" Then
                        link = "<a href='UserDashboard.aspx'>" & imgTag & "Home</a>"
                    ElseIf userType = "Admin" Then
                        link = "<a href='Home.aspx'>" & imgTag & "Home</a>"
                    End If

                    ' Set the home link to the Literal control - add null check
                    If litHomeLink IsNot Nothing Then litHomeLink.Text = link

                    ' If user is not admin, disable certain menu options
                    If userType = "User" Then
                        DisableMenuOptionsForRegularUsers()
                    End If
                Else
                    ' User is not logged in, disable all menu options
                    DisableAllMenuOptions()

                    ' Show login and hide logout - add null checks
                    If LinkButton3 IsNot Nothing Then LinkButton3.Visible = False ' Logout button
                    If LinkButton5 IsNot Nothing Then LinkButton5.Visible = True ' Login button

                    ' Show the default Home link for non-logged-in users - add null check
                    Dim imgTag As String = "<img src='home.png' style='width: 22px; height: 22px; vertical-align: middle; margin-right: 10px;' />"
                    If litHomeLink IsNot Nothing Then litHomeLink.Text = "<a href='Home.aspx'>" & imgTag & "Home</a>"
                End If
            End If
        End If
    End Sub

    Private Sub DisableAllMenuOptions()
        ' Disable ALL menu items including Home
        Dim script As String = "
            <script type='text/javascript'>
                $(document).ready(function() {
                    // Disable all menu items
                    $('.sidebar-menu tr').addClass('disabled-menu');
                    $('.sidebar-menu tr a').attr('onclick', 'return false;');
                    $('.sidebar-menu tr a').attr('href', 'javascript:void(0);');
                    
                    // Apply visual styling for disabled state
                    $('.disabled-menu').css({
                        'color': '#999',
                        'opacity': '0.6',
                        'cursor': 'default'
                    });
                    
                    // Prevent submenu from opening
                    $('.disabled-menu .submenu').css('display', 'none');
                    $('.disabled-menu').removeClass('has-submenu');
                });
            </script>
        "

        ' Add the script to the page
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "DisableAllMenuScript", script, False)
    End Sub

    Private Sub DisableMenuOptionsForRegularUsers()
        ' Since we can't easily access the HTML elements directly from server-side code,
        ' we'll use client-side JavaScript to handle this

        Dim script As String = "
            <script type='text/javascript'>
                $(document).ready(function() {
                    // Disable all menu items except Home
                    $('.sidebar-menu tr:not(:first-child)').addClass('disabled-menu');
                    $('.sidebar-menu tr:not(:first-child) a').attr('onclick', 'return false;');
                    $('.sidebar-menu tr:not(:first-child) a').attr('href', 'javascript:void(0);');
                    
                    // Apply visual styling for disabled state
                    $('.disabled-menu').css({
                        'color': '#999',
                        'opacity': '0.6',
                        'cursor': 'default'
                    });
                    
                    // Prevent submenu from opening
                    $('.disabled-menu .submenu').css('display', 'none');
                    $('.disabled-menu').removeClass('has-submenu');
                });
            </script>
        "

        ' Add the script to the page
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "DisableMenuScript", script, False)
    End Sub

    Protected Sub LinkButton4_Click(sender As Object, e As EventArgs) Handles LinkButton4.Click
        Response.Redirect("~/ViewInventory.aspx")
    End Sub

    Protected Sub LinkButton5_Click(sender As Object, e As EventArgs) Handles LinkButton5.Click
        Response.Redirect("~/Login.aspx")
    End Sub

    Protected Sub LinkButton3_Click(sender As Object, e As EventArgs) Handles LinkButton3.Click
        ' Clear session data
        Session.Clear()
        Session.Abandon()

        ' Optional: Clear authentication cookie if using Forms Authentication
        ' FormsAuthentication.SignOut()

        ' Redirect to login page
        Response.Redirect("Login.aspx")
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Check if user is logged in before redirecting to search panel
        If Session("Username") IsNot Nothing Then
            Response.Redirect("SearchPanel.aspx")
        Else
            ' If not logged in, redirect to login page first
            Response.Redirect("Login.aspx")
        End If
    End Sub
End Class