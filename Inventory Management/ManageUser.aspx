<%@ Page Title="Manage Users" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="ManageUser.aspx.vb" Inherits="Inventory_Management.WebForm4" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f0f2f5;
        }

        .container {
            max-width: 1000px;
            margin: 40px auto;
            padding: 30px;
            background-color: #fff;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }

        h2 {
            text-align: center;
            color: #222;
            margin-bottom: 30px;
            font-size: 28px;
        }

        .back-button {
            display: inline-block;
            margin-bottom: 20px;
            padding: 10px 20px;
            background-color: #6c757d;
            color: #fff;
            text-decoration: none;
            border-radius: 5px;
            font-weight: 500;
        }

        .back-button:hover {
            background-color: #5a6268;
        }

        .gridview-container {
            margin-top: 20px;
        }

        .aspNet-GridView {
            width: 100%;
            border-collapse: collapse;
        }

        .aspNet-GridView th {
            background-color: #343a40;
            color: white;
            padding: 10px;
            text-align: left;
        }

        .aspNet-GridView td {
            padding: 10px;
            border-bottom: 1px solid #dee2e6;
        }

        .action-buttons {
            display: flex;
            gap: 10px;
        }

       .approve-button {
    background-color: lightgreen;  /* Green for approve */
    color: white;
}

.approve-button:hover {
    background-color: limegreen;  /* Darker green on hover */
}

.reject-button {
    background-color: lightcoral;  /* Red for reject */
    color: white;
}

.reject-button:hover {
    background-color: coral;  /* Darker red on hover */
}

    </style>

    <div class="container">
        <h2>Manage Users</h2>

        <a href="MasterUser.aspx" class="back-button">Back to Dashboard</a>

        <div class="gridview-container">
          <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" CssClass="aspNet-GridView" OnRowCommand="gvUsers_RowCommand" OnRowDataBound="gvUsers_RowDataBound">
    <Columns>
        <asp:BoundField DataField="UserID" HeaderText="User ID" />
        <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:BoundField DataField="UserName" HeaderText="User Name" />
        <asp:BoundField DataField="Location" HeaderText="Location" />
        <asp:BoundField DataField="RegistrationDate" HeaderText="Registration Date" />
        <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
                <div class="action-buttons">
                    <asp:Button ID="btnApprove" runat="server" CommandName="Approve" CommandArgument='<%# Eval("UserID") %>' CssClass="approve-button" />
                    <asp:Button ID="btnReject" runat="server" CommandName="Reject" CommandArgument='<%# Eval("UserID") %>' CssClass="reject-button" />
                </div>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

        </div>
    </div>
</asp:Content>
