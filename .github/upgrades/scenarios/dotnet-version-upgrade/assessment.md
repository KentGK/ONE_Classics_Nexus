# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 6 | All require upgrade |
| Total NuGet Packages | 111 | 4 need upgrade |
| Total Code Files | 413 |  |
| Total Code Files with Incidents | 91 |  |
| Total Lines of Code | 46330 |  |
| Total Number of Issues | 28420 |  |
| Proposed Target Framework | net10.0, net10.0-windows |  |
| Estimated LOC to modify | 28409+ | at least 61.3% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj](assessment/projects/ONE_Classics_Nexus.API.md) | net8.0 | 🟢 Low | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |
| [ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](assessment/projects/ONE_Classics_Nexus.Application.md) | net8.0 | 🟢 Low | 1 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj](assessment/projects/ONE_Classics_Nexus.Domain.md) | net8.0 | 🟢 Low | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj](assessment/projects/ONE_Classics_Nexus.Infrastructure.md) | net8.0 | 🟢 Low | 2 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj](assessment/projects/ONE_Classics_Nexus.Tests.md) | net8.0 | 🟢 Low | 1 | 51 | 0 | 51+ | DotNetCoreApp, Sdk Style = True |
| [ONE_Classics_Nexus.WinForms\ONE_Classics_Nexus.WinForms.csproj](assessment/projects/ONE_Classics_Nexus.WinForms.md) | net8.0-windows | 🟡 Medium | 1 | 28358 | 0 | 28358+ | WinForms, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 107 | 96.4% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 4 | 3.6% |
| ***Total NuGet Packages*** | ***111*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 27452 | High - Require code changes |
| 🟡 Source Incompatible | 857 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 100 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 53720 |  |
| ***Total APIs Analyzed*** | ***82129*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 27452 | 96.6% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |
| Windows Forms Legacy Controls | 962 | 3.4% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| GDI+ / System.Drawing | 857 | 3.0% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Windows.Forms.Label | 2563 | 9.0% | Binary Incompatible |
| T:System.Windows.Forms.TableLayoutPanel | 1260 | 4.4% | Binary Incompatible |
| T:System.Windows.Forms.Button | 1110 | 3.9% | Binary Incompatible |
| T:System.Windows.Forms.TextBox | 977 | 3.4% | Binary Incompatible |
| T:System.Windows.Forms.DockStyle | 966 | 3.4% | Binary Incompatible |
| T:System.Windows.Forms.ComboBox | 804 | 2.8% | Binary Incompatible |
| T:System.Windows.Forms.Padding | 758 | 2.7% | Binary Incompatible |
| T:System.Windows.Forms.Panel | 736 | 2.6% | Binary Incompatible |
| T:System.Windows.Forms.SizeType | 638 | 2.2% | Binary Incompatible |
| P:System.Windows.Forms.Control.Location | 584 | 2.1% | Binary Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj](assessment/projects/ONE_Classics_Nexus.API.md)
- [ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](assessment/projects/ONE_Classics_Nexus.Application.md)
- [ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj](assessment/projects/ONE_Classics_Nexus.Domain.md)
- [ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj](assessment/projects/ONE_Classics_Nexus.Infrastructure.md)
- [ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj](assessment/projects/ONE_Classics_Nexus.Tests.md)
- [ONE_Classics_Nexus.WinForms\ONE_Classics_Nexus.WinForms.csproj](assessment/projects/ONE_Classics_Nexus.WinForms.md)


