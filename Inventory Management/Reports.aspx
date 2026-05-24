<%@ Page Title="Inventory Report" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="Reports.aspx.vb" Inherits="Inventory_Management.WebForm17" %>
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
            background-color: 
#2c3e50;
            color: white;
        }
        .btn-export {
            padding: 10px 20px;
            margin-bottom: 20px;
            background-color: 
#28a745;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }
        .btn-export:hover {
            background-color: 
#218838;
        }
    </style>
    <div class="report-container">
        <h2>Inventory Report</h2>
        <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" CssClass="btn-export" OnClick="btnExportExcel_Click" />
        <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="False" CssClass="report-table">
            <Columns>
                <asp:BoundField DataField="SerialNo" HeaderText="S.No" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="DateAdded" HeaderText="Date Added" />
                <asp:BoundField DataField="StockBefore" HeaderText="Stock Before" />
                <asp:BoundField DataField="TotalSales" HeaderText="Total Sales" />
                <asp:BoundField DataField="StockInHand" HeaderText="Stock In Hand" />
                <asp:BoundField DataField="TotalPurchased" HeaderText="Total Purchased" />
                <asp:BoundField DataField="SalesRevenue" HeaderText="Sales Revenue" />
                <asp:BoundField DataField="PurchaseRevenue" HeaderText="Purchase Revenue" />
                <asp:BoundField DataField="ProfitPercent" HeaderText="Profit %" />
                <asp:BoundField DataField="LossPercent" HeaderText="Loss %" />
                <asp:BoundField DataField="Date" HeaderText="Date" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>