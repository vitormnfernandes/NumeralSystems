# Numeral Systems

A simple educational C# Windows Forms application for converting between numeral systems and verifying results through reverse conversion.

The user interface is available in **English** and **Portuguese (Portugal)**.

![NumeralSystems conversion window](images/numeralsystems.png)

## Features

The application supports bidirectional conversions between the following numeral systems:

| Numeral System | Base | Conversion |
| :--- | :---: | :--- |
| Binary | 2 | Decimal ↔ Binary |
| Octal | 8 | Decimal ↔ Octal |
| Hexadecimal | 16 | Decimal ↔ Hexadecimal |

Each conversion can be verified by performing the reverse operation.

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

## Language Support (v1.01)

The application offers a bilingual user interface:

- **English** (default)
- **Portuguese (Portugal)** (`pt-PT`)

Users can switch languages using the language selector without restarting the application. The selected language is saved in user settings and restored when the application is opened again.

Interface translations use Windows Forms resource files (`.resx`), keeping localized text separate from the conversion algorithms.

## Technologies

![Language](https://img.shields.io/badge/Language-C%23-512BD4)
![Framework](https://img.shields.io/badge/Framework-.NET-512BD4)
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
