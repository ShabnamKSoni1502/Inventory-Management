<%@ Page Title="Dashboard" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="Home.aspx.vb" Inherits="Inventory_Management.WebForm2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .dashboard-title {
            font-size: 28px;
            font-weight: bold;
            margin-bottom: 20px;
            color: #2c3e50;
            text-align: center;
        }

        .grid-title, .chart-title, .summary-title {
            font-size: 20px;
            font-weight: bold;
            margin-top: 30px;
            color: black;
        }

        .styled-grid {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
        }

        .styled-grid th, .styled-grid td {
            border: 1px solid #ccc;
            padding: 8px;
            text-align: center;
        }

        .styled-grid th {
            background-color: #808080;
            color: white;
        }

        .chart-container {
            margin: 20px auto;
            text-align: center;
        }

        .summary-boxes {
            display: flex;
            flex-wrap: wrap;
            gap: 20px;
            margin-top: 20px;
        }

        .summary-box {
            flex: 1 1 30%;
            background-color: darkgray;
            border: 1px solid #ccc;
            padding: 15px;
            border-radius: 8px;
            text-align: center;
            font-size: 16px;
            font-weight: bold;
            color: #333;
        }

        .filter-area {
            margin-bottom: 20px;
            text-align: center;
        }

        .filter-section {
            background-color: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 25px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .filter-title {
            font-size: 18px;
            font-weight: bold;
            margin-bottom: 10px;
            color: #495057;
        }

        .filter-control {
            margin: 0 10px;
            padding: 5px 10px;
            border: 1px solid #ced4da;
            border-radius: 5px;
        }

        .filter-btn {
            background-color: #6c757d;
            color: white;
            border: none;
            padding: 5px 15px;
            border-radius: 5px;
            cursor: pointer;
        }

        .filter-btn:hover {
            background-color: #5a6268;
        }

        .status-pending {
            background-color: #ffeeba;
        }

        .status-accepted {
            background-color: #c3e6cb;
        }

        .status-rejected {
            background-color: #f5c6cb;
        }
        
        .dashboard-section {
            margin-bottom: 30px;
            background-color: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 6px rgba(0,0,0,0.1);
        }
        
        .chart-row {
            display: flex;
            justify-content: space-between;
            margin-bottom: 30px;
        }
        
        .chart-box {
            flex: 0 0 48%;
            background-color: white;
            padding: 15px;
            border-radius: 10px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
    </style>

    <div class="dashboard-title">Drone Inventory Management Dashboard</div>

    <div class="filter-section">
        <div class="filter-title">Filter Dashboard Data</div>
        <div style="display:flex; justify-content:center; align-items:center;">
            <asp:DropDownList ID="ddlDateRange" runat="server" CssClass="filter-control">
                <asp:ListItem Text="Today" Value="Today" />
                <asp:ListItem Text="This Week" Value="Week" />
                <asp:ListItem Text="This Month" Value="Month" />
                <asp:ListItem Text="This Year" Value="Year" />
                <asp:ListItem Text="All Time" Value="All" Selected="True" />
            </asp:DropDownList>
            
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="filter-control">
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
            
            <asp:Button ID="btnApplyFilter" runat="server" Text="Apply Filter" CssClass="filter-btn" OnClick="btnApplyFilter_Click" />
            <asp:Button ID="btnResetFilter" runat="server" Text="Reset" CssClass="filter-btn" OnClick="btnResetFilter_Click" />
        </div>
    </div>

    <div class="dashboard-section">
        <div class="summary-title">Key Metrics</div>
        <div class="summary-boxes">
            <asp:Label ID="lblTotalInventory" runat="server" CssClass="summary-box" Text="Total Inventory: 245 items" />
            <asp:Label ID="lblTotalSales" runat="server" CssClass="summary-box" Text="Total Sales: $12,450" />
            <asp:Label ID="lblPendingRequests" runat="server" CssClass="summary-box" Text="Pending Requests: 8" />
            <asp:Label ID="lblLowStock" runat="server" CssClass="summary-box" Text="Low Stock Items: 5" />
            <asp:Label ID="lblTotalPurchases" runat="server" CssClass="summary-box" Text="Recent Purchases: 12" />
            <asp:Label ID="lblTotalReturns" runat="server" CssClass="summary-box" Text="Recent Returns: 3" />
        </div>
    </div>

    <div class="chart-row">
        <div class="chart-box">
            <div class="chart-title">Inventory Distribution</div>
            <asp:Chart ID="InventoryChart" runat="server" Width="500px" Height="300px">
                <Series>
                    <asp:Series Name="Inventory" ChartType="Pie" IsValueShownAsLabel="true" LabelFormat="{0}%" />
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1" />
                </ChartAreas>
                <Legends>
                    <asp:Legend Name="Legend1" Docking="Bottom" Alignment="Center" />
                </Legends>
            </asp:Chart>
        </div>
        
        <div class="chart-box">
            <div class="chart-title">Sales Trend</div>
            <asp:Chart ID="SalesChart" runat="server" Width="500px" Height="300px">
                <Series>
                    <asp:Series Name="Sales" ChartType="Column" />
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1" />
                </ChartAreas>
            </asp:Chart>
        </div>
    </div>

    <div class="dashboard-section">
        <div class="grid-title">Recent Inventory Updates</div>
        <asp:GridView ID="gvInventory" runat="server" AutoGenerateColumns="False" CssClass="styled-grid">
            <Columns>
                <asp:BoundField DataField="ItemID" HeaderText="Item ID" />
                <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="PricePerItem" HeaderText="Price Per Item" DataFormatString="{0:C}" />
                <asp:BoundField DataField="TotalPrice" HeaderText="Total Value" DataFormatString="{0:C}" />
                <asp:BoundField DataField="Location" HeaderText="Location" />
                <asp:BoundField DataField="UpdatedDateAndTime" HeaderText="Last Updated" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="dashboard-section">
        <div class="grid-title">Recent Sales</div>
        <asp:GridView ID="gvSales" runat="server" AutoGenerateColumns="False" CssClass="styled-grid">
            <Columns>
                <asp:BoundField DataField="SaleID" HeaderText="Sale ID" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="Product" HeaderText="Product" />
                <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Price" HeaderText="Unit Price" DataFormatString="{0:C}" />
                <asp:BoundField DataField="AmountPaid" HeaderText="Amount Paid" DataFormatString="{0:C}" />
                <asp:BoundField DataField="SaleDateTime" HeaderText="Sale Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <%# GetSaleStatus(Eval("IsReturned")) %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="dashboard-section">
        <div class="grid-title">Recent Purchase Orders</div>
        <asp:GridView ID="gvPurchases" runat="server" AutoGenerateColumns="False" CssClass="styled-grid">
            <Columns>
                <asp:BoundField DataField="PurchaseID" HeaderText="Purchase ID" />
                <asp:BoundField DataField="ItemType" HeaderText="Item Type" />
                <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
                <asp:BoundField DataField="VendorSource" HeaderText="Vendor" />
                <asp:BoundField DataField="PurchaseDate" HeaderText="Purchase Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:TemplateField HeaderText="Return Status">
                    <ItemTemplate>
                        <%# GetReturnStatus(Eval("ReturnStatus"), Eval("ReturnQuantity")) %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div class="dashboard-section">
        <div class="grid-title">Item Requests</div>
        <asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="False" CssClass="styled-grid" OnRowDataBound="gvRequests_RowDataBound">
            <Columns>
                <asp:BoundField DataField="RequestID" HeaderText="Request ID" />
                <asp:BoundField DataField="CustomerName" HeaderText="Customer" />
                <asp:BoundField DataField="ItemName" HeaderText="Item" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="Priority" HeaderText="Priority" />
                <asp:BoundField DataField="RequestDate" HeaderText="Request Date" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="RequestStatus" HeaderText="Status" />
                <asp:TemplateField HeaderText="Rejection Reason">
                    <ItemTemplate>
                        <%# Eval("ReasonForRejection") %>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>