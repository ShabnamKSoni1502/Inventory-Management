<%@ Page Title="Inventory Report" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="InventoryReport.aspx.vb" Inherits="Inventory_Management.WebForm8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .report-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .report-table th, .report-table td {
            border: 1px solid #ccc;
            padding: 10px;
            text-align: center;
        }

        .btn-export {
            margin-top: 15px;
            padding: 8px 16px;
            background-color: #28a745;
            color: white;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn-export:hover {
            background-color: dimgrey;
        }
    </style>

    <h2>Category-Wise Inventory Report</h2>

 <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="False" CssClass="report-table">
    <Columns>
        <asp:BoundField DataField="ItemID" HeaderText="Item ID" />
        <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
        <asp:BoundField DataField="Category" HeaderText="Category" />
        <asp:BoundField DataField="Specification" HeaderText="Specification" />
        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
        <asp:BoundField DataField="PricePerItem" HeaderText="Price Per Item" DataFormatString="{0:C}" />
        <asp:BoundField DataField="Location" HeaderText="Location" />
        <asp:BoundField DataField="DateAndTime" HeaderText="Created Date" DataFormatString="{0:dd MMM yyyy}" />
        <asp:BoundField DataField="UpdatedDateAndTime" HeaderText="Updated Date" DataFormatString="{0:dd MMM yyyy}" />
        <asp:BoundField DataField="TotalPrice" HeaderText="Total Price" DataFormatString="{0:C}" />
    </Columns>
</asp:GridView>



    <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" CssClass="btn-export" OnClick="btnExportExcel_Click" />
</asp:Content>
