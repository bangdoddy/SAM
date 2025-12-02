using System;
using System.Web.UI;
using System.Text;
using TACT.WEB.OutlookSync;
using System.Data;
using DefaultClass;

namespace TACT.WEB.OutlookSync
{
    public partial class TestOutlookSync : System.Web.UI.Page
    {
        Global gb = new Global();
        Global ge = new Global();
        OutlookSyncLibrary outlookSync;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InitializeTests();
            }
        }

        private void InitializeTests()
        {
            try
            {
                outlookSync = new OutlookSyncLibrary();
                lblLibraryStatus.Text = "✓ Library Loaded Successfully";
                lblLibraryStatus.CssClass = "success";
            }
            catch (Exception ex)
            {
                lblLibraryStatus.Text = "✗ Library Load Failed: " + ex.Message;
                lblLibraryStatus.CssClass = "error";
            }
        }

        protected void btnTestLibrary_Click(object sender, EventArgs e)
        {
            StringBuilder results = new StringBuilder();
            results.AppendLine("<h4>Library Test Results:</h4>");

            try
            {
                // Test library instantiation
                var testSync = new OutlookSyncLibrary();
                results.AppendLine("<p class='success'>✓ OutlookSyncLibrary instantiated successfully</p>");

                // Test method availability
                var methods = typeof(OutlookSyncLibrary).GetMethods();
                results.AppendLine("<p class='info'>Available methods: " + methods.Length + "</p>");

                results.AppendLine("<p class='success'>✓ Library test completed successfully</p>");
            }
            catch (Exception ex)
            {
                results.AppendLine("<p class='error'>✗ Library test failed: " + ex.Message + "</p>");
            }

            lblTestResults.Text = results.ToString();
        }

        protected void btnTestDatabase_Click(object sender, EventArgs e)
        {
            StringBuilder results = new StringBuilder();
            results.AppendLine("<h4>Database Test Results:</h4>");

            try
            {
                // Test database connection by executing a simple query
                DefaultClass.Global.SqlHelper[] testParams = new DefaultClass.Global.SqlHelper[1];
                testParams[0] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
                
                try
                {
                    ge.ListDataset = gb.GetDataJustOutPut("SELECT 1 as TestConnection", testParams, "constrmf");
                    results.AppendLine("<p class='success'>✓ Database connection successful</p>");
                }
                catch (Exception ex)
                {
                    results.AppendLine("<p class='error'>✗ Database connection failed: " + ex.Message + "</p>");
                }

                // Test stored procedures existence
                string[] procedures = { "sp_OutlookSync_Settings", "sp_OutlookSync_Status", "sp_OutlookSync_Log" };

                foreach (string proc in procedures)
                {
                    try
                    {
                        DefaultClass.Global.SqlHelper[] procParams = new DefaultClass.Global.SqlHelper[1];
                        procParams[0] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
                        
                        var checkQuery = "SELECT COUNT(*) as ProcCount FROM sys.procedures WHERE name = '" + proc + "'";
                        ge.ListDataset = gb.GetDataJustOutPut(checkQuery, procParams, "constrmf");
                        
                        if (ge.ListDataset.Tables[0].Rows.Count > 0)
                        {
                            var count = Convert.ToInt32(ge.ListDataset.Tables[0].Rows[0]["ProcCount"]);
                            if (count > 0)
                            {
                                results.AppendLine("<p class='success'>✓ Stored procedure '" + proc + "' exists</p>");
                            }
                            else
                            {
                                results.AppendLine("<p class='error'>✗ Stored procedure '" + proc + "' not found</p>");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        results.AppendLine("<p class='error'>✗ Error checking '" + proc + "': " + ex.Message + "</p>");
                    }
                }

                // Test tables existence
                string[] tables = { "OutlookSyncSettings", "OutlookSyncStatus", "OutlookSyncLog" };

                foreach (string table in tables)
                {
                    try
                    {
                        DefaultClass.Global.SqlHelper[] tableParams = new DefaultClass.Global.SqlHelper[1];
                        tableParams[0] = gb.CreateSPParameter("@ErrMsg", ParameterDirection.Output, SqlDbType.VarChar, 5000, ParameterDirection.Output, typeof(String));
                        
                        var checkQuery = "SELECT COUNT(*) as TableCount FROM sys.tables WHERE name = '" + table + "'";
                        ge.ListDataset = gb.GetDataJustOutPut(checkQuery, tableParams, "constrmf");
                        
                        if (ge.ListDataset.Tables[0].Rows.Count > 0)
                        {
                            var count = Convert.ToInt32(ge.ListDataset.Tables[0].Rows[0]["TableCount"]);
                            if (count > 0)
                            {
                                results.AppendLine("<p class='success'>✓ Table '" + table + "' exists</p>");
                            }
                            else
                            {
                                results.AppendLine("<p class='error'>✗ Table '" + table + "' not found</p>");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        results.AppendLine("<p class='error'>✗ Error checking table '" + table + "': " + ex.Message + "</p>");
                    }
                }

                lblDatabaseStatus.Text = "✓ Database Tests Completed";
                lblDatabaseStatus.CssClass = "success";
            }
            catch (Exception ex)
            {
                results.AppendLine("<p class='error'>✗ Database test failed: " + ex.Message + "</p>");
                lblDatabaseStatus.Text = "✗ Database Test Failed";
                lblDatabaseStatus.CssClass = "error";
            }

            lblTestResults.Text = results.ToString();
        }

        protected void btnTestSettings_Click(object sender, EventArgs e)
        {
            StringBuilder results = new StringBuilder();
            results.AppendLine("<h4>Settings Test Results:</h4>");

            try
            {
                var testSync = new OutlookSyncLibrary();
                // Test settings retrieval
                var settings = testSync.GetSyncSettings();

                if (settings != null)
                {
                    results.AppendLine("<p class='success'>✓ Settings retrieved successfully</p>");
                    results.AppendLine("<p class='info'>Real-time sync: " + (settings.IsRealTimeSync ? "Enabled" : "Disabled") + "</p>");
                    results.AppendLine("<p class='info'>Client ID configured: " + (!string.IsNullOrEmpty(settings.ClientId) ? "Yes" : "No") + "</p>");
                    results.AppendLine("<p class='info'>Tenant ID configured: " + (!string.IsNullOrEmpty(settings.TenantId) ? "Yes" : "No") + "</p>");
                    results.AppendLine("<p class='info'>Client Secret configured: " + (!string.IsNullOrEmpty(settings.ClientSecret) ? "Yes" : "No") + "</p>");

                    if (settings.LastSyncDate != DateTime.MinValue)
                    {
                        results.AppendLine("<p class='info'>Last sync: " + settings.LastSyncDate.ToString("yyyy-MM-dd HH:mm:ss") + "</p>");
                    }
                    else
                    {
                        results.AppendLine("<p class='info'>Last sync: Never</p>");
                    }
                }
                else
                {
                    results.AppendLine("<p class='error'>✗ No settings found (this is normal for first-time setup)</p>");
                }

                // Test sync status retrieval
                var syncStatus = testSync.GetAppointmentsSyncStatus("test@example.com");
                results.AppendLine("<p class='success'>✓ Sync status method accessible</p>");

                lblSettingsStatus.Text = "✓ Settings Tests Completed";
                lblSettingsStatus.CssClass = "success";
            }
            catch (Exception ex)
            {
                results.AppendLine("<p class='error'>✗ Settings test failed: " + ex.Message + "</p>");
                lblSettingsStatus.Text = "✗ Settings Test Failed";
                lblSettingsStatus.CssClass = "error";
            }

            lblTestResults.Text = results.ToString();
        }

        protected override void OnUnload(EventArgs e)
        {
            outlookSync?.Dispose();
            base.OnUnload(e);
        }
    }
}