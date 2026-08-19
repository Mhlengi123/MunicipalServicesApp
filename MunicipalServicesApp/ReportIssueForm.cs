using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Allows a citizen to report a municipal issue: location, category,
    /// description, and an optional file attachment. On submission the
    /// issue is stored in-memory and the user is rewarded with community
    /// points (the chosen gamification engagement feature).
    /// </summary>
    public partial class ReportIssueForm : Form
    {
        /// <summary>
        /// In-memory store of every issue reported during this session.
        /// A List&lt;Issue&gt; satisfies the brief's requirement to use an
        /// appropriate collection; no database is required for this part.
        /// </summary>
        private readonly List<Issue> reportedIssues = new List<Issue>();

        /// <summary>Full path of the currently attached file, if any.</summary>
        private string selectedAttachmentPath = string.Empty;

        /// <summary>
        /// Running total of community points awarded to the user in this
        /// session. This is the core of the gamification engagement
        /// feature (Engagement Feature Option C from the brief).
        /// </summary>
        private int communityPoints = 0;

        // Points awarded per successful submission, and encouraging
        // messages that rotate so the feedback does not feel repetitive.
        private const int PointsPerReport = 10;
        private static readonly string[] EncouragingMessages =
        {
            "Thank you for helping improve our community!",
            "Your voice matters - every report counts!",
            "Nice work! Small reports lead to big change.",
            "You're making your neighbourhood better, one report at a time.",
            "Great job! The municipality has been notified."
        };
        private readonly Random random = new Random();

        public ReportIssueForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Opens a file dialog restricted to common image and document
        /// formats and stores the chosen path for inclusion in the report.
        /// </summary>
        private void btnAttach_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Attach a photo or document";
                dialog.Filter = "Supported files (*.jpg;*.jpeg;*.png;*.pdf;*.docx)|*.jpg;*.jpeg;*.png;*.pdf;*.docx|All files (*.*)|*.*";
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // Basic size guard - reject files above 10 MB so the
                    // in-memory session store does not grow unreasonably.
                    const long maxSizeBytes = 10 * 1024 * 1024;
                    var info = new System.IO.FileInfo(dialog.FileName);
                    if (info.Length > maxSizeBytes)
                    {
                        MessageBox.Show(
                            "That file is larger than 10 MB. Please choose a smaller file.",
                            "File Too Large",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    selectedAttachmentPath = dialog.FileName;
                    lblAttachedFile.Text = System.IO.Path.GetFileName(selectedAttachmentPath);
                    lblStatus.Text = "Status: File attached - " + lblAttachedFile.Text;
                }
            }
        }

        /// <summary>
        /// Validates the form, stores the new Issue, shows a confirmation
        /// message with the generated reference number, awards community
        /// points, and resets the form for the next report.
        /// </summary>
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // --- Validation -------------------------------------------------
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show(
                    "Please enter the location of the issue before submitting.",
                    "Location Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtLocation.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a category for the issue before submitting.",
                    "Category Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cmbCategory.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
            {
                MessageBox.Show(
                    "Please provide a detailed description of the issue before submitting.",
                    "Description Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                rtbDescription.Focus();
                return;
            }

            // --- Simulated submission progress ------------------------------
            progressSubmit.Visible = true;
            progressSubmit.Value = 0;
            lblStatus.Text = "Status: Submitting report...";
            btnSubmit.Enabled = false;
            Application.DoEvents();

            for (int progress = 0; progress <= 100; progress += 20)
            {
                progressSubmit.Value = progress;
                System.Threading.Thread.Sleep(60);
                Application.DoEvents();
            }

            // --- Store the report --------------------------------------------
            var newIssue = new Issue(
                txtLocation.Text.Trim(),
                cmbCategory.SelectedItem.ToString(),
                rtbDescription.Text.Trim(),
                selectedAttachmentPath);

            reportedIssues.Add(newIssue);

            // --- Gamified engagement feature ----------------------------------
            communityPoints += PointsPerReport;
            string encouragement = EncouragingMessages[random.Next(EncouragingMessages.Length)];
            lblEngagement.Text = string.Format(
                "+{0} community points earned! Total: {1} points. {2}",
                PointsPerReport, communityPoints, encouragement);

            // --- User feedback --------------------------------------------------
            MessageBox.Show(
                string.Format(
                    "Your report has been submitted successfully.\n\nReference Number: #{0}\nCategory: {1}\nStatus: {2}\n\nYou've earned {3} community points (Total: {4}).",
                    newIssue.Id, newIssue.Category, newIssue.Status, PointsPerReport, communityPoints),
                "Report Submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            lblStatus.Text = string.Format("Status: Report #{0} submitted successfully.", newIssue.Id);
            btnSubmit.Enabled = true;
            progressSubmit.Visible = false;

            ClearFormFields();
        }

        /// <summary>Resets all input fields without affecting stored reports or earned points.</summary>
        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearFormFields();
            lblStatus.Text = "Status: Form cleared. Ready for a new report.";
        }

        private void ClearFormFields()
        {
            txtLocation.Clear();
            cmbCategory.SelectedIndex = -1;
            rtbDescription.Clear();
            selectedAttachmentPath = string.Empty;
            lblAttachedFile.Text = "No file attached";
            txtLocation.Focus();
        }

        /// <summary>Closes this form and returns control to the main menu.</summary>
        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
