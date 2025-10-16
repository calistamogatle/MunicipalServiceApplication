using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MunicipalServiceApplication;

namespace MunicipalServiceApplication
{
    public partial class ReportIssuesForm : Form
    {
        // Data structure to store issues
        private static List<Issue> reportedIssues = new List<Issue>();
        private string attachedFilePath = "";

        public ReportIssuesForm()
        {
            InitializeComponent();

            // Populate categories
            cmbCategory.Items.Add("Sanitation");
            cmbCategory.Items.Add("Roads");
            cmbCategory.Items.Add("Utilities");
            cmbCategory.Items.Add("Water & Electricity");
            cmbCategory.Items.Add("Other");

            lblEngagement.Text = "Your feedback helps improve our community!";
        }

        private void btnAttachFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Attach File";
            ofd.Filter = "All Files|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                attachedFilePath = ofd.FileName;
                lblFileAttached.Text = "Attached: " + ofd.SafeFileName;
            }
        }


        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text) ||
                cmbCategory.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(rtbDescription.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Error");
                return;
            }

            // Save issue
            Issue newIssue = new Issue
            {
                Location = txtLocation.Text,
                Category = cmbCategory.SelectedItem.ToString(),
                Description = rtbDescription.Text,
                FilePath = attachedFilePath
            };

            reportedIssues.Add(newIssue);

            MessageBox.Show("Issue reported successfully! Thank you for helping improve your municipality.", "Success");

            // Engagement feedback
            lblEngagement.Text = "Great job! Every report makes a difference 🎉";

            // Clear fields
            txtLocation.Clear();
            cmbCategory.SelectedIndex = -1;
            rtbDescription.Clear();
            lblFileAttached.Text = "No file attached";
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // closes report form and re-shows main menu
        }


        private void ReportIssuesForm_Load(object sender, EventArgs e)
        {

        }
    }

    // Model for issues
    public class Issue
    {
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
    }
}
