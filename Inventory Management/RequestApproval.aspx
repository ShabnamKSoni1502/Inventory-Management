<%@ Page Title="Request Approval" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="RequestApproval.aspx.vb" Inherits="Inventory_Management.WebForm20" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        /* General Styles */
        body {
            font-family: 'Arial', sans-serif;
            background-color: #f7f9fc;
            padding: 0;
            margin: 0;
        }

        /* Container for the page */
        .container {
            width: 80%;
            margin: 50px auto;
            padding: 30px;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        /* Page Header */
        h2 {
            text-align: center;
            color: #333;
            margin-bottom: 20px;
            font-size: 28px;
            font-weight: bold;
        }

        /* Back Button Style */
        .back-button {
            display: inline-block;
            width: 150px;
            padding: 12px;
            margin: 20px 0;
            text-align: center;
            background-color: dimgray;
            color: white;
            border-radius: 6px;
            text-decoration: none;
            font-size: 16px;
        }

        .back-button:hover {
            background-color: grey;
        }

        /* GridView Table */
        .request-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 30px;
            border-radius: 6px;
            overflow: hidden;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }

        .request-table th, .request-table td {
            padding: 14px 20px;
            text-align: center;
            border: 1px solid #ddd;
        }

        .request-table th {
            background-color: #f1f1f1;
            color: #333;
            font-weight: bold;
            text-transform: uppercase;
        }

        .request-table td {
            background-color: #fff;
            color: #555;
        }

        .request-table tr:nth-child(even) td {
            background-color: #f9f9f9;
        }

        .request-table tr:hover td {
            background-color: #f0f8ff;
        }

        /* Action Buttons */
        .action-buttons {
            display: flex;
            justify-content: center;
            gap: 15px;
        }

        .action-buttons input, .action-buttons button {
            padding: 10px 20px;
            border-radius: 6px;
            font-size: 14px;
            border: none;
            cursor: pointer;
            transition: all 0.3s ease;
        }

        .btn-approve {
            background-color: lightcoral;
            color: white;
        }

        .btn-approve:hover {
            background-color: coral;
        }

        .btn-reject {
            background-color:lightgreen;
            color: white;
        }

        .btn-reject:hover {
            background-color: limegreen;
        }

        /* Add spacing between buttons */
        .action-buttons button {
            width: 100px;
        }

        /* Hover effect for the table rows */
        .request-table td:hover {
            background-color: #f1f1f1;
        }

    </style>

    <!-- Page Header -->
    <h2>Pending Requests for Approval</h2>

    <!-- Back Button -->
    <a href="MasterUser.aspx" class="back-button">Back to Dashboard</a>

    <!-- GridView for Request Approvals -->
    <asp:GridView ID="gvRequests" runat="server" CssClass="request-table" AutoGenerateColumns="False" DataKeyNames="RequestID" OnRowCommand="gvRequests_RowCommand">
        <Columns>
            <asp:BoundField DataField="RequestID" HeaderText="Request ID" SortExpression="RequestID" />
            <asp:BoundField DataField="CustomerID" HeaderText="Customer ID" SortExpression="CustomerID" />
            <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" SortExpression="CustomerName" />
            <asp:BoundField DataField="ItemCode" HeaderText="Item Code" SortExpression="ItemCode" />
            <asp:BoundField DataField="ItemName" HeaderText="Item Name" SortExpression="ItemName" />
            <asp:BoundField DataField="Category" HeaderText="Category" SortExpression="Category" />
            <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
            <asp:BoundField DataField="Purpose" HeaderText="Purpose" SortExpression="Purpose" />
            <asp:BoundField DataField="Priority" HeaderText="Priority" SortExpression="Priority" />
            <asp:BoundField DataField="RequestDate" HeaderText="Request Date" DataFormatString="{0:yyyy-MM-dd}" SortExpression="RequestDate" />

            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <div class="action-buttons">
                        <asp:Button ID="btnApprove" runat="server" Text="Approve" CommandName="Approve" CommandArgument='<%# Eval("RequestID") %>' CssClass="btn-approve" />
                        <asp:Button ID="btnReject" runat="server" Text="Reject" CommandName="Reject" CommandArgument='<%# Eval("RequestID") %>' CssClass="btn-reject" />
                    </div>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
