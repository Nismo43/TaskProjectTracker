**# Task & Project Tracker

C# console application for CET2007 Assignment — Scenario 3: Task and Project Tracker.

## Features
- Add, view, update status and delete tasks
- Search by ID and by title (linear search)
- Sort by priority (manual bubble sort) and due date (built-in sort)
- Overdue and upcoming reports exported to text files
- JSON persistence (`data/tasks.json`)
- Action logging (`data/logs.txt`)

## How to run
1. Open `TaskProjectTracker.slnx` in Visual Studio 2026.
2. Set `TaskProjectTracker` as the Startup Project.
3. Press **F5**.

## How to run tests
- Open **Test → Test Explorer** → **Run All Tests** (6 tests).

## Design Patterns
- **Repository Pattern** — `IStorage` interface + `JsonStorage` implementation
- **Factory Pattern** — `TaskFactory` creates validated `TaskItem` instances

## Project Structure
- `TaskProjectTracker/` — main console app
- `TaskProjectTracker.Tests/` — xUnit test project**
