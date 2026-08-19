namespace MunicipalServicesApp
{
    partial class ReportIssueForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();
            this.lblAttachment = new System.Windows.Forms.Label();
            this.pnlAttachment = new System.Windows.Forms.Panel();
            this.btnAttach = new System.Windows.Forms.Button();
            this.lblAttachedFile = new System.Windows.Forms.Label();
            this.lblEngagementHeader = new System.Windows.Forms.Label();
            this.lblEngagement = new System.Windows.Forms.Label();
            this.progressSubmit = new System.Windows.Forms.ProgressBar();
            this.pnlActionButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnClearForm = new System.Windows.Forms.Button();
            this.btnBackToMenu = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.pnlAttachment.SuspendLayout();
            this.pnlActionButtons.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.pnlHeader.Controls.Add(this.lblFormSubtitle);
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(760, 70);
            this.pnlHeader.TabIndex = 0;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Location = new System.Drawing.Point(20, 10);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(220, 28);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Report an Issue";
            //
            // lblFormSubtitle
            //
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFormSubtitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblFormSubtitle.Location = new System.Drawing.Point(22, 42);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(320, 17);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "Tell us what\'s wrong and where - we\'ll take it from there.";
            //
            // tlpForm
            //
            this.tlpForm.ColumnCount = 2;
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpForm.Controls.Add(this.lblLocation, 0, 0);
            this.tlpForm.Controls.Add(this.txtLocation, 1, 0);
            this.tlpForm.Controls.Add(this.lblCategory, 0, 1);
            this.tlpForm.Controls.Add(this.cmbCategory, 1, 1);
            this.tlpForm.Controls.Add(this.lblDescription, 0, 2);
            this.tlpForm.Controls.Add(this.rtbDescription, 1, 2);
            this.tlpForm.Controls.Add(this.lblAttachment, 0, 3);
            this.tlpForm.Controls.Add(this.pnlAttachment, 1, 3);
            this.tlpForm.Controls.Add(this.lblEngagementHeader, 0, 4);
            this.tlpForm.Controls.Add(this.lblEngagement, 1, 4);
            this.tlpForm.Controls.Add(this.progressSubmit, 1, 5);
            this.tlpForm.Controls.Add(this.pnlActionButtons, 1, 6);
            this.tlpForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpForm.Location = new System.Drawing.Point(0, 70);
            this.tlpForm.Name = "tlpForm";
            this.tlpForm.Padding = new System.Windows.Forms.Padding(20);
            this.tlpForm.RowCount = 7;
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpForm.Size = new System.Drawing.Size(760, 550);
            this.tlpForm.TabIndex = 1;
            //
            // lblLocation
            //
            this.lblLocation.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLocation.Location = new System.Drawing.Point(23, 21);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(120, 19);
            this.lblLocation.TabIndex = 0;
            this.lblLocation.Text = "Location of Issue";
            //
            // txtLocation
            //
            this.txtLocation.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtLocation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLocation.Location = new System.Drawing.Point(193, 13);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(544, 25);
            this.txtLocation.TabIndex = 1;
            //
            // lblCategory
            //
            this.lblCategory.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(23, 66);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(150, 19);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Category";
            //
            // cmbCategory
            //
            this.cmbCategory.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "Roads and Potholes",
            "Sanitation and Waste",
            "Water and Utilities",
            "Electricity and Street Lighting",
            "Parks and Recreation",
            "Public Safety",
            "Other"});
            this.cmbCategory.Location = new System.Drawing.Point(193, 58);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(544, 27);
            this.cmbCategory.TabIndex = 3;
            //
            // lblDescription
            //
            this.lblDescription.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescription.Location = new System.Drawing.Point(23, 111);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(150, 19);
            this.lblDescription.TabIndex = 4;
            this.lblDescription.Text = "Detailed Description";
            //
            // rtbDescription
            //
            this.rtbDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.rtbDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rtbDescription.Location = new System.Drawing.Point(193, 103);
            this.rtbDescription.Name = "rtbDescription";
            this.rtbDescription.Size = new System.Drawing.Size(544, 164);
            this.rtbDescription.TabIndex = 5;
            this.rtbDescription.Text = "";
            //
            // lblAttachment
            //
            this.lblAttachment.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAttachment.AutoSize = true;
            this.lblAttachment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAttachment.Location = new System.Drawing.Point(23, 281);
            this.lblAttachment.Name = "lblAttachment";
            this.lblAttachment.Size = new System.Drawing.Size(150, 19);
            this.lblAttachment.TabIndex = 6;
            this.lblAttachment.Text = "Media Attachment";
            //
            // pnlAttachment
            //
            this.pnlAttachment.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlAttachment.Controls.Add(this.lblAttachedFile);
            this.pnlAttachment.Controls.Add(this.btnAttach);
            this.pnlAttachment.Location = new System.Drawing.Point(193, 273);
            this.pnlAttachment.Name = "pnlAttachment";
            this.pnlAttachment.Size = new System.Drawing.Size(544, 35);
            this.pnlAttachment.TabIndex = 7;
            //
            // btnAttach
            //
            this.btnAttach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.btnAttach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttach.FlatAppearance.BorderSize = 0;
            this.btnAttach.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnAttach.ForeColor = System.Drawing.Color.White;
            this.btnAttach.Location = new System.Drawing.Point(0, 0);
            this.btnAttach.Name = "btnAttach";
            this.btnAttach.Size = new System.Drawing.Size(140, 32);
            this.btnAttach.TabIndex = 0;
            this.btnAttach.Text = "Attach File";
            this.btnAttach.UseVisualStyleBackColor = false;
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);
            //
            // lblAttachedFile
            //
            this.lblAttachedFile.AutoEllipsis = true;
            this.lblAttachedFile.ForeColor = System.Drawing.Color.DimGray;
            this.lblAttachedFile.Location = new System.Drawing.Point(150, 8);
            this.lblAttachedFile.Name = "lblAttachedFile";
            this.lblAttachedFile.Size = new System.Drawing.Size(394, 19);
            this.lblAttachedFile.TabIndex = 1;
            this.lblAttachedFile.Text = "No file attached";
            //
            // lblEngagementHeader
            //
            this.lblEngagementHeader.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEngagementHeader.AutoSize = true;
            this.lblEngagementHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEngagementHeader.Location = new System.Drawing.Point(23, 326);
            this.lblEngagementHeader.Name = "lblEngagementHeader";
            this.lblEngagementHeader.Size = new System.Drawing.Size(150, 19);
            this.lblEngagementHeader.TabIndex = 8;
            this.lblEngagementHeader.Text = "Community Points";
            //
            // lblEngagement
            //
            this.lblEngagement.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblEngagement.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblEngagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(76)))));
            this.lblEngagement.Location = new System.Drawing.Point(193, 318);
            this.lblEngagement.Name = "lblEngagement";
            this.lblEngagement.Size = new System.Drawing.Size(544, 35);
            this.lblEngagement.TabIndex = 9;
            this.lblEngagement.Text = "Submit your first report to start earning community points!";
            this.lblEngagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // progressSubmit
            //
            this.progressSubmit.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.progressSubmit.Location = new System.Drawing.Point(193, 363);
            this.progressSubmit.Name = "progressSubmit";
            this.progressSubmit.Size = new System.Drawing.Size(544, 20);
            this.progressSubmit.TabIndex = 10;
            this.progressSubmit.Visible = false;
            //
            // pnlActionButtons
            //
            this.pnlActionButtons.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlActionButtons.Controls.Add(this.btnSubmit);
            this.pnlActionButtons.Controls.Add(this.btnClearForm);
            this.pnlActionButtons.Controls.Add(this.btnBackToMenu);
            this.pnlActionButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlActionButtons.Location = new System.Drawing.Point(193, 393);
            this.pnlActionButtons.Name = "pnlActionButtons";
            this.pnlActionButtons.Size = new System.Drawing.Size(544, 45);
            this.pnlActionButtons.TabIndex = 11;
            //
            // btnSubmit
            //
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(76)))));
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(3, 3);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(170, 40);
            this.btnSubmit.TabIndex = 0;
            this.btnSubmit.Text = "Submit Report";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            //
            // btnClearForm
            //
            this.btnClearForm.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnClearForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearForm.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnClearForm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClearForm.ForeColor = System.Drawing.Color.Black;
            this.btnClearForm.Location = new System.Drawing.Point(179, 3);
            this.btnClearForm.Name = "btnClearForm";
            this.btnClearForm.Size = new System.Drawing.Size(120, 40);
            this.btnClearForm.TabIndex = 1;
            this.btnClearForm.Text = "Clear Form";
            this.btnClearForm.UseVisualStyleBackColor = false;
            this.btnClearForm.Click += new System.EventHandler(this.btnClearForm_Click);
            //
            // btnBackToMenu
            //
            this.btnBackToMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnBackToMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToMenu.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnBackToMenu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBackToMenu.ForeColor = System.Drawing.Color.Black;
            this.btnBackToMenu.Location = new System.Drawing.Point(305, 3);
            this.btnBackToMenu.Name = "btnBackToMenu";
            this.btnBackToMenu.Size = new System.Drawing.Size(150, 40);
            this.btnBackToMenu.TabIndex = 2;
            this.btnBackToMenu.Text = "Back to Main Menu";
            this.btnBackToMenu.UseVisualStyleBackColor = false;
            this.btnBackToMenu.Click += new System.EventHandler(this.btnBackToMenu_Click);
            //
            // pnlFooter
            //
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.pnlFooter.Controls.Add(this.lblStatus);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 620);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(760, 32);
            this.pnlFooter.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(760, 32);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status: Ready";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ReportIssueForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(760, 652);
            this.Controls.Add(this.tlpForm);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReportIssueForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report an Issue - Municipal Services Application";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.pnlAttachment.ResumeLayout(false);
            this.pnlActionButtons.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.RichTextBox rtbDescription;
        private System.Windows.Forms.Label lblAttachment;
        private System.Windows.Forms.Panel pnlAttachment;
        private System.Windows.Forms.Button btnAttach;
        private System.Windows.Forms.Label lblAttachedFile;
        private System.Windows.Forms.Label lblEngagementHeader;
        private System.Windows.Forms.Label lblEngagement;
        private System.Windows.Forms.ProgressBar progressSubmit;
        private System.Windows.Forms.FlowLayoutPanel pnlActionButtons;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClearForm;
        private System.Windows.Forms.Button btnBackToMenu;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblStatus;
    }
}
