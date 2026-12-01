# Numeral Systems

A simple C# Windows Forms application designed to perform and verify conversions between different numeral systems.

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

- **User Interface (UI):** Handles user interaction, input/output (I/O), and the presentation of conversion results.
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
- Good programming practices.

## Technologies

![Language](https://img.shields.io/badge/Language-C%23-512BD4)
![Framework](https://img.shields.io/badge/Framework-.NET-512BD4)
![GUI](https://img.shields.io/badge/GUI-Windows%20Forms-0078D4)
![Purpose](https://img.shields.io/badge/Purpose-Education-success)
![License](https://img.shields.io/badge/License-MIT-green.svg)

- **Programming Language:** C#
- **Framework:** .NET
- **Graphical User Interface:** Windows Forms (WinForms)

---

> This project is intended as an educational resource for learning programming fundamentals and numeral system conversion algorithms.

## License

This project is licensed under the [MIT License](LICENSE).

You are free to use, modify, and distribute this software for educational, personal, or commercial purposes, subject to the terms of the license.
