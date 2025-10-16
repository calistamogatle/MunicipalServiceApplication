using System;
using System.Windows.Forms;             
using MunicipalServiceApplication;

namespace MunicipalServiceApplication
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            ReportIssuesForm reportForm = new ReportIssuesForm();
            reportForm.FormClosed += (s, args) => this.Show(); 
            this.Hide();
            reportForm.Show();
        }


        private void btnEvents_Click(object sender, EventArgs e)
        {
            EventsForm eventsForm = new EventsForm();
            eventsForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            eventsForm.Show();
        }


        private void btnServiceStatus_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature will be available in Part 3.");
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }
    }
}
