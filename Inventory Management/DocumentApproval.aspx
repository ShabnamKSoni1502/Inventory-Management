<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/IMaster.Master" CodeBehind="DocumentApproval.aspx.vb" Inherits="Inventory_Management.WebForm21" %>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true" />

    <!-- Add Bootstrap and jQuery references if not already in master page -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>

    <style>
        body {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f0f2f5;
        }

        .container {
            max-width: 1000px;
            margin: 40px auto;
            padding: 30px;
            background-color: #fff;
            border-radius: 10px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }

        h2 {
            text-align: center;
            color: #222;
            margin-bottom: 30px;
            font-size: 28px;
        }

        .back-button {
            display: inline-block;
            margin-bottom: 20px;
            padding: 10px 20px;
            background-color: #6c757d;
            color: #fff;
            text-decoration: none;
            border-radius: 5px;
            font-weight: 500;
        }

        .back-button:hover {
            background-color: #5a6268;
        }

        .gridview-container {
            margin-top: 20px;
        }

        .aspNet-GridView {
            width: 100%;
            border-collapse: collapse;
        }

        .aspNet-GridView th {
            background-color: #343a40;
            color: white;
            padding: 10px;
            text-align: left;
        }

        .aspNet-GridView td {
            padding: 10px;
            border-bottom: 1px solid #dee2e6;
        }

        .action-buttons {
            display: flex;
            gap: 10px;
        }

        .approve-button {
            padding: 6px 14px;
            border: none;
            border-radius: 5px;
            background-color: lightcoral;
            color: white;
        }

        .approve-button:hover {
            background-color: coral;
        }

        .reject-button {
            padding: 6px 14px;
            border: none;
            border-radius: 5px;
            background-color: lightgreen;
            color: white;
        }

        .reject-button:hover {
            background-color: limegreen;
        }

        .card-header h4 {
            margin: 0;
        }

        .gridview-container {
            overflow-x: auto;
        }
        
        /* Add modal styles */
        .modal-backdrop {
            background-color: rgba(0,0,0,0.5);
        }
        
        .btn-reject {
            background-color: #dc3545;
            color: white;
        }
        
        .btn-reject:hover {
            background-color: #c82333;
        }
    </style>

    <div class="container">
        <h2>Document Approval Dashboard</h2>

        <a href="MasterUser.aspx" class="back-button">Back to Dashboard</a>

        <div class="gridview-container">
            <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="False" CssClass="aspNet-GridView" OnRowCommand="gvDocuments_RowCommand">
                <Columns>
                    <asp:BoundField DataField="DocumentID" HeaderText="Document ID" />
                    <asp:BoundField DataField="FileName" HeaderText="File Name" />
                    <asp:HyperLinkField DataNavigateUrlFields="FilePath" DataTextField="FilePath" HeaderText="Download Link" Target="_blank" />
                    <asp:BoundField DataField="UploadDate" HeaderText="Uploaded Date" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <div class="d-flex justify-content-center gap-2">
                                <asp:Button ID="btnApprove" runat="server" Text="Approve" CommandName="Approve" CommandArgument='<%# Eval("DocumentID") %>' CssClass="approve-button btn-sm" Visible='<%# Not Convert.ToBoolean(Eval("IsApproved")) %>' />
                                <asp:Button ID="btnReject" runat="server" Text="Reject" CommandName="Reject" CommandArgument='<%# Eval("DocumentID") %>' CssClass="reject-button btn-sm" Visible='<%# Not Convert.ToBoolean(Eval("IsApproved")) %>' />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- Rejection Reason Modal -->
    <div class="modal fade" id="rejectionModal" tabindex="-1" aria-labelledby="rejectionModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content rounded-3 shadow">
                <div class="modal-header bg-danger text-white">
                    <h5 class="modal-title" id="rejectionModalLabel">Rejection Reason</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <asp:TextBox ID="txtRejectionReason" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Enter reason for rejection" Rows="4" />
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnConfirmReject" runat="server" Text="Confirm Reject" CssClass="btn btn-reject rounded-pill" OnClick="btnConfirmReject_Click" />
                    <button type="button" class="btn btn-secondary rounded-pill" data-bs-dismiss="modal">Cancel</button>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hfRejectDocID" runat="server" ClientIDMode="Static" />

    <script type="text/javascript">
        function openRejectionModal() {
            var myModal = new bootstrap.Modal(document.getElementById('rejectionModal'));
            myModal.show();
        }

        // Clear the rejection reason when the modal is closed
        $(document).ready(function() {
            $('#rejectionModal').on('hidden.bs.modal', function () {
                $('#<%= txtRejectionReason.ClientID %>').val('');
            });
        });
    </script>
</asp:Content>