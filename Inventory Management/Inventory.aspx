<%@ Page Title="Inventory by Category" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="Inventory.aspx.vb" Inherits="Inventory_Management.WebForm5" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .inventory-container {
            max-width: 1200px;
            margin: 30px auto;
            padding: 20px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .category-section {
            margin-bottom: 40px;
            border: 1px solid #ddd;
            border-radius: 8px;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.1);
        }

        .category-title {
            background-color: #2c3e50;
            color: #fff;
            padding: 12px 20px;
            font-size: 18px;
            border-top-left-radius: 8px;
            border-top-right-radius: 8px;
        }

        .gridview-style {
            width: 100%;
            border-collapse: collapse;
        }

        .gridview-style th, .gridview-style td {
            padding: 10px;
            border: 1px solid #ddd;
            text-align: center;
        }

        .gridview-style th {
            background-color: #f2f2f2;
            font-weight: bold;
        }

        .back-button {
            display: block;
            width: 180px;
            padding: 10px;
            margin: 30px auto;
            text-align: center;
            background-color: #444;
            color: white;
            border-radius: 8px;
            text-decoration: none;
        }

        .back-button:hover {
            background-color: #007bff;
        }
    </style>

    <div class="inventory-container">

        <a href="MasterUser.aspx" class="back-button">← Back to Dashboard</a>

        <%-- Repeat for each category --%>

        <div class="category-section">
            <div class="category-title">Frame</div>
            <asp:GridView ID="gvFrame" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Motor</div>
            <asp:GridView ID="gvMotor" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">ESC</div>
            <asp:GridView ID="gvESC" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Flight Controller</div>
            <asp:GridView ID="gvFlightController" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">GPS Module</div>
            <asp:GridView ID="gvGPS" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Battery</div>
            <asp:GridView ID="gvBattery" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Propeller</div>
            <asp:GridView ID="gvPropeller" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Transmitter</div>
            <asp:GridView ID="gvTransmitter" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Receiver</div>
            <asp:GridView ID="gvReceiver" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Camera</div>
            <asp:GridView ID="gvCamera" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Gimbal</div>
            <asp:GridView ID="gvGimbal" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="category-section">
            <div class="category-title">Other</div>
            <asp:GridView ID="gvOther" runat="server" CssClass="gridview-style" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                    <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                    <asp:BoundField DataField="Stock" HeaderText="Stock" />
                </Columns>
            </asp:GridView>
        </div>

    </div>
</asp:Content>
