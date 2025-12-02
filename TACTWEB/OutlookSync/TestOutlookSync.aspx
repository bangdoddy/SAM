<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestOutlookSync.aspx.cs" Inherits="TACT.WEB.OutlookSync.TestOutlookSync" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Outlook Sync Test</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 800px; margin: 0 auto; }
        .test-section { margin: 20px 0; padding: 15px; border: 1px solid #ddd; border-radius: 5px; }
        .success { background-color: #d4edda; border-color: #c3e6cb; color: #155724; }
        .error { background-color: #f8d7da; border-color: #f5c6cb; color: #721c24; }
        .info { background-color: #d1ecf1; border-color: #bee5eb; color: #0c5460; }
        .btn { padding: 10px 15px; margin: 5px; border: none; border-radius: 3px; cursor: pointer; }
        .btn-primary { background-color: #007bff; color: white; }
        .btn-success { background-color: #28a745; color: white; }
        .btn-warning { background-color: #ffc107; color: black; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Outlook Sync Integration Test</h1>
            
            <div class="test-section info">
                <h3>Integration Status</h3>
                <p><strong>Library Status:</strong> <asp:Label ID="lblLibraryStatus" runat="server" Text="Not Tested"></asp:Label></p>
                <p><strong>Database Status:</strong> <asp:Label ID="lblDatabaseStatus" runat="server" Text="Not Tested"></asp:Label></p>
                <p><strong>Settings Status:</strong> <asp:Label ID="lblSettingsStatus" runat="server" Text="Not Tested"></asp:Label></p>
            </div>

            <div class="test-section">
                <h3>Test Actions</h3>
                <asp:Button ID="btnTestLibrary" runat="server" Text="Test Library" CssClass="btn btn-primary" OnClick="btnTestLibrary_Click" />
                <asp:Button ID="btnTestDatabase" runat="server" Text="Test Database" CssClass="btn btn-primary" OnClick="btnTestDatabase_Click" />
                <asp:Button ID="btnTestSettings" runat="server" Text="Test Settings" CssClass="btn btn-primary" OnClick="btnTestSettings_Click" />
            </div>

            <div class="test-section">
                <h3>Quick Links</h3>
                <a href="../OutlookSyncSettings.aspx" class="btn btn-success">Go to Outlook Sync Settings</a>
                <a href="../Appointment/Calendar.aspx" class="btn btn-warning">Go to Calendar</a>
                <a href="../Appointment/Appointment.aspx" class="btn btn-warning">Go to Appointments</a>
            </div>

            <div class="test-section">
                <h3>Test Results</h3>
                <asp:Label ID="lblTestResults" runat="server" Text="No tests run yet."></asp:Label>
            </div>

            <div class="test-section info">
                <h3>Setup Instructions</h3>
                <ol>
                    <li>Execute the SQL script: <code>OutlookSyncStoredProcedures.sql</code></li>
                    <li>Install NuGet packages (Microsoft.Graph, Microsoft.Graph.Auth, Microsoft.Graph.Core)</li>
                    <li>Register an Azure AD application</li>
                    <li>Configure API permissions in Azure AD</li>
                    <li>Enter credentials in Outlook Sync Settings page</li>
                </ol>
                <p><strong>Documentation:</strong> See <code>OutlookSync_README.md</code> for detailed setup instructions.</p>
            </div>
        </div>
    </form>
</body>
</html>