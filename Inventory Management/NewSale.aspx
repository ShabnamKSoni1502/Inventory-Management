<%@ Page Title="New Sales" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="NewSale.aspx.vb" Inherits="Inventory_Management.WebForm9" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        #new-sales-form .form-group {
            margin-bottom: 15px;
        }

        #new-sales-form label {
            display: block;
            font-weight: bold;
        }

        #new-sales-form input[type="text"],
        #new-sales-form input[type="number"],
        #new-sales-form input[type="date"],
        #new-sales-form select,
        #new-sales-form textarea {
            width: 100%;
            padding: 8px;
            border-radius: 5px;
            border: 1px solid #ccc;
            box-sizing: border-box;
        }

        #new-sales-form .btn-add {
            padding: 10px 20px;
            background-color: dimgrey;
            color: white;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }

        #new-sales-form .btn-add:hover {
            background-color: grey;
        }

        #new-sales-form {
            max-width: 600px;
            margin: 0 auto;
        }

        #new-sales-form h2 {
            text-align: center;
            margin-bottom: 25px;
        }

        #new-sales-form #lblMessage {
            display: block;
            margin-top: 15px;
            font-size: 16px;
        }
    </style>

    <div id="new-sales-form">
        <h2>New Sales Entry</h2>

        <div class="form-group">
            <label for="txtCustomerName">Customer Name:</label>
            <asp:TextBox ID="txtCustomerName" runat="server" />
        </div>

        <div class="form-group">
            <label for="txtContact">Contact No.:</label>
            <asp:TextBox ID="txtContact" runat="server" />
        </div>

        <div class="form-group">
            <label for="txtAddress">Customer Address:</label>
            <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" />
        </div>

        <div class="form-group">
            <label for="txtDate">Date:</label>
            <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
        </div>

        <div class="form-group">
            <label for="ddlProduct">Product:</label>
            <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged">
                <asp:ListItem Text="-- Select Product --" Value="" />
                <asp:ListItem Text="Propeller" Value="Propeller" />
                <asp:ListItem Text="Motor" Value="Motor" />
                <asp:ListItem Text="Battery" Value="Battery" />
                <asp:ListItem Text="Frame" Value="Frame" />
                <asp:ListItem Text="ESC" Value="ESC" />
                <asp:ListItem Text="Flight Controller" Value="Flight Controller" />
                <asp:ListItem Text="GPS Module" Value="GPS Module" />
                <asp:ListItem Text="Transmitter" Value="Transmitter" />
                <asp:ListItem Text="Receiver" Value="Receiver" />
                <asp:ListItem Text="Camera" Value="Camera" />
                <asp:ListItem Text="Antenna" Value="Antenna" />
                <asp:ListItem Text="Landing Gear" Value="Landing Gear" />
                <asp:ListItem Text="Others" Value="Others" />
            </asp:DropDownList>
        </div>

        <div class="form-group" id="divOtherProduct" runat="server" visible="false">
            <label for="txtOtherProduct">Specify Product Name:</label>
            <asp:TextBox ID="txtOtherProduct" runat="server" />
        </div>

        <div class="form-group">
            <label for="txtSpec">Specification:</label>
            <asp:TextBox ID="txtSpec" runat="server" />
        </div>

        <div class="form-group">
            <label for="txtPrice">Price (INR):</label>
            <asp:TextBox ID="txtPrice" runat="server" TextMode="Number" />
        </div>

        <div class="form-group">
            <label for="txtQty">Quantity:</label>
            <asp:TextBox ID="txtQty" runat="server" TextMode="Number" />
        </div>

        <div class="form-group">
            <label for="ddlPaymentMethod">Payment Method:</label>
            <asp:DropDownList ID="ddlPaymentMethod" runat="server">
                <asp:ListItem Text="-- Select Payment Method --" Value="" />
                <asp:ListItem Text="Cash" Value="Cash" />
                <asp:ListItem Text="UPI" Value="UPI" />
                <asp:ListItem Text="Card" Value="Card" />
                <asp:ListItem Text="Online Transfer" Value="Online Transfer" />
            </asp:DropDownList>
        </div>

        <div class="form-group">
            <label for="txtPaidAmount">Amount Paid (INR):</label>
            <asp:TextBox ID="txtPaidAmount" runat="server" TextMode="Number" />
        </div>

        <div class="form-group">
            <label for="txtDiscount">Discount (%):</label>
            <asp:TextBox ID="txtDiscount" runat="server" TextMode="Number" />
        </div>

        <div class="form-group">
            <label for="txtAmountLeft">Amount Left (INR):</label>
            <asp:TextBox ID="txtAmountLeft" runat="server" TextMode="Number" ReadOnly="true" />
        </div>

        <asp:Button ID="btnAdd" runat="server" CssClass="btn-add" Text="Add to List" OnClick="btnAdd_Click" />
    </div>

    <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="True" />
</asp:Content>
