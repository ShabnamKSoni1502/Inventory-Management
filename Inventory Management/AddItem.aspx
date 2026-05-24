<%@ Page Title="Add Item" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="AddItem.aspx.vb" Inherits="Inventory_Management.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        /* Scoped styles for the AddItem page */
        .add-item-page .form-container {
            max-width: 700px;
            margin: 40px auto;
            background-color: #fdfdfd;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 8px 16px rgba(0, 0, 0, 0.1);
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .add-item-page .form-container h2 {
            text-align: center;
            margin-bottom: 25px;
            color: #333;
        }

        .add-item-page .form-table {
            width: 100%;
        }

        .add-item-page .form-table td {
            padding: 12px 10px;
            vertical-align: middle;
        }

        .add-item-page .input-box {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ccc;
            border-radius: 6px;
            font-size: 14px;
            transition: border 0.3s ease;
        }

        .add-item-page .input-box:focus {
            border-color: #888;
            outline: none;
        }

        .add-item-page .btn-login {
            padding: 10px 24px;
            background-color: #6c757d;
            color: white;
            border: none;
            border-radius: 6px;
            font-size: 15px;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }

        .add-item-page .btn-login:hover {
            background-color: #5a6268;
        }
    </style>

    <div class="add-item-page">
        <div class="form-container">
            <h2>Add New Item</h2>
            <table class="form-table">
                <tr>
                    <td>Item Name:</td>
                    <td><asp:TextBox ID="txtItemName" runat="server" CssClass="input-box" /></td>
                </tr>
                <tr>
                    <td>Category:</td>
                    <td>
                        <asp:DropDownList ID="ddlCategory" runat="server" CssClass="input-box">
                            <asp:ListItem Text="Select Category" Value="" />
                            <asp:ListItem Text="Frame" Value="Frame" />
                            <asp:ListItem Text="Motor" Value="Motor" />
                            <asp:ListItem Text="ESC" Value="ESC" />
                            <asp:ListItem Text="Flight Controller" Value="Flight Controller" />
                            <asp:ListItem Text="GPS Module" Value="GPS Module" />
                            <asp:ListItem Text="Battery" Value="Battery" />
                            <asp:ListItem Text="Propeller" Value="Propeller" />
                            <asp:ListItem Text="Transmitter" Value="Transmitter" />
                            <asp:ListItem Text="Receiver" Value="Receiver" />
                            <asp:ListItem Text="Camera" Value="Camera" />
                            <asp:ListItem Text="Gimbal" Value="Gimbal" />
                            <asp:ListItem Text="Other" Value="Other" />
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>Specification:</td>
                    <td><asp:TextBox ID="txtSpecification" runat="server" CssClass="input-box" TextMode="MultiLine" Rows="3" /></td>
                </tr>
                <tr>
                    <td>Quantity:</td>
                    <td><asp:TextBox ID="txtQuantity" runat="server" CssClass="input-box" TextMode="Number" AutoPostBack="true" OnTextChanged="CalculateTotalPrice" /></td>
                </tr>
                <tr>
    <td>Location:</td>
    <td>
        <asp:DropDownList ID="ddlLocation" runat="server" CssClass="input-box">
            <asp:ListItem Text="Select Location" Value="" />
            <asp:ListItem Text="Bhopal" Value="Bhopal" />
            <asp:ListItem Text="Jaipur" Value="Jaipur" />
            <asp:ListItem Text="Indore" Value="Indore" />
            <asp:ListItem Text="Dodi" Value="Dodi" />
        </asp:DropDownList>
    </td>
</tr>
                <tr>
                    <td>Price per Item:</td>
                    <td><asp:TextBox ID="txtPricePerItem" runat="server" CssClass="input-box" TextMode="Number" AutoPostBack="true" OnTextChanged="CalculateTotalPrice" /></td>
                </tr>
                <tr>
                    <td>Total Price:</td>
                    <td><asp:TextBox ID="txtTotalPrice" runat="server" CssClass="input-box" Enabled="false" /></td>
                </tr>
                <tr>
                    <td>Upload Image:</td>
                    <td><asp:FileUpload ID="FileUpload1" runat="server" CssClass="input-box" /></td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: center;">
                        <asp:Button ID="btnSave" runat="server" Text="Add Item" CssClass="btn-login" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
