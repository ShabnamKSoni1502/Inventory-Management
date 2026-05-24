<%@ Page Title="Inventory Details" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="InventoryDetails.aspx.vb" Inherits="Inventory_Management.InventoryDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    
    <style>
        .inventory-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }
        .inventory-table th, .inventory-table td {
            border: 1px solid #ddd;
            padding: 8px;
            text-align: center;
        }
        .inventory-table img {
            width: 60px;
            height: 60px;
            object-fit: cover;
            border-radius: 5px;
        }
        .btn {
            padding: 6px 12px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            color: #fff;
        }
        .btn-back {
            background-color: dimgrey;
            margin-bottom: 20px;
        }
        .btn-request {
            background-color: dimgray;
        }
        .btn-cancel {
            background-color: #6c757d;
            margin-left: 5px;
        }
        .form-group {
            margin: 15px 0;
        }
        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
        }
        .form-control {
            width: 100%;
            padding: 6px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }
        .modal-overlay {
            position: fixed;
            top: 0; left: 0;
            width: 100%; height: 100%;
            background-color: rgba(0,0,0,0.5);
            z-index: 999;
        }
        .modal-panel {
            position: fixed;
            top: 50%; left: 50%;
            transform: translate(-50%, -50%);
            background: #fff;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 0 15px rgba(0,0,0,0.3);
            width: 400px;
            z-index: 1000;
        }
        .disabled {
            background-color: #f0f0f0;
            color: #cccccc;
            cursor: not-allowed;
        }
    </style>

    <!-- Back Button -->
    <asp:Button ID="btnBack" runat="server" Text="← Back to Categories" CssClass="btn btn-back" OnClick="btnBack_Click" />

    <!-- Inventory Heading -->
    <h2>Inventory Items - <asp:Label ID="lblCategory" runat="server" Font-Bold="True" /></h2>

    <!-- Inventory GridView -->
   <asp:GridView ID="gvInventory" runat="server" AutoGenerateColumns="False" CssClass="inventory-table" 
                DataKeyNames="ItemID" OnDataBound="gvInventory_DataBound" OnRowCommand="gvInventory_RowCommand">
        <Columns>
            <asp:BoundField DataField="ItemID" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="ItemName" HeaderText="Item Name" ReadOnly="True" />
            <asp:BoundField DataField="Specification" HeaderText="Specification" ReadOnly="True" />
            <asp:BoundField DataField="Location" HeaderText="Location" ReadOnly="True" />
            <asp:BoundField DataField="PricePerItem" HeaderText="Price" ReadOnly="True" />
            <asp:BoundField DataField="Quantity" HeaderText="Stock" ReadOnly="True" />
            <asp:BoundField DataField="Category" HeaderText="Category" ReadOnly="True" />
            <asp:TemplateField HeaderText="Image">
                <ItemTemplate>
                    <asp:Image ID="imgItem" runat="server" ImageUrl='<%# "ImageHandler.ashx?id=" & Eval("ItemID") %>' />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Action">
    <ItemTemplate>
        <asp:Button ID="btnRequest" runat="server" Text="Request"
    CommandName="Request" 
    CommandArgument='<%# Eval("ItemID").ToString() & "," & Eval("ItemName").ToString() & "," & Eval("Category").ToString() %>'
    CssClass='<%# GetRequestButtonCss(Container.DataItem) %>'
    Enabled='<%# IsRequestButtonEnabled(Container.DataItem) %>' />

    </ItemTemplate>
</asp:TemplateField>

        </Columns>
    </asp:GridView>

    <!-- Modal Overlay -->
    <asp:Panel ID="pnlModalOverlay" runat="server" CssClass="modal-overlay" Visible="false"></asp:Panel>

    <!-- Request Modal -->
    <asp:Panel ID="pnlRequestModal" runat="server" CssClass="modal-panel" Visible="false">
        <h3>Request Item</h3>

        <div class="form-group">
            <asp:Label ID="lblItemDetails" runat="server" Font-Bold="true"></asp:Label>
        </div>

        <!-- Hidden Fields -->
        <asp:HiddenField ID="hdnItemID" runat="server" />
        <asp:HiddenField ID="hdnItemName" runat="server" />
        <asp:HiddenField ID="hdnCategory" runat="server" />

        <!-- Quantity -->
        <div class="form-group">
            <label for="<%= txtQuantity.ClientID %>">Quantity:</label>
            <asp:TextBox ID="txtQuantity" runat="server" TextMode="Number" CssClass="form-control" min="1"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtQuantity"
                ErrorMessage="Quantity is required" ValidationGroup="RequestValidation" ForeColor="Red" />
            <asp:CompareValidator ID="cvQuantity" runat="server" ControlToValidate="txtQuantity"
                ValueToCompare="0" Operator="GreaterThan" Type="Integer"
                ErrorMessage="Quantity must be greater than 0" ValidationGroup="RequestValidation" ForeColor="Red" />
        </div>

        <!-- Priority -->
        <div class="form-group">
            <label for="<%= ddlPriority.ClientID %>">Priority:</label>
            <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
                <asp:ListItem Text="Low" Value="Low" />
                <asp:ListItem Text="Medium" Value="Medium" Selected="True" />
                <asp:ListItem Text="High" Value="High" />
                <asp:ListItem Text="Urgent" Value="Urgent" />
            </asp:DropDownList>
        </div>

        <!-- Purpose -->
        <div class="form-group">
            <label for="<%= txtPurpose.ClientID %>">Purpose:</label>
            <asp:TextBox ID="txtPurpose" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvPurpose" runat="server" ControlToValidate="txtPurpose"
                ErrorMessage="Purpose is required" ValidationGroup="RequestValidation" ForeColor="Red" />
        </div>

        <!-- Modal Buttons -->
        <div style="text-align: right; margin-top: 15px;">
            <asp:Button ID="btnSubmitRequest" runat="server" Text="Submit" ValidationGroup="RequestValidation"
                OnClick="btnSubmitRequest_Click" CssClass="btn btn-request" />
            <asp:Button ID="btnCancelRequest" runat="server" Text="Cancel" CausesValidation="false"
                OnClick="btnCancelRequest_Click" CssClass="btn btn-cancel" />
        </div>
    </asp:Panel>

</asp:Content>