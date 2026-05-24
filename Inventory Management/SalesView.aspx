<%@ Page Title="View Sales" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="SalesView.aspx.vb" Inherits="Inventory_Management.WebForm10" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .sales-table {
            width: 100%;
            margin: 20px auto;
            border-collapse: collapse;
        }

        .sales-table th,
        .sales-table td {
            padding: 10px;
            border: 1px solid #ddd;
            text-align: center;
        }

        .sales-table th {
            background-color:  #2c3e50;
            color: white;
        }

        .sales-container {
            max-width: 98%;
            margin: 0 auto;
        }

        h2 {
            text-align: center;
            margin-bottom: 20px;
        }
    </style>

    <div class="sales-container">
        <h2>Sales Records</h2>
        <asp:GridView ID="gvSales" runat="server" CssClass="sales-table" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField HeaderText="Sales ID" DataField="SalesID" />
                <asp:BoundField HeaderText="Customer Name" DataField="CustomerName" />
                <asp:BoundField HeaderText="Address" DataField="CustomerAddress" />
                <asp:BoundField HeaderText="Contact" DataField="Contact" />
                <asp:BoundField HeaderText="Category" DataField="Category" />
                <asp:BoundField HeaderText="Item ID" DataField="ItemID" />
                <asp:BoundField HeaderText="Item Description" DataField="ItemDescription" />
                <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                <asp:BoundField HeaderText="Amount Paid" DataField="AmountPaid" DataFormatString="{0:C}" />
                <asp:BoundField HeaderText="Amount Left" DataField="AmountLeft" DataFormatString="{0:C}" />
                <asp:BoundField HeaderText="Payment Method" DataField="PaymentMethod" />
                <asp:BoundField HeaderText="Payment Status" DataField="PaymentStatus" />
                <asp:BoundField HeaderText="Discount (%)" DataField="Discount" />
                <asp:BoundField HeaderText="Return Status" DataField="ReturnStatus" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
