# Calastone Text Filter

## Overview

This application reads text from a file, applies a sequence of configurable text filters, and outputs the resulting text to the console.

The solution was designed with simplicity, maintainability, and testability in mind while following common object-oriented design principles.

## Features

The application applies the following filters:

1. Remove words containing a vowel in the middle of the word.
2. Remove words with a length less than three characters.
3. Remove words containing the letter `t` (case-insensitive).

After all filters have been applied, the resulting text is written to the console.

---

## Architecture

The solution is structured into small, focused components:

| Component                    | Responsibility                       |
| ---------------------------- | ------------------------------------ |
| TextFilteringWorkflowService | Orchestrates the end-to-end workflow |
| FileReaderService            | Reads input text from a file         |
| TextFilterService            | Applies all configured filters       |
| Individual Filters           | Encapsulate a single filtering rule  |

This approach follows the Single Responsibility Principle and keeps business rules isolated and easy to extend.

---


## Dependency Injection

All dependencies are registered through the .NET dependency injection container.

Benefits:

* Loose coupling
* Improved testability
* Easier extension and maintenance

## Filter Strategy Pattern

Each filter implements a common `ITextFilter` interface.

This allows additional filters to be introduced without modifying existing filtering logic.

### Logging

Structured logging is used throughout the application to provide visibility into:

* File reading
* Filter execution
* Number of words removed
* Application lifecycle events

---

## Testing

Unit tests have been provided for all the files

Tests follow the Given / When / Then naming convention to improve readability and clearly describe expected behaviour.

---

## Running the Application

1. Update the input file path in `appsettings.json`.
2. Build the solution.

```bash
dotnet build
```

3. Run the application.

```bash
dotnet run
```

The filtered text will be displayed in the console.