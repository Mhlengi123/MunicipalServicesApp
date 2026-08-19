using System;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// The application's landing screen. Presents the three municipal
    /// services as buttons; only "Report Issues" is functional in this
    /// part of the Portfolio of Evidence, as required by the brief -
    /// the other two are intentionally disabled placeholders for later parts.
    /// </summary>
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Opens the Report Issues form as a modal dialog. Using ShowDialog
        /// (rather than Hide/Show) keeps the main menu's state simple and
        /// guarantees the user always returns here in a predictable way.
        /// </summary>
        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            using (var reportForm = new ReportIssueForm())
            {
                reportForm.ShowDialog();
            }
        }
    }
}
