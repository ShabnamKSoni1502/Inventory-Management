<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="Login.aspx.vb" Inherits="Inventory_Management.WebForm19" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        /* Common Styles */
        .panel-box {
            width: 90%;
            max-width: 400px;
            margin: 50px auto;
            padding: 20px;
            background-color: #f9f9f9; border: 1px solid #ccc; border-radius: 10px;  box-shadow: 0px 0px 10px rgba(0, 0, 0, 0.1);
        }

        .form-title {
            font-size: 22px;
            font-weight: bold;
            text-align: center;
            margin-bottom: 15px;
        }

        .form-control {
            width: 100%;
            padding: 10px;
            margin-bottom: 10px;
            border: 1px solid #ccc;
            border-radius: 5px;
            box-sizing: border-box;
        }

        .form-button {
            width: 100%;
            padding: 10px;
            background-color: dimgrey;
            color: white;
            border: none;
            border-radius: 5px;
            font-weight: bold;
        }

        .form-button:hover {
            background-color: grey;
        }
        .form-toggle {
            text-align: center;
            margin-top: 10px;
            cursor: pointer;
            color: #007bff;
        }

        .form-toggle:hover {
            text-decoration: underline;
        }

        @media (max-width: 600px) {
            .panel-box {
                width: 100%;
                padding: 15px;
            }

            .form-title {
                font-size: 18px;
            }
        }
    </style>

    <!-- Login Panel -->
    <asp:Panel ID="loginPanel" runat="server" CssClass="panel-box" ClientIDMode="Static">
        <div class="form-title">Login</div>
        <asp:TextBox ID="txtLoginUser" runat="server" CssClass="form-control" placeholder="Username"></asp:TextBox>
        <asp:TextBox ID="txtLoginPass" runat="server" CssClass="form-control" placeholder="Password" TextMode="Password"></asp:TextBox>
        <asp:Button ID="btnLogin" runat="server" CssClass="form-button" Text="Login" OnClick="btnLogin_Click" />
        <asp:Label ID="lblLoginMsg" runat="server" ForeColor="Red"></asp:Label>
        <div class="form-toggle" id="showRegister" onclick="showRegisterForm()">Don't have an account? Register</div>
    </asp:Panel>

    <!-- Register Panel -->
    <asp:Panel ID="registerPanel" runat="server" CssClass="panel-box" Style="display: none;" ClientIDMode="Static">
        <div class="form-title">Register</div>
        <asp:TextBox ID="txtRegisterUser" runat="server" CssClass="form-control" placeholder="Name"></asp:TextBox>
        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" placeholder="Email"></asp:TextBox>
        <asp:TextBox ID="TextBox2" runat="server" CssClass="form-control" placeholder="Location"></asp:TextBox>
        <asp:TextBox ID="txtRegisterPass" runat="server" CssClass="form-control" placeholder="New Password" TextMode="Password"></asp:TextBox>
        <asp:Button ID="btnRegister" runat="server" CssClass="form-button" Text="Register" OnClick="btnRegister_Click" />
        <asp:Label ID="lblRegisterMsg" runat="server" ForeColor="Green"></asp:Label>
        <div class="form-toggle" id="showLogin" onclick="showLoginForm()">Already have an account? Login</div>
    </asp:Panel>
     <script type="text/javascript">
         // Show the register panel and hide the login panel
         function showRegisterForm() {
             var registerPanel = document.getElementById('<%= registerPanel.ClientID %>');
            var loginPanel = document.getElementById('<%= loginPanel.ClientID %>');
            
            registerPanel.style.display = 'block';
            loginPanel.style.display = 'none';
        }

        // Show the login panel and hide the register panel
        function showLoginForm() {
            var registerPanel = document.getElementById('<%= registerPanel.ClientID %>');
            var loginPanel = document.getElementById('<%= loginPanel.ClientID %>');

             registerPanel.style.display = 'none';
             loginPanel.style.display = 'block';
         }
     </script>
</asp:Content>
