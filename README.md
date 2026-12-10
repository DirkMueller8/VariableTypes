# VariableTypes

A personal practice repository for learning basic C#.

## Topics

- Methods, expression-bodied members
- Data structures: arrays, `List<T>`, `Dictionary<TKey,TValue>`, `HashSet<T>`, queues and stacks, tuples
- Enums
- Value and reference types
- Records

Classes, inheritance and overloading are not covered yet.

## Layout

- `Test1/Program.cs`: main menu. Each demo is one entry in the array at the top of `Main`.
- `Test1/Demos/`: one static class per topic, each with a `Run()` method.

## Running

Requires the .NET 10 SDK.

```bash
cd Test1
dotnet run
```

Pick a number from the menu, or `0` to exit.
