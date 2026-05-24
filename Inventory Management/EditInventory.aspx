<%@ Page Title="Manage Inventory" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="EditInventory.aspx.vb" Inherits="Inventory_Management.WebForm7" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .inventory-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .inventory-table th, .inventory-table td {
            border: 1px solid #ddd;
            padding: 10px;
            text-align: center;
        }

        .inventory-table img {
            width: 60px;
            height: 60px;
        }

        .edit-button, .delete-button {
            margin: 0 5px;
            padding: 5px 10px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }

        .edit-button {
            background-color: #28a745;
            color: white;
        }

        .delete-button {
            background-color: #dc3545;
            color: white;
        }

        .back-button {
            margin-bottom: 15px;
            padding: 8px 15px;
            background-color: dimgrey;
            color: white;
            border: none;
            border-radius: 6px;
            cursor: pointer;
        }

        .back-button:hover {
            background-color: grey;
        }
    </style>

    <asp:Button ID="btnBack" runat="server" Text="← Back to Categories" OnClick="btnBack_Click" CssClass="back-button" />
    <h2>Edit Inventory - <asp:Label ID="lblCategory" runat="server" Font-Bold="True" /></h2>

    <asp:GridView ID="gvInventory" runat="server" AutoGenerateColumns="False"
        CssClass="inventory-table" DataKeyNames="ItemID"
        OnRowEditing="gvInventory_RowEditing"
        OnRowCancelingEdit="gvInventory_RowCancelingEdit"
        OnRowUpdating="gvInventory_RowUpdating"
        OnRowDeleting="gvInventory_RowDeleting">
        <Columns>
            <asp:BoundField DataField="ItemID" HeaderText="Item ID" ReadOnly="True" />

            <asp:TemplateField HeaderText="Item Code">
                <ItemTemplate>
                    <asp:Label ID="lblItemCode" runat="server" Text='<%# Eval("ItemCode") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtItemCode" runat="server" Text='<%# Bind("ItemCode") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:BoundField DataField="ItemName" HeaderText="Item Name" ReadOnly="True" />

            <asp:TemplateField HeaderText="Specification">
                <ItemTemplate>
                    <asp:Label ID="lblSpecification" runat="server" Text='<%# Eval("Specification") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtSpecification" runat="server" Text='<%# Bind("Specification") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Location">
                <ItemTemplate>
                    <asp:Label ID="lblLocation" runat="server" Text='<%# Eval("Location") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLocation" runat="server" Text='<%# Bind("Location") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Price">
                <ItemTemplate>
                    <asp:Label ID="lblPricePerItem" runat="server" Text='<%# Eval("PricePerItem") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtPricePerItem" runat="server" Text='<%# Bind("PricePerItem") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Stock">
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Image">
                <ItemTemplate>
                    <asp:Image ID="imgItem" runat="server"
                        ImageUrl='<%# "ImageHandler.ashx?id=" & Eval("ItemID") %>'
                        Width="60px" Height="60px" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:FileUpload ID="fuImage" runat="server" />
                    <asp:Image ID="imgItem" runat="server"
                        ImageUrl='<%# "ImageHandler.ashx?id=" & Eval("ItemID") %>'
                        Width="60px" Height="60px" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>
