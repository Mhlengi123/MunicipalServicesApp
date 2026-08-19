# Municipal Services Application — South Africa

A C# .NET Framework (Windows Forms) application that allows citizens to
report municipal service issues — potholes, sanitation problems, water
and electricity faults, and more — directly to their local municipality.

This is **Part 1** of the Portfolio of Evidence: the Main Menu and the
**Report Issues** module. "Local Events and Announcements" and "Service
Request Status" are visible but intentionally disabled, to be implemented
in later parts of the project.

---

## 1. Description

On launch, the application presents a Main Menu with the municipality's
name and three services. Only **Report Issues** is active. Selecting it
opens a form where a citizen can:

- Enter the **location** of the issue
- Choose a **category** (Roads and Potholes, Sanitation and Waste, Water
  and Utilities, Electricity and Street Lighting, Parks and Recreation,
  Public Safety, Other)
- Write a **detailed description**
- **Attach a photo or document** (jpg, png, pdf, docx) via a file dialog
- **Submit** the report

Submitted reports are stored in memory for the session (no database is
required for this part) and each is assigned an auto-generated reference
number and a status of *Pending*. As an engagement feature, every
successful submission awards the citizen **community points** and an
encouraging message, turning a routine report into a small, rewarding
act of civic participation.

---

## 2. Project Structure

```
MunicipalServicesApp/
├── MunicipalServicesApp.sln
├── MunicipalServicesApp/
│   ├── Program.cs                    (application entry point)
│   ├── MainMenuForm.cs                (main menu logic)
│   ├── MainMenuForm.Designer.cs       (main menu layout)
│   ├── ReportIssueForm.cs             (report form logic, validation, engagement feature)
│   ├── ReportIssueForm.Designer.cs    (report form layout)
│   ├── Issue.cs                       (Issue class - the data structure for a report)
│   ├── App.config
│   └── Properties/
│       └── AssemblyInfo.cs
└── README.md
```

---

## 3. Requirements

- Windows 10 or later
- Visual Studio 2019 or later (Community edition is sufficient)
- .NET Framework 4.7.2 Developer Pack (Visual Studio will prompt to
  install this automatically if it is missing)

---

## 4. Compilation Instructions

1. Extract the project ZIP file to a folder of your choice.
2. Open **Visual Studio**.
3. Select **File → Open → Project/Solution...**
4. Browse to the extracted folder and open `MunicipalServicesApp.sln`.
5. Wait for Visual Studio to restore/load the project (no NuGet packages
   are required — the project uses only standard .NET Framework
   assemblies).
6. Build the solution: **Build → Build Solution** (or press `Ctrl+Shift+B`).
7. Confirm the Output window shows **"Build succeeded"** with 0 errors.

---

## 5. Running Instructions

- In Visual Studio, press **F5** (Start Debugging) or **Ctrl+F5** (Start
  Without Debugging).
- Alternatively, after building, navigate to
  `MunicipalServicesApp\bin\Debug\` and double-click
  `MunicipalServicesApp.exe`.

---

## 6. Usage Guide

### Step 1 — Main Menu
The application opens on the Main Menu, showing the municipality name
and three service options. Click **Report Issues** (the green button)
to continue. The other two buttons are disabled in this part of the
project.

### Step 2 — Report an Issue
On the Report Issues screen:

1. Type the **Location of Issue** (e.g. street name and suburb).
2. Select a **Category** from the dropdown.
3. Write a **Detailed Description** of the problem.
4. *(Optional)* Click **Attach File** to select a supporting photo (jpg/png)
   or document (pdf/docx). The chosen file name will appear next to the
   button.
5. Click **Submit Report**.

### Step 3 — Confirmation
- If any required field (location, category, or description) is empty,
  a message box will indicate exactly what is missing and no report is
  submitted.
- On a successful submission, a progress indicator briefly shows the
  report being processed, then a confirmation message box displays the
  report's reference number and category.
- The **Community Points** label updates to show the points earned for
  that submission and the running total, along with an encouraging
  message.
- The status bar at the bottom of the form reflects the latest action
  (e.g. *"Report #1 submitted successfully."*).

### Step 4 — Continue or Return
- Click **Clear Form** to reset the input fields and report another
  issue.
- Click **Back to Main Menu** to close the Report Issues form and return
  to the Main Menu.

---

## 7. Engagement Feature — How It Was Implemented

The chosen engagement strategy (see the Part 1 research document) is
**gamification through community points**. This is implemented in
`ReportIssueForm.cs`:

- A running `communityPoints` counter is held in the form's state for
  the duration of the session.
- Each time a report passes validation and is added to the in-memory
  `List<Issue>`, `PointsPerReport` (10) is added to the total.
- The `lblEngagement` label is updated to show the points just earned,
  the new running total, and a randomly selected encouraging message
  (e.g. *"Your voice matters - every report counts!"*), so the feedback
  feels fresh across multiple submissions rather than static.
- The same information is echoed in the confirmation `MessageBox`, so
  the reward is visible both inline on the form and in the pop-up
  confirmation.

This gives citizens an immediate, positive, low-cost reason to keep
using the application, which the Part 1 research identifies as
important for building sustained citizen participation in South African
municipal service delivery.

---

## 8. Notes

- All data is stored **in memory only** for this part of the project —
  closing the application clears all submitted reports. A persistent
  data store (file or database) can be added in a later part.
- File attachments are referenced by their path (`AttachmentPath` on the
  `Issue` class); the file itself is not copied or embedded, consistent
  with the "no third-party libraries" and "in-memory storage is
  acceptable" requirements of the brief.
- The interface uses only standard Windows Forms controls
  (`TextBox`, `ComboBox`, `RichTextBox`, `Button`, `ProgressBar`,
  `OpenFileDialog`, `TableLayoutPanel`, `FlowLayoutPanel`) with no
  external dependencies.
