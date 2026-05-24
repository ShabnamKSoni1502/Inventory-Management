<%@ Page Title="Purchase Report" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="PurchaseReport.aspx.vb" Inherits="Inventory_Management.WebForm16" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .report-container {
            padding: 30px;
        }

        .report-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .report-table th, .report-table td {
            padding: 10px;
            border: 1px solid #ccc;
            text-align: center;
        }

        .report-table th {
            background-color: #2c3e50;
            color: white;
        }

        .btn-export {
            padding: 10px 20px;
            margin-bottom: 20px;
            background-color: #17a2b8;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-export:hover {
            background-color: #138496;
        }
    </style>

    <div class="report-container">
        <h2>Purchase Report</h2>
        <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" CssClass="btn-export" OnClick="btnExportExcel_Click" />
        <asp:GridView ID="gvPurchaseReport" runat="server" AutoGenerateColumns="False" CssClass="report-table" GridLines="Both">
            <Columns>
                <asp:BoundField DataField="PurchaseID" HeaderText="Purchase ID" />
                <asp:BoundField DataField="ItemType" HeaderText="Item Type" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="Specification" HeaderText="Specification" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
                <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
                <asp:BoundField DataField="Source" HeaderText="Source" />
                <asp:BoundField DataField="ReturnStatus" HeaderText="Return Status" />
                <asp:BoundField DataField="RefundStatus" HeaderText="Refund Status" />
                 <asp:BoundField DataField="RefundDate" HeaderText="Refund Date" DataFormatString="{0:dd MMM yyyy}" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
