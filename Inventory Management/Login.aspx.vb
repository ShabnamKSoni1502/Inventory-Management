Imports System.Data
Imports System.Data.SqlClient

Partial Class WebForm19
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        Dim email As String = txtLoginUser.Text.Trim()
        Dim password As String = txtLoginPass.Text.Trim()

        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(password) Then
            lblLoginMsg.Text = "Please enter both email and password."
            lblLoginMsg.ForeColor = Drawing.Color.Red
            Return
        End If

        ' Call the stored procedure to authenticate the user
        Dim result = AuthenticateUser(email, password)
        Dim userType As String = result.Item1
        Dim userID As String = result.Item2

        If userType = "Admin" Then
            Session("UserType") = "Admin"
            Session("Username") = email
            Session("AdminID") = userID
            Response.Redirect("Home.aspx")
        ElseIf userType = "User" Then
            Session("UserType") = "User"
            Session("Username") = email
            Session("UserID") = userID
            ' Redirect to User Dashboard and filter data by UserID (CustomerID in Request Table)
            Response.Redirect("UserDashboard.aspx")
        ElseIf userType = "Master" Then
            Session("UserType") = "Master"
            Session("Username") = email
            Session("MasterID") = userID
            Response.Redirect("MasterUser.aspx")
        Else
            lblLoginMsg.Text = "Invalid email or password."
            lblLoginMsg.ForeColor = Drawing.Color.Red
        End If
    End Sub

    Private Function AuthenticateUser(email As String, password As String) As Tuple(Of String, String)
        Dim connStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"
        Dim userType As String = ""
        Dim userID As String = ""

        Try
            Using con As New SqlConnection(connStr)
                Using cmd As New SqlCommand("sp_AuthenticateUser", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Password", password)

                    con.Open()
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            userType = reader("UserType").ToString()
                            userID = reader("UserID").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            lblLoginMsg.Text = "Error: " & ex.Message
        End Try

        Return New Tuple(Of String, String)(userType, userID)
    End Function

    Protected Sub btnRegister_Click(sender As Object, e As EventArgs)
        Dim name As String = txtRegisterUser.Text.Trim()
        Dim email As String = TextBox1.Text.Trim()
        Dim location As String = TextBox2.Text.Trim()
        Dim password As String = txtRegisterPass.Text.Trim()

        If name = "" OrElse email = "" OrElse location = "" OrElse password = "" Then
            lblRegisterMsg.Text = "Please fill all fields."
            lblRegisterMsg.ForeColor = Drawing.Color.Red
            Return
        End If

        Dim userID As String = GenerateUserID()
        Dim connStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"

        Try
            Using con As New SqlConnection(connStr)
                con.Open()

                ' Check if already exists
                Using checkCmd As New SqlCommand("sp_CheckUserExists", con)
                    checkCmd.CommandType = CommandType.StoredProcedure
                    checkCmd.Parameters.AddWithValue("@Email", email)
                    If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                        lblRegisterMsg.Text = "Email already registered."
                        lblRegisterMsg.ForeColor = Drawing.Color.Red
                        Return
                    End If
                End Using

                ' Insert
                Using insertCmd As New SqlCommand("sp_RegisterUser", con)
                    insertCmd.CommandType = CommandType.StoredProcedure
                    insertCmd.Parameters.AddWithValue("@UserID", userID)
                    insertCmd.Parameters.AddWithValue("@Email", email)
                    insertCmd.Parameters.AddWithValue("@UserName", name)
                    insertCmd.Parameters.AddWithValue("@Location", location)
                    insertCmd.Parameters.AddWithValue("@Password", password)
                    insertCmd.ExecuteNonQuery()
                End Using
            End Using

            lblRegisterMsg.Text = "Registered! Your User ID is: " & userID
            lblRegisterMsg.ForeColor = Drawing.Color.Green
        Catch ex As Exception
            lblRegisterMsg.Text = "Registration failed: " & ex.Message
            lblRegisterMsg.ForeColor = Drawing.Color.Red
        End Try
    End Sub

    Private Function GenerateUserID() As String
        Dim connStr As String = "Data Source=DESKTOP-KC46DO0;Initial Catalog=DroneInventoryDB;Integrated Security=True"
        Dim userID As String = "US0001"

        Using con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand("SELECT MAX(UserID) FROM User_Table", con)
            Dim maxID = cmd.ExecuteScalar()

            If maxID IsNot DBNull.Value Then
                Dim numberPart = Convert.ToInt32(maxID.ToString().Substring(2))
                userID = "US" & (numberPart + 1).ToString("D4")
            End If
        End Using

        Return userID
    End Function
End Class
