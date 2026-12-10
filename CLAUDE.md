# CLAUDE.md

Guidance for Claude when working in this repository.

## Purpose

This is a personal C# learning project. The user writes the demo code. Claude builds the scaffolding and reviews on request.

## Rules

- Do not write complete solutions for demos. Add structure, comments, and TODO checklists only, unless the user explicitly asks for code.
- Keep one demo per topic: a static class in `Test1/Demos/` with a `public static void Run()` method.
- Register each new demo as one entry in the menu array in `Test1/Program.cs`.
- Keep demo output readable: explain what the type is, what it does, and one pitfall, printed to the console.
- Stay within the topics in scope: methods, expression-bodied members, data structures, enums, value and reference types, records. Do not add classes, inheritance, or overloading.

## Build and run

```bash
cd Test1
dotnet build
dotnet run
```

Build must pass with 0 errors and 0 warnings before committing.

## Git

- Work on a branch, not directly on `main`.
- Do not commit `bin/` or `obj/`.
