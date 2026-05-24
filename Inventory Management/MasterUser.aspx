<%@ Page Title="Master Dashboard" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="MasterUser.aspx.vb" Inherits="Inventory_Management.WebForm3" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f4f7fa;
            margin: 0;
            padding: 0;
        }

        .dashboard-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 20px;
            margin: 30px;
            padding: 20px;
        }

        .card {
            background-color: #ffffff;
            border-radius: 10px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
            transition: all 0.3s ease;
            padding: 20px;
            text-align: center;
            position: relative;
            overflow: hidden;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }

        .card:hover {
            transform: translateY(-10px);
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.15);
        }

        .card h3 {
            color: #333;
            font-size: 1.5em;
            margin-bottom: 15px;
            font-weight: 600;
        }

        .card p {
            color: #666;
            font-size: 1em;
            margin-bottom: 20px;
        }

        .card a, .card button {
            margin-top: 10px;
            padding: 12px 20px;
            background-color: dimgrey;
            color: #fff;
            text-decoration: none;
            border: none;
            border-radius: 5px;
            font-size: 1em;
            transition: background-color 0.3s ease;
        }

        .card a:hover, .card button:hover {
            background-color: grey;
        }

        .card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 4px;
            background-color: grey;
            transition: width 0.3s ease;
        }

        .card:hover::before {
            width: 100%;
        }

        .card-text {
            flex-grow: 1;
        }

        .card-footer {
            text-align: center;
            padding-top: 10px;
        }
    </style>

    <h2 style="text-align:center; color: #333; margin-bottom: 40px;">Master Dashboard</h2>
    
    <div class="dashboard-container">
        <!-- Card 1: Approve Users -->
        <div class="card">
            <div class="card-text">
                <h3>Approve New Users</h3>
                <p>Review and approve newly registered users before they can log in.</p>
            </div>
            <div class="card-footer">
                <a href="ManageUser.aspx">Manage Users</a>
            </div>
        </div>

        <!-- Card 2: Inventory History -->
        <div class="card">
            <div class="card-text">
                <h3>Inventory Changes</h3>
                <p>View historical vs. current inventory changes over time.</p>
            </div>
            <div class="card-footer">
                <a href="Inventory.aspx">View Inventory Logs</a>
            </div>
        </div>

        <!-- Card 3: Admin Requests -->
        <div class="card">
            <div class="card-text">
                <h3>Approve Customer Requests</h3>
                <p>Check and approve requests submitted by Customers.</p>
            </div>
            <div class="card-footer">
                <a href="RequestApproval.aspx">Review Requests</a>
            </div>
        </div>

        <!-- Card 4: Documents Approval -->
        <div class="card">
            <div class="card-text">
                <h3>Approve Documents</h3>
                <p>Verify and approve uploaded documents by Admins.</p>
            </div>
            <div class="card-footer">
                <a href="DocumentApproval.aspx">Check Documents</a>
            </div>
        </div>
    </div>

</asp:Content>
