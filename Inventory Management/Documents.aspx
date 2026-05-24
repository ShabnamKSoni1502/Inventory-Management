<%@ Page Title="Documents" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="Documents.aspx.vb" Inherits="Inventory_Management.WebForm18" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent1" runat="server">
    <style>
        /* Existing CSS styling remains unchanged */
        .doc-section {
            padding: 20px;
            border: 1px solid #ccc;
            border-radius: 10px;
            background-color: #f9f9f9;
            margin-bottom: 30px;
        }

        .doc-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .doc-table th, .doc-table td {
            padding: 10px;
            border: 1px solid #ccc;
            text-align: center;
        }

        .doc-table th {
            background-color: #343a40;
            color: white;
        }

        .btn {
            padding: 6px 12px;
            margin: 2px;
            border: none;
            border-radius: 5px;
            color: white;
            cursor: pointer;
        }

        .btn-upload { background-color: #28a745; }
        .btn-view { background-color: #17a2b8; }
        .btn-delete, .btn-reject { background-color: #dc3545; }

       #rejectionReasonModal {
    display: none;
    position: fixed;
    z-index: 1050;
    left: 0;
    top: 0;
    width: 100%;
    height: 100%;
    overflow: auto;
    background-color: rgba(0, 0, 0, 0.5);
}

.modal-content {
    background-color: #fff;
    margin: 10% auto;
    padding: 30px 40px;
    border-radius: 10px;
    width: 450px;
    box-shadow: 0 5px 15px rgba(0, 0, 0, 0.3);
    position: relative;
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}

.modal-content h3 {
    font-size: 20px;
    margin-bottom: 20px;
    color: #333;
}

.modal-content .form-control {
    width: 100%;
    padding: 10px;
    font-size: 14px;
    border-radius: 6px;
    border: 1px solid #ccc;
    resize: none;
    margin-bottom: 20px;
}

.modal-content .btn-danger {
    background-color: #dc3545;
    border: none;
    padding: 8px 16px;
    border-radius: 5px;
    color: #fff;
    cursor: pointer;
    font-weight: bold;
}

.modal-content .btn-danger:hover {
    background-color: #c82333;
}

.close {
    position: absolute;
    right: 15px;
    top: 10px;
    font-size: 28px;
    font-weight: bold;
    color: #aaa;
    cursor: pointer;
}

.close:hover {
    color: #000;
}

    </style>

    <!-- Hidden field to store RequestID -->
    <asp:HiddenField ID="hdnRequestIDToReject" runat="server" />

    <div class="doc-section">
        <h2>Upload Document</h2>
        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
        <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass="btn btn-upload" OnClick="btnUpload_Click" />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
    </div>

   <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="False" CssClass="doc-table"
OnRowCommand="gvDocuments_RowCommand" DataKeyNames="DocumentID">
<Columns>
<asp:BoundField HeaderText="Document ID" DataField="DocumentID" />
<asp:BoundField HeaderText="File Name" DataField="FileName" />
<asp:BoundField HeaderText="Uploaded Date" DataField="UploadDate" DataFormatString="{0:dd-MM-yyyy}" />
<asp:TemplateField HeaderText="Approval Status">
<ItemTemplate>
<asp:Label ID="lblApprovalStatus" runat="server" />
</ItemTemplate>
</asp:TemplateField>

<asp:BoundField HeaderText="Reason" DataField="RejectionReason" />
<asp:TemplateField HeaderText="Actions">
<ItemTemplate>
<asp:LinkButton ID="lnkView" runat="server" CommandName="ViewDoc" CommandArgument='<%# Eval("FilePath") %>' CssClass="btn btn-view">View</asp:LinkButton>
<asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteDoc" CommandArgument='<%# Eval("DocumentID") %>' CssClass="btn btn-delete">Delete</asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>

    <hr />
    <div class="doc-section">
        <h2>Requested Items</h2>
        <asp:GridView ID="gvRequests" runat="server" AutoGenerateColumns="False" DataKeyNames="RequestID"
            OnRowCommand="gvRequests_RowCommand" OnRowDataBound="gvRequests_RowDataBound"
            CssClass="doc-table">
            <Columns>
                <asp:BoundField HeaderText="Request ID" DataField="RequestID" />
                <asp:BoundField HeaderText="Customer ID" DataField="CustomerID" />
                <asp:BoundField HeaderText="Customer Name" DataField="CustomerName" />
                <asp:BoundField HeaderText="Location" DataField="Location" />
                <asp:BoundField HeaderText="Item ID" DataField="ItemID" />
                <asp:BoundField HeaderText="Item Name" DataField="ItemName" />
                <asp:BoundField HeaderText="Category" DataField="Category" />
                <asp:BoundField HeaderText="Priority" DataField="Priority" />
                <asp:BoundField HeaderText="Purpose" DataField="Purpose" />
                <asp:BoundField HeaderText="Quantity" DataField="Quantity" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkAccept" runat="server" CommandName="AcceptRequest" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-view">Accept</asp:LinkButton>
                        <asp:LinkButton ID="lnkReject" runat="server" CssClass="btn btn-reject" Text="Reject" OnClientClick="return false;" />
                        <asp:HiddenField ID="hfRequestID" runat="server" Value='<%# Eval("RequestID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Modal for Rejection Reason -->
    <div id="rejectionReasonModal">
        <div class="modal-content">
            <span class="close" onclick="closeRejectionModal()">&times;</span>
            <h3>Enter Rejection Reason</h3>
            <asp:TextBox ID="txtRejectionReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
            <asp:Button ID="btnSubmitRejection" runat="server" Text="Submit" CssClass="btn btn-danger" OnClick="btnSubmitRejection_Click" />
        </div>
    </div>

   <script type="text/javascript">
       function showRejectionModal(requestID) {
           // Set value to ASP.NET hidden field
           document.getElementById('<%= hdnRequestIDToReject.ClientID %>').value = requestID;
           document.getElementById('rejectionReasonModal').style.display = 'block';
       }

       function closeRejectionModal() {
           document.getElementById('rejectionReasonModal').style.display = 'none';
       }
   </script>

</asp:Content>
