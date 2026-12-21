# Async & Await – Running Tasks Together

Решения на упражненията от „Async & Await – Running Tasks Together“, написани на **C# / .NET 10**.

Всички упражнения са в един конзолен проект `ConcurrentTasksExercises`. Всяко упражнение е в
собствен файл (`ExerciseNN_Name.cs`), в собствен namespace (`Exercise01`, `Exercise02`, …) и
има собствен `static async Task Main()` в клас `Program`. Всяко упражнение е в отделен комит.

## Как се пуска упражнение

**Visual Studio:** десен бутон върху проекта → Properties → Application → General →
**Startup object** → избери `ExerciseNN.Program`.

**Команден ред:** в `ConcurrentTasksExercises/ConcurrentTasksExercises.csproj` смени номера в
`<StartupObject>Exercise01.Program</StartupObject>` и пусни (от папката на решението):

```bash
dotnet run --project ConcurrentTasksExercises
```

След всеки комит `<StartupObject>` сочи към упражнението, добавено в този комит.

Упражнения 7, 12 и 16 имат нужда от интернет (https://jsonplaceholder.typicode.com).
