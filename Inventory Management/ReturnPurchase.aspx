<%@ Page Title="Return Purchase" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="ReturnPurchase.aspx.vb" Inherits="Inventory_Management.WebForm15" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .purchase-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .purchase-table th, .purchase-table td {
            padding: 10px;
            border: 1px solid #ccc;
            text-align: center;
        }

        .purchase-table th {
            background-color: #343a40;
            color: white;
        }

        .form-section {
            margin-top: 30px;
            padding: 20px;
            border: 1px solid #ccc;
            border-radius: 10px;
            background-color: #f8f9fa;
        }

        .form-control {
            width: 100%;
            padding: 8px;
            margin-top: 5px;
            margin-bottom: 15px;
        }

        .btn {
            padding: 10px 20px;
            background-color: dimgray;
            color: white;
            border: none;
            border-radius: 5px;
        }

        .btn:hover {
            background-color: gray;
        }

        .message {
            margin-top: 15px;
            font-weight: bold;
        }
    </style>

    <h2>Return Purchase</h2>

    <asp:GridView ID="gvPurchases" runat="server" AutoGenerateColumns="False" CssClass="purchase-table" OnRowCommand="gvPurchases_RowCommand">
        <Columns>
            <asp:BoundField DataField="PurchaseID" HeaderText="Purchase ID" />
            <asp:BoundField DataField="ItemType" HeaderText="Item Type" />
            <asp:BoundField DataField="Category" HeaderText="Item Name" />
            <asp:BoundField DataField="Specification" HeaderText="Specification" />
            <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
            <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
            <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
            <asp:BoundField DataField="VendorSource" HeaderText="Vendor Source" />
           <asp:TemplateField HeaderText="Action">
    <ItemTemplate>
        <asp:Button ID="btnReturn" runat="server" Text="Return" CommandName="ReturnItem"
            CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-warning" />
        &nbsp;
        <asp:Button ID="btnRefund" runat="server" Text="Refund" CommandName="RefundItem"
            CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-success" />
    </ItemTemplate>
</asp:TemplateField>

        </Columns>
    </asp:GridView>

    <div class="form-section" id="returnForm" runat="server" visible="false">
        <asp:Label ID="lblSelectedProduct" runat="server" Font-Bold="true"></asp:Label><br />

        <asp:Label AssociatedControlID="txtReturnQty" Text="Return Quantity:" runat="server" />
        <asp:TextBox ID="txtReturnQty" runat="server" CssClass="form-control" TextMode="Number" />

        <asp:Label AssociatedControlID="txtReason" Text="Reason for Return:" runat="server" />
        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />

        <asp:Label AssociatedControlID="ddlRefund" Text="Refund Required?" runat="server" />
        <asp:DropDownList ID="ddlRefund" runat="server" CssClass="form-control">
            <asp:ListItem Text="Yes" Value="Yes" />
            <asp:ListItem Text="No" Value="No" />
        </asp:DropDownList>

        <asp:Button ID="btnSubmitReturn" runat="server" Text="Submit Return" CssClass="btn" OnClick="btnSubmitReturn_Click" />
        <asp:Button ID="btnCancelReturn" runat="server" Text="Cancel" CssClass="btn" BackColor="#6c757d" OnClick="btnCancelReturn_Click" style="margin-left:10px;" />

        <asp:Label ID="lblMessage" runat="server" CssClass="message" />
        
        <!-- Hidden field to store PurchaseID -->
        <asp:HiddenField ID="hfPurchaseID" runat="server" />
    </div>
</asp:Content>
