# Municipal Services Application — Part 1

A Windows desktop application built with **C# Windows Forms on .NET Framework**. It demonstrates a citizen-facing workflow for submitting municipal service issue reports.

## Scope

This repository contains **Part 1** of the application. It includes a main menu and a Report Issues workflow. The later Local Events and Service Request Status features are not part of this Part 1 repository.

### Report an issue

A citizen can:

- Enter the location of an issue.
- Select an issue category, such as roads, sanitation, water/utilities, electricity, parks or public safety.
- Provide a detailed description.
- Attach a supporting image or document through a file picker.
- Submit the report and receive a generated reference number.
- Earn community points as a gamification/engagement feature.

Reports are stored in memory for the running session; this part does not provide persistent database storage.

## Technology

- C#
- Windows Forms
- .NET Framework 4.7.2 (check the project targeting configuration in Visual Studio)
- Standard .NET Framework assemblies

## Requirements

- Windows 10 or later
- Visual Studio 2019 or later
- .NET Framework Developer Pack matching the project target

## Run the application

1. Clone this repository.
2. Open the solution file in Visual Studio.
3. Restore/load the project if prompted.
4. Build the solution.
5. Press **F5** to run.

The application is a Windows desktop application and is not intended to run as a web service.

## Main workflow

1. Select **Report Issues** from the main menu.
2. Enter a location and choose a category.
3. Describe the issue and optionally attach a file.
4. Submit the report.
5. Review the generated reference and community-points confirmation.

## Limitations

- Report data is held in memory and is not retained after the application closes.
- This repository represents Part 1 only; see the separate Part 3 repository for the expanded coursework application.
- No database or authentication layer is claimed for this version.

## Suggested next improvements

- Add persistent storage and input validation tests.
- Add file size/type validation for attachments.
- Add screenshots or a short demo recording.
- Document any future integration with the later parts of the application.
