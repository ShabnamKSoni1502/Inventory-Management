<%@ Page Title="User Dashboard" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="UserDashboard.aspx.vb" Inherits="Inventory_Management.Userdashboard" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        /* Custom Styles for the User Dashboard */
        body {
            background-color: #f4f4f4;
            color: #333;
            font-family: Arial, sans-serif;
        }

        .container {
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            padding: 30px;
        }

        h2 {
            color: #444;
        }

        /* Table styling to match document grid */
        .table {
            width: 100%;
            margin-top: 20px;
            border-collapse: collapse;
            border-radius: 8px;
            border: 1px solid #ddd;
        }

        .table th, .table td {
            text-align: left;
            padding: 12px 15px;
            vertical-align: middle;
            border-bottom: 1px solid #ddd;
        }

        .table th {
            background-color:  #343a40;
            color: white;
            font-weight: bold;
        }

        .table tbody tr:nth-of-type(odd) {
            background-color: #f9f9f9;
        }

        .table tbody tr:nth-of-type(even) {
            background-color: #ffffff;
        }

        .table tbody tr:hover {
            background-color: #f1f1f1;
        }

        .badge {
            font-size: 14px;
            padding: 8px 15px;
            border-radius: 15px;
            display: inline-block;
        }

        .badge.bg-success {
            background-color: #28a745;
        }

        .badge.bg-danger {
            background-color: #dc3545;
        }

        .badge.bg-secondary {
            background-color: #6c757d;
        }

        .badge.text-white {
            color: #fff;
        }

        .text-center {
            text-align: center;
        }

        .mt-5 {
            margin-top: 3rem;
        }

        .mb-4 {
            margin-bottom: 1.5rem;
        }

        .table td, .table th {
            vertical-align: middle;
            padding: 10px;
        }

        /* Styling for the action date and request date */
        .action-date, .request-date {
            font-size: 14px;
            color: #555;
        }

        .request-status {
            font-weight: bold;
        }
      
    h2 {
        color: #444; 
        font-size: 36px; 
        font-weight: 600; 
        text-align: center; /* Centered text */
        padding: 20px 0; /* Padding above and below the title */
        margin-bottom: 30px; /* Bottom margin for spacing */
        background:linear-gradient(grey); /* Gradient background */
        color: white; /* White text for contrast against the gradient */
        border-radius: 5px; /* Rounded corners for the background */
        box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.1); /* Subtle shadow around the title */
        text-transform: uppercase;
        letter-spacing: 1px; /* Slight letter-spacing for style */
    }
    </style>

    <div class="container mt-5">
        <h2 class="text-center mb-4">My Requests</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Font-Bold="True" />

        <asp:GridView ID="gvUserRequests" runat="server" CssClass="table"
            AutoGenerateColumns="False" EmptyDataText="No requests found." GridLines="None">
            <Columns>
                <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                <asp:BoundField DataField="ItemID" HeaderText="Item ID" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Purpose" HeaderText="Purpose" />
                <asp:BoundField DataField="Priority" HeaderText="Priority" />
                <asp:BoundField DataField="RequestDate" HeaderText="Request Date" DataFormatString="{0:dd-MMM-yyyy}" />
                 <asp:BoundField DataField="ApprovalStatus" HeaderText="Approval Status" />
                <asp:BoundField DataField="RequestStatus" HeaderText="Request Status" />
                <asp:BoundField DataField="ActionDate" HeaderText="Action Date" DataFormatString="{0:dd-MMM-yyyy}" />
                <asp:BoundField DataField="ReasonForRejection" HeaderText="Rejection Reason" />
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("RequestStatus") %>' 
                            CssClass='<%# GetStatusCss(Eval("RequestStatus").ToString()) %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

