# C# paso a paso

[Español](README.md) · [English](README.en.md)

Learning C# in public with AI support: asking, running, modifying, and explaining what I understand. These 18 lessons are material for learning and teaching, not a claim of mastery.

## What we are learning

C# is a statically typed language in the .NET ecosystem. Here we use .NET 10, nullable references, records, LINQ, and async/await. Managed memory uses GC; using/IDisposable close resources deterministically. [Documentación](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/).

Performance differences depend on algorithms and workload; examples are not benchmarks. Our OOP style uses composition, contracts, and encapsulation rather than habitual hierarchies.

## Getting started

Requirements: .NET SDK 10 and Python 3.10+ for the runner.

```sh
python tools/run.py 1
python tools/verify.py
```

[Run each lesson](RUNNING.en.md) · [From zero](docs/en/00_start_here.md)

| Lesson | Guide |
| --- | --- |
| 1 | [Variables and constants](example/leccion1_variables/_variables.en.md) |
| 2 | [Types and conversions](example/leccion2_types/_types.en.md) |
| 3 | [Functions](example/leccion3_functions/_functions.en.md) |
| 4 | [Conditions and loops](example/leccion4_control_flow/_control_flow.en.md) |
| 5 | [Collections](example/leccion5_collections/_collections.en.md) |
| 6 | [Text and Unicode](example/leccion6_strings/_strings.en.md) |
| 7 | [Nullable references](example/leccion7_null_safety/_null_safety.en.md) |
| 8 | [Records and models](example/leccion8_data_models/_data_models.en.md) |
| 9 | [Enums and patterns](example/leccion9_enums/_enums.en.md) |
| 10 | [Exceptions and validation](example/leccion10_errors/_errors.en.md) |
| 11 | [Interfaces](example/leccion11_interfaces/_interfaces.en.md) |
| 12 | [Generics](example/leccion12_generics/_generics.en.md) |
| 13 | [LINQ and lambdas](example/leccion13_linq/_linq.en.md) |
| 14 | [Resources and using](example/leccion14_resources/_resources.en.md) |
| 15 | [Async and await](example/leccion15_async/_async.en.md) |
| 16 | [Tests and boundary cases](example/leccion16_testing/_testing.en.md) |
| 17 | [Areas with a validated menu](example/leccion17_areas/_areas.en.md) |
| 18 | [OOP, contracts, and composition](example/leccion18_oop/_oop.en.md) |

Lessons 1–16 and 18 finish without input. Lesson 17 requests a shape and positive dimensions; tests cover all four shapes, validation, retries, EOF, and numeric limits. Only language/platform libraries are used.

## Memory and resources

[Garbage collection and memory cleanup](MEMORY.en.md) explains what the runtime does and what you must release explicitly.
