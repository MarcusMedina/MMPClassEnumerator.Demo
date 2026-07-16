# ClassEnumerator Demo – Find classes by interface or inheritance

> _"Reflection made fluent — discover your types automatically."_

[![NuGet Version](https://img.shields.io/nuget/v/MarcusMedina.Reflection.ClassEnumerator.svg?label=NuGet%20Version&color=blue)](https://www.nuget.org/packages/MarcusMedina.Reflection.ClassEnumerator)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MarcusMedina.Reflection.ClassEnumerator.svg?label=Downloads&color=brightgreen)](https://www.nuget.org/packages/MarcusMedina.Reflection.ClassEnumerator)
[![.NET Target](https://img.shields.io/badge/.NET-10.0-blueviolet?logo=dotnet)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## About the Demo

This demo shows how to use `MarcusMedinaPro.ClassEnumerator.EnumerateClasses<T>` to:

- Find all classes implementing an interface
- Find all classes inheriting from a base class
- Get instantiated objects or just their types
- Cache results for performance

Everything runs automatically with sample spell/ability classes.

---

## Quick Start

### 1. Create the project

```bash
dotnet new console -n ClassEnumeratorDemo
cd ClassEnumeratorDemo
dotnet add package MarcusMedina.Reflection.ClassEnumerator --version 2.0.1
```

### 2. Add the demo code

Copy `Program.cs` from this repository.

### 3. Run it

```bash
dotnet run
```

---

## Under the Hood

| Feature   | Implementation                                                                                    |
|-----------|---------------------------------------------------------------------------------------------------|
| Framework | .NET 10.0                                                                                         |
| Library   | [MarcusMedina.Reflection.ClassEnumerator v2.0.1](https://www.nuget.org/packages/MarcusMedina.Reflection.ClassEnumerator) |
| Code Style| C# 14, Nullable Enabled                                                                           |
| License   | MIT © Marcus Ackre Medina                                                                         |

---

## Credits

Created by **Marcus Medina**

> _"Great packages deserve great demos."_
