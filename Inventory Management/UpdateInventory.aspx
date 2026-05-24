<%@ Page Title="View Inventory" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="UpdateInventory.aspx.vb" Inherits="Inventory_Management.WebForm6" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        .category-card {
            display: inline-block;
            width: 200px;
            margin: 15px;
            padding: 15px;
            text-align: center;
            border: 1px solid #ccc;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
            cursor: pointer;
            transition: transform 0.2s ease;
        }

        .category-card:hover {
            transform: scale(1.05);
            background-color: #f5f5f5;
        }

        .category-img {
            width: 80px;
            height: 80px;
            margin-bottom: 10px;
        }
    </style>

    <h2>Select Drone Component Category</h2>
    <div>
        <div class="category-card" onclick="navigateToCategory('Propeller')">
            <img src="images/propeller.jpeg" class="category-img" />
            <div>Propellers</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Motor')">
            <img src="images/motor.jpeg" class="category-img" />
            <div>Motors</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Flight Controller')">
            <img src="images/controller.jpeg" class="category-img" />
            <div>Flight Controllers</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Battery')">
            <img src="images/battery.jpeg" class="category-img" />
            <div>Batteries</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Frame')">
            <img src="images/frame.jpeg" class="category-img" />
            <div>Frames</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('GPS')">
            <img src="images/gps.jpeg" class="category-img" />
            <div>GPS Module</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('FPVFrame')">
            <img src="images/fpvframe.jpeg" class="category-img" />
            <div>FPV Frame</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('FPVCamera')">
            <img src="images/fpvcamera.jpeg" class="category-img" />
            <div>FPV Camera</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('ESC')">
            <img src="images/esc.jpeg" class="category-img" />
            <div>ESC</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Transmitter')">
            <img src="images/transmitter.jpeg" class="category-img" />
            <div>Transmitter & Receiver</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Sensor')">
            <img src="images/sensor.jpeg" class="category-img" />
            <div>Sensors</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Tool')">
            <img src="images/tool.jpeg" class="category-img" />
            <div>Tools</div>
        </div>

        <div class="category-card" onclick="navigateToCategory('Others')">
            <img src="images/others.jpeg" class="category-img" />
            <div>Other Components</div>
        </div>
    </div>

    <script type="text/javascript">
        function navigateToCategory(category) {
            window.location.href = 'EditInventory.aspx?category=' + encodeURIComponent(category);
        }
    </script>
</asp:Content>
