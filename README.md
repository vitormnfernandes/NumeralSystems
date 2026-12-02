# Numeral Systems

A simple educational C# Windows Forms application for converting between numeral systems and verifying results through reverse conversion.

The user interface is available in **English** and **Portuguese (Portugal)**.

![NumeralSystems conversion window](images/numeralsystems_v1.1.png)

## Features

The application supports bidirectional conversions between the following numeral systems:

| Numeral System | Base | Conversion |
| :--- | :---: | :--- |
| Binary | 2 | Decimal ↔ Binary |
| Octal | 8 | Decimal ↔ Octal |
| Hexadecimal | 16 | Decimal ↔ Hexadecimal |

Each conversion can be verified by performing the reverse operation.

## Input Validation and Reliability

NumeralSystems includes input validation and error handling
to ensure reliable numeral system conversions.

- Validates decimal, binary, octal and hexadecimal input.
- Rejects invalid characters and unsupported numeric values.
- Detects integer overflow.
- Supports non-negative integers from 0 to 2,147,483,647.
- Displays error messages in English or Portuguese (Portugal).
- Preserves original conversion implementations as
  educational references for understanding code evolution
  and refactoring.

## Download & Installation

The latest stable version of NumeralSystems is available
from [GitHub Releases](https://github.com/vitormnfernandes/NumeralSystems/releases/latest).

**Current release:** v1.1.1

### Windows Requirements

- Windows 10/11 (64-bit)
- No separate .NET runtime installation required
- No installation required (portable application)

### Installation

1. Download [NumeralSystems v1.1.1 for Windows x64](https://github.com/vitormnfernandes/NumeralSystems/releases/download/v1.1.1/NumeralSystems-v1.1.1-win-x64.zip).
2. Extract the ZIP archive to a folder.
3. Run `NumeralSystems.exe`.

## Code Structure

The application follows the **Separation of Concerns (SoC)** principle:

- **User Interface (UI):** Handles user interaction, input/output (I/O), language selection, and the presentation of conversion results.
- **Processing Logic:** The `NumeralSystems` class encapsulates the conversion algorithms in reusable static methods, independently of the graphical user interface.

This approach promotes:

- Code readability;
- Code maintainability;
- Modularity;
- Code reusability.

## Educational Purpose

This project was developed for educational purposes, demonstrating:

- Numeral systems and base conversion algorithms;
- C# programming fundamentals;
- Classes and static methods;
- Generic collections (`List<int>`);
- Windows Forms and event-driven programming;
- Separation of user interface and processing logic;
- Good programming practices;
- Localization using `.resx` resources and user settings.

## Language Support

The application offers a bilingual user interface:

- **English** (default)
- **Portuguese (Portugal)** (`pt-PT`)

Users can switch languages using the language selector without restarting the application. The selected language is saved in user settings and restored when the application is opened again.

Interface translations use Windows Forms resource files (`.resx`), keeping localized text separate from the conversion algorithms.

## Building & Publishing

The repository includes PowerShell scripts to automate
building and publishing the application.

### Build

From the solution root, run:

```powershell
.\scripts\build.ps1
```

This compiles the application in Release configuration.

### Publish

To generate a self-contained Windows x64 executable
and create the distribution ZIP:

```powershell
.\scripts\publish.ps1
```

The publishing process:

1. Builds the application in Release configuration.
2. Creates a self-contained Windows x64 executable.
3. Publishes the application to `publish/v1.1.1/win-x64/`.
4. Creates the distribution archive in `releases/v1.1.1/`.

The `publish/` directory is excluded from Git, while
official ZIP archives in `releases/` are tracked.

## Project Structure

```text
NumeralSystems/
├── NumeralSystems.sln
├── NumeralSystems/
│   ├── NumeralSystems.csproj
│   ├── NumeralSystems.cs
│   ├── Form1.cs
│   ├── Form1.resx
│   └── Form1.pt-PT.resx
├── scripts/
│   ├── build.ps1
│   └── publish.ps1
├── releases/
│   ├── v1.1.0/
│   │   └── NumeralSystems-v1.1.0-win-x64.zip
│   └── v1.1.1/
│       └── NumeralSystems-v1.1.1-win-x64.zip
├── publish/              # Local output (Git ignored)
├── images/
├── README.md
└── LICENSE
```

## Technologies

![Language](https://img.shields.io/badge/Language-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![GUI](https://img.shields.io/badge/GUI-Windows%20Forms-0078D4)
![Purpose](https://img.shields.io/badge/Purpose-Education-success)
![License](https://img.shields.io/badge/License-MIT-green.svg)

- **Programming Language:** C#
- **Framework:** .NET 8 (Windows)
- **Graphical User Interface:** Windows Forms (WinForms)

---

> This project is intended as an educational resource for learning programming fundamentals and numeral system conversion algorithms.

## License

This project is licensed under the [MIT License](LICENSE).

You are free to use, modify, and distribute this software for educational, personal, or commercial purposes, subject to the terms of the license.

