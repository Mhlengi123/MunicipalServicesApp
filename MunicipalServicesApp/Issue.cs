using System;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Represents the possible lifecycle states of a reported municipal issue.
    /// </summary>
    public enum IssueStatus
    {
        Pending,
        InProgress,
        Resolved
    }

    /// <summary>
    /// Represents a single municipal service issue reported by a citizen.
    /// Instances of this class are stored in-memory in a List&lt;Issue&gt;
    /// (see ReportIssueForm.reportedIssues) for the duration of the
    /// application session.
    /// </summary>
    public class Issue
    {
        // Auto-incrementing counter shared by every Issue instance so that
        // each report receives a unique, sequential reference number.
        private static int nextId = 1;

        /// <summary>Unique, auto-generated reference number for this report.</summary>
        public int Id { get; private set; }

        /// <summary>Free-text location supplied by the citizen (e.g. street/suburb).</summary>
        public string Location { get; set; }

        /// <summary>Category selected from the predefined list (Roads, Sanitation, etc.).</summary>
        public string Category { get; set; }

        /// <summary>Detailed description of the issue, entered in the RichTextBox.</summary>
        public string Description { get; set; }

        /// <summary>Full path to an attached supporting file, or empty if none was attached.</summary>
        public string AttachmentPath { get; set; }

        /// <summary>Date and time the report was submitted.</summary>
        public DateTime DateSubmitted { get; set; }

        /// <summary>Current processing status of the report.</summary>
        public IssueStatus Status { get; set; }

        public Issue(string location, string category, string description, string attachmentPath)
        {
            Id = nextId++;
            Location = location;
            Category = category;
            Description = description;
            AttachmentPath = attachmentPath;
            DateSubmitted = DateTime.Now;
            Status = IssueStatus.Pending;
        }

        /// <summary>
        /// Produces a short, human-readable summary of the report, useful for
        /// confirmation dialogs and any future "Service Request Status" screen.
        /// </summary>
        public override string ToString()
        {
            return string.Format("#{0} | {1} | {2} | {3:dd MMM yyyy HH:mm} | {4}",
                Id, Category, Location, DateSubmitted, Status);
        }
    }
}
