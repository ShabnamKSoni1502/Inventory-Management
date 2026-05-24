<%@ Page Title="Edit Sales" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="EditSales.aspx.vb" Inherits="Inventory_Management.WebForm11" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .edit-sales-table {
            width: 100%;
            border-collapse: collapse;
        }

        .edit-sales-table th,
        .edit-sales-table td {
            padding: 8px;
            border: 1px solid #ccc;
            text-align: center;
        }

        .edit-sales-table th {
            background-color: #343a40;
            color: white;
        }

        .edit-container {
            padding: 20px;
        }
    </style>

    <div class="edit-container">
        <h2>Edit Sales Records</h2>
        <asp:GridView ID="gvEditSales" runat="server" AutoGenerateColumns="False" CssClass="edit-sales-table"
            DataKeyNames="SaleID"
    OnRowEditing="gvEditSales_RowEditing"
    OnRowUpdating="gvEditSales_RowUpdating"
    OnRowCancelingEdit="gvEditSales_RowCancelingEdit"
    OnRowDeleting="gvEditSales_RowDeleting">

    <Columns>
        <asp:TemplateField HeaderText="Sale ID">
            <ItemTemplate><%# Eval("SaleID") %></ItemTemplate>
            <EditItemTemplate>
                <asp:Label ID="lblSaleID" runat="server" Text='<%# Eval("SaleID") %>' />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Customer Name">
            <ItemTemplate><%# Eval("CustomerName") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtCustomerName" runat="server" Text='<%# Bind("CustomerName") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Address">
            <ItemTemplate><%# Eval("CustomerAddress") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtAddress" runat="server" Text='<%# Bind("CustomerAddress") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Contact">
            <ItemTemplate><%# Eval("Contact") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtContact" runat="server" Text='<%# Bind("Contact") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Category">
            <ItemTemplate><%# Eval("Category") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtCategory" runat="server" Text='<%# Bind("Category") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Item Description">
            <ItemTemplate><%# Eval("ItemDescription") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtItemDesc" runat="server" Text='<%# Bind("ItemDescription") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Quantity">
            <ItemTemplate><%# Eval("Quantity") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtQuantity" runat="server" Text='<%# Bind("Quantity") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Amount Paid">
            <ItemTemplate><%# Eval("AmountPaid") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtAmountPaid" runat="server" Text='<%# Bind("AmountPaid") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Amount Left">
            <ItemTemplate><%# Eval("AmountLeft") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtAmountLeft" runat="server" Text='<%# Bind("AmountLeft") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Payment Method">
            <ItemTemplate><%# Eval("PaymentMethod") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtPaymentMethod" runat="server" Text='<%# Bind("PaymentMethod") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

      
        <asp:TemplateField HeaderText="Discount">
            <ItemTemplate><%# Eval("Discount") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtDiscount" runat="server" Text='<%# Bind("Discount") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

       
        <asp:TemplateField HeaderText="Return Status">
            <ItemTemplate><%# Eval("ReturnStatus") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtReturnStatus" runat="server" Text='<%# Bind("ReturnStatus") %>' CssClass="form-control" />
            </EditItemTemplate>
        </asp:TemplateField>

      
        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
    </Columns>
        </asp:GridView>
    </div>
</asp:Content>
