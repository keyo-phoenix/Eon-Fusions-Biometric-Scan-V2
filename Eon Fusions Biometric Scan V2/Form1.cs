using System;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using System.IO; 

namespace Eon_Fusions_Biometric_Scan_V2
{
    public partial class EonFusionsForm : Form
    {
        public EonFusionsForm()
        {
            InitializeComponent();

            // Hook buttons
            buttonFetch.Click += buttonFetch_Click;
            buttonScan.Click += buttonScan_Click;
            buttonSaveEntry.Click += buttonSaveEntry_Click;
        }

        private void EonFusionsForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "Ready";
        }

        // =========================
        // FETCH USER FROM API
        // =========================
        private async void buttonFetch_Click(object sender, EventArgs e)
        {
            try
            {
                string userId = txtUserId.Text.Trim();

                if (string.IsNullOrEmpty(userId))
                {
                    lblStatus.Text = "Enter User ID";
                    return;
                }

                lblStatus.Text = "Fetching...";

                using (HttpClient client = new HttpClient())
                {
                    // ✅ LOAD URL FROM config.json
                    string configText = File.ReadAllText("config.json");
                    JObject config = JObject.Parse(configText);
                    string baseUrl = config["apiUrl"].ToString();

                    string url = $"{baseUrl}{userId}";

                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        lblStatus.Text = "User not found";
                        return;
                    }

                    var apiResponse = await response.Content.ReadAsStringAsync();

                    // IMPORTANT: Your Lambda wraps response inside "body"
                    var outer = JObject.Parse(apiResponse);

                    // Handle both cases (with or without "body")
                    JObject inner;

                    if (outer["body"] != null)
                    {
                        inner = JObject.Parse(outer["body"].ToString());
                    }
                    else
                    {
                        inner = outer;
                    }

                    // Populate UI
                    txtFirstName.Text = inner["firstName"]?.ToString();
                    txtLastName.Text = inner["lastName"]?.ToString();
                    txtPhone.Text = inner["phone"]?.ToString();
                    txtEmail.Text = inner["email"]?.ToString();
                    txtAddress.Text = inner["address"]?.ToString();

                    txtSex.Text = inner["sex"]?.ToString();
                    txtDOB.Text = inner["dateOfBirth"]?.ToString();
                    txtLGA.Text = inner["lga"]?.ToString();

                    txtFingerprint.Text = inner["fingerprintTemplate"]?.ToString();

                    lblStatus.Text = "User Loaded";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
            }
        }

        // =========================
        // SCAN (PLACEHOLDER FOR NOW)
        // =========================
        private void buttonScan_Click(object sender, EventArgs e)
        {
            // Fake scan for now
            txtFingerprint.Text = "SCANNED_TEMPLATE_" + DateTime.Now.Ticks;

            lblStatus.Text = "Fingerprint scanned";
        }

        // =========================
        // SAVE ENTRY (COMING NEXT)
        // =========================
        private void buttonSaveEntry_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFingerprint.Text))
            {
                lblStatus.Text = "No fingerprint to save";
                return;
            }

            // We’ll connect this to API next
            lblStatus.Text = "Ready to save (next step)";
        }

        // =========================
        // UNUSED EVENTS (SAFE TO KEEP)
        // =========================
        private void label6_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void txtDOB_TextChanged(object sender, EventArgs e) { }
        private void txtLGA_TextChanged(object sender, EventArgs e) { }
    }
}