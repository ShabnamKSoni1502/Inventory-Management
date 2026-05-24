<%@ Page Title="Sales Report" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="SalesReport.aspx.vb" Inherits="Inventory_Management.WebForm12" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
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

        .report-container {
            padding: 30px;
        }

        .btn-export {
            padding: 10px 20px;
            margin-bottom: 20px;
            background-color: dimgray;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-export:hover {
            background-color: gray;
        }
    </style>

   <div class="report-container">
            <h2>Sales Report</h2>
            <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" OnClick="btnExportExcel_Click" CssClass="btn-export" />
            <asp:GridView ID="gvSalesReport" runat="server" AutoGenerateColumns="False" CssClass="report-table">
                <Columns>
                    <asp:BoundField DataField="SaleID" HeaderText="Sale ID" />
                    <asp:BoundField DataField="CustomerName" HeaderText="Customer Name" />
                    <asp:BoundField DataField="ContactNo" HeaderText="Contact No" />
                    <asp:BoundField DataField="Address" HeaderText="Address" />
                    <asp:BoundField DataField="Product" HeaderText="Product" />
                    <asp:BoundField DataField="Specification" HeaderText="Specification" />
                    <asp:BoundField DataField="Price" HeaderText="Price" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
                    <asp:BoundField DataField="AmountPaid" HeaderText="Amount Paid" />
                    <asp:BoundField DataField="Discount" HeaderText="Discount" />
                    <asp:BoundField DataField="AmountLeft" HeaderText="Amount Left" />
                    <asp:BoundField DataField="SaleDateTime" HeaderText="Sale Date" DataFormatString="{0:dd MMM yyyy}" />
                    <asp:BoundField DataField="IsReturned" HeaderText="Return Status" />
                    <asp:BoundField DataField="ReturnDateTime" HeaderText="Return Date" DataFormatString="{0:dd MMM yyyy}" />
                </Columns>
            </asp:GridView>
        </div>
</asp:Content>
