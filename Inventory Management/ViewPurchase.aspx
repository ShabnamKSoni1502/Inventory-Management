<%@ Page Title="View Purchases" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="ViewPurchase.aspx.vb" Inherits="Inventory_Management.WebForm14" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .purchase-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 25px;
        }

        .purchase-table th, .purchase-table td {
            padding: 10px;
            border: 1px solid #ddd;
            text-align: center;
        }

        .purchase-table th {
            background-color: #343a40;
            color: white;
        }

        .page-title {
            text-align: center;
            margin-top: 20px;
            font-size: 24px;
            font-weight: bold;
        }

        .table-container {
            padding: 20px 40px;
        }
    </style>

    <div class="table-container">
        <div class="page-title">View Purchase Records</div>
        <asp:GridView ID="gvPurchases" runat="server" CssClass="purchase-table" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="PurchaseID" HeaderText="Purchase ID" />
                <asp:BoundField DataField="ItemType" HeaderText="Item Type" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="Specification" HeaderText="Specification" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="Price" HeaderText="Price (₹)" DataFormatString="{0:N2}" />
                <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
                <asp:BoundField DataField="Source" HeaderText="Source" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
