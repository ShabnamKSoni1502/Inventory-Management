<%@ Page Title="Search Panel" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="SearchPanel.aspx.vb" Inherits="Inventory_Management.WebForm22" %>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">

    <style type="text/css">
        .search-container {
            background-color: #fff;
            border-radius: 8px;
            padding: 20px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }

        .search-title {
            font-size: 24px;
            font-weight: bold;
            margin-bottom: 20px;
            color: #333;
            border-bottom: 2px solid #ddd;
            padding-bottom: 10px;
        }

        .search-options {
            display: flex;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 20px;
        }

        .search-field {
            flex: 1;
            min-width: 200px;
        }

        .search-label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
            color: #555;
        }

        .search-input,
        .search-dropdown {
            width: 100%;
            padding: 8px;
            border: 1px solid #ddd;
            border-radius: 4px;
            box-sizing: border-box;
        }

        .search-buttons {
            display: flex;
            gap: 10px;
            margin-top: 15px;
        }

        .search-btn {
            padding: 8px 20px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-weight: bold;
            transition: background-color 0.3s;
        }

        .search-btn-primary {
            background-color: #4CAF50;
            color: white;
        }

        .search-btn-secondary {
            background-color: #f44336;
            color: white;
        }

        .search-btn:hover {
            opacity: 0.9;
        }

        .results-container {
            background-color: #fff;
            border-radius: 8px;
            padding: 20px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }

        .results-title {
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 15px;
            color: #333;
        }

        .results-grid {
            width: 100%;
            border-collapse: collapse;
        }

        .results-grid th {
            background-color: #f2f2f2;
            padding: 10px;
            text-align: left;
            border-bottom: 2px solid #ddd;
        }

        .results-grid td {
            padding: 8px 10px;
            border-bottom: 1px solid #eee;
        }

        .results-grid tr:hover {
            background-color: #f9f9f9;
        }

        .no-results {
            font-style: italic;
            color: #777;
            text-align: center;
            padding: 20px 0;
        }

        .pager {
            margin-top: 15px;
            text-align: center;
        }

        .export-options {
            margin-top: 15px;
            text-align: right;
        }
    </style>

    <!-- Button to Show Search Panel -->
    <asp:Button ID="btnShowSearch" runat="server" Text="Show Search Panel" CssClass="search-btn search-btn-primary" OnClick="btnShowSearch_Click" />

    <!-- Search Panel (Initially Hidden) -->
    <asp:Panel ID="pnlSearchPanel" runat="server" Visible="False">
        <div class="search-container">
            <h2 class="search-title">Advanced Search</h2>

            <!-- Search Options -->
            <div class="search-options">
                <div class="search-field">
                    <asp:Label ID="lblSearchCategorySP" runat="server" Text="Search In:" CssClass="search-label"></asp:Label>
                    <asp:DropDownList ID="ddlSearchCategory" runat="server" CssClass="search-dropdown" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchCategory_SelectedIndexChanged">
                        <asp:ListItem Value="Inventory">Inventory</asp:ListItem>
                        <asp:ListItem Value="Sales">Sales</asp:ListItem>
                        <asp:ListItem Value="Purchases">Purchases</asp:ListItem>
                        <asp:ListItem Value="Requests">Requests</asp:ListItem>
                        <asp:ListItem Value="Documents">Documents</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="search-field">
                    <asp:Label ID="lblSearchField" runat="server" Text="Search By:" CssClass="search-label"></asp:Label>
                    <asp:DropDownList ID="ddlSearchField" runat="server" CssClass="search-dropdown"></asp:DropDownList>
                </div>

                <div class="search-field">
                    <asp:Label ID="lblSearchValue" runat="server" Text="Search Value:" CssClass="search-label"></asp:Label>
                    <asp:TextBox ID="txtSearchValue" runat="server" CssClass="search-input"></asp:TextBox>
                </div>

                <div class="search-field">
                    <asp:Label ID="lblLocation" runat="server" Text="Location:" CssClass="search-label"></asp:Label>
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="search-dropdown">
                        <asp:ListItem Value="">All Locations</asp:ListItem>
                        <asp:ListItem Value="Bhopal">Bhopal</asp:ListItem>
                        <asp:ListItem Value="Indore">Indore</asp:ListItem>
                        <asp:ListItem Value="Jaipur">Jaipur</asp:ListItem>
                        <asp:ListItem Value="Dodi">Dodi</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="search-options">
                <div class="search-field">
                    <asp:Label ID="lblDateFrom" runat="server" Text="Date From:" CssClass="search-label"></asp:Label>
                    <asp:TextBox ID="txtDateFrom" runat="server" CssClass="search-input" TextMode="Date"></asp:TextBox>
                </div>

                <div class="search-field">
                    <asp:Label ID="lblDateTo" runat="server" Text="Date To:" CssClass="search-label"></asp:Label>
                    <asp:TextBox ID="txtDateTo" runat="server" CssClass="search-input" TextMode="Date"></asp:TextBox>
                </div>

                <div class="search-field">
                    <asp:Label ID="lblSortBy" runat="server" Text="Sort By:" CssClass="search-label"></asp:Label>
                    <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="search-dropdown"></asp:DropDownList>
                </div>

                <div class="search-field">
                    <asp:Label ID="lblSortOrder" runat="server" Text="Sort Order:" CssClass="search-label"></asp:Label>
                    <asp:DropDownList ID="ddlSortOrder" runat="server" CssClass="search-dropdown">
                        <asp:ListItem Value="ASC">Ascending</asp:ListItem>
                        <asp:ListItem Value="DESC">Descending</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="search-buttons">
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="search-btn search-btn-primary" OnClick="btnSearch_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="search-btn search-btn-secondary" OnClick="btnClear_Click" />
                <asp:Button ID="btnExport" runat="server" Text="Export Results" CssClass="search-btn search-btn-primary" OnClick="btnExport_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- Results Section -->
    <div class="results-container">
        <h3 class="results-title">Search Results</h3>
        <asp:Panel ID="pnlResults" runat="server">
            <asp:GridView ID="gvSearchResults" runat="server" AutoGenerateColumns="False" 
                CssClass="results-grid" AllowPaging="True" PageSize="10" 
                OnPageIndexChanging="gvSearchResults_PageIndexChanging" 
                EmptyDataText="No records found matching your search criteria."
                GridLines="None">
                <PagerStyle CssClass="pager" />
            </asp:GridView>
        </asp:Panel>
    </div>

    <asp:Literal ID="litDebug" runat="server" Visible="false"></asp:Literal>

</asp:Content>
