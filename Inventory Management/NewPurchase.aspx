<%@ Page Title="New Purchase" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="NewPurchase.aspx.vb" Inherits="Inventory_Management.WebForm13" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .form-container {
            max-width: 650px;
            margin: auto;
            padding: 20px;
        }

        .form-group {
            margin-bottom: 15px;
        }

        label {
            font-weight: bold;
        }

        .form-group input, .form-group select, .form-group textarea {
            width: 100%;
            padding: 8px;
            border-radius: 4px;
            border: 1px solid #ccc;
        }

        .btn-save {
            background-color: dimgrey;
            color: white;
            padding: 10px 25px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-save:hover {
            background-color: grey;
        }

        #divOtherItem {
            display: none;
        }
    </style>

    <div class="form-container">
        <h2>New Purchase Entry</h2>


        <div class="form-group">
            <label for="rblItemType">Item Type:</label>
            <asp:RadioButtonList ID="rblItemType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="rblItemType_SelectedIndexChanged" RepeatDirection="Horizontal">
                <asp:ListItem Text="Single Item" Value="Single" Selected="True" />
                <asp:ListItem Text="Composite Item" Value="Composite" />
            </asp:RadioButtonList>
        </div>

        <!-- SINGLE CATEGORY DROPDOWN -->
        <div class="form-group" id="divSingleCategory" runat="server">
            <label for="ddlCategory">Category:</label>
            <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="True" OnSelectedIndexChanged="CategoryChanged">
                <asp:ListItem Text="-- Select Category --" Value="" />
                <asp:ListItem Text="Propeller" />
                <asp:ListItem Text="Motor" />
                <asp:ListItem Text="Battery" />
                <asp:ListItem Text="Frame" />
                <asp:ListItem Text="ESC" />
                <asp:ListItem Text="Flight Controller" />
                <asp:ListItem Text="GPS Module" />
                <asp:ListItem Text="Transmitter" />
                <asp:ListItem Text="Receiver" />
                <asp:ListItem Text="Camera" />
                <asp:ListItem Text="Antenna" />
                <asp:ListItem Text="Landing Gear" />
                <asp:ListItem Text="Other" />
            </asp:DropDownList>
        </div>

        <!-- MULTIPLE CATEGORY CHECKBOX -->
        <div class="form-group" id="divMultiCategory" runat="server" visible="false">
            <label for="cblCategory">Categories (Select Multiple):</label>
            <asp:CheckBoxList ID="cblCategory" runat="server" AutoPostBack="True" OnSelectedIndexChanged="CategoryChanged">
                <asp:ListItem Text="Propeller" />
                <asp:ListItem Text="Motor" />
                <asp:ListItem Text="Battery" />
                <asp:ListItem Text="Frame" />
                <asp:ListItem Text="ESC" />
                <asp:ListItem Text="Flight Controller" />
                <asp:ListItem Text="GPS Module" />
                <asp:ListItem Text="Transmitter" />
                <asp:ListItem Text="Receiver" />
                <asp:ListItem Text="Camera" />
                <asp:ListItem Text="Antenna" />
                <asp:ListItem Text="Landing Gear" />
                <asp:ListItem Text="Other" />
            </asp:CheckBoxList>
        </div>

        <div class="form-group" id="divOtherItem" runat="server" visible="false">
            <label for="txtOtherItem">Specify Other Item:</label>
            <asp:TextBox ID="txtOtherItem" runat="server" />
        </div>

        <div class="form-group">
            <label for="txtSpecification">Specification:</label>
            <asp:TextBox ID="txtSpecification" runat="server" />
        </div>
        

        <div class="form-group">
            <label for="txtQuantity">Quantity:</label>
            <asp:TextBox ID="txtQuantity" runat="server" TextMode="Number" />
        </div>

        <div class="form-group">
            <label for="txtDate">Purchase Date:</label>
            <asp:TextBox ID="txtDate" runat="server" TextMode="Date" />
        </div>

        <div class="form-group">
            <label for="txtPrice">Price (INR):</label>
            <asp:TextBox ID="txtPrice" runat="server" TextMode="Number" />
        </div>

                  <div class="form-group">
    <label for="txtVendor">Vendor Source</label>
    <asp:TextBox ID="txtVendor" runat="server" />
</div>
        <div class="form-group">
            <label for="ddlPaymentMethod">Payment Method:</label>
            <asp:DropDownList ID="ddlPaymentMethod" runat="server">
                <asp:ListItem Text="-- Select Payment Method --" Value="" />
                <asp:ListItem Text="Cash" />
                <asp:ListItem Text="Card" />
                <asp:ListItem Text="Online Transfer" />
                <asp:ListItem Text="UPI" />
                <asp:ListItem Text="Cheque" />
            </asp:DropDownList>
        </div>

        <asp:Button ID="btnSave" runat="server" Text="Save Purchase" CssClass="btn-save" OnClick="btnSave_Click" />
        <br /><br />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="True" />
    </div>
</asp:Content>
