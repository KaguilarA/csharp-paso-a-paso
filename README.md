# C# paso a paso

[Español](README.md) · [English](README.en.md)

Aprendiendo C# en público con ayuda de la IA: pregunto, ejecuto, modifico y explico lo que voy entendiendo. Estas 18 lecciones son material para aprender y enseñar, no una afirmación de dominio.

## Qué estamos aprendiendo

C# es un lenguaje de tipos estáticos del ecosistema .NET. Aquí usamos .NET 10, referencias anulables, records, LINQ y async/await. La memoria administrada usa GC; using/IDisposable cierran recursos de forma determinista. [Documentación](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/).

Las diferencias de velocidad dependen del algoritmo y la carga; los ejemplos no son benchmarks. El estilo OOP usa composición, contratos y encapsulación, no jerarquías por costumbre.

## Empezar

Requisitos: .NET SDK 10 y Python 3.10+ para el ejecutor.

```sh
python tools/run.py 1
python tools/verify.py
```

[Ejecutar cada lección](GUIA_EJECUCION.md) · [Desde cero](docs/es/00_start_here.md)

| Lección | Guía |
| --- | --- |
| 1 | [Variables y constantes](example/leccion1_variables/_variables.md) |
| 2 | [Tipos y conversiones](example/leccion2_types/_types.md) |
| 3 | [Funciones](example/leccion3_functions/_functions.md) |
| 4 | [Condiciones y bucles](example/leccion4_control_flow/_control_flow.md) |
| 5 | [Colecciones](example/leccion5_collections/_collections.md) |
| 6 | [Texto y Unicode](example/leccion6_strings/_strings.md) |
| 7 | [Referencias anulables](example/leccion7_null_safety/_null_safety.md) |
| 8 | [Records y modelos](example/leccion8_data_models/_data_models.md) |
| 9 | [Enums y patrones](example/leccion9_enums/_enums.md) |
| 10 | [Excepciones y validación](example/leccion10_errors/_errors.md) |
| 11 | [Interfaces](example/leccion11_interfaces/_interfaces.md) |
| 12 | [Genéricos](example/leccion12_generics/_generics.md) |
| 13 | [LINQ y lambdas](example/leccion13_linq/_linq.md) |
| 14 | [Recursos y using](example/leccion14_resources/_resources.md) |
| 15 | [Async y await](example/leccion15_async/_async.md) |
| 16 | [Pruebas y casos límite](example/leccion16_testing/_testing.md) |
| 17 | [Áreas con menú y validación](example/leccion17_areas/_areas.md) |
| 18 | [OOP, contratos y composición](example/leccion18_oop/_oop.md) |

Las lecciones 1–16 y 18 terminan sin pedir datos. La 17 pide una opción y medidas positivas; contiene pruebas de las cuatro figuras, validación, reintentos, EOF y límites numéricos. Solo se usan bibliotecas del lenguaje/plataforma.

## Memoria y recursos

[Garbage collector y limpieza de memoria](MEMORIA.md) explica qué hace el runtime y qué debes liberar explícitamente.
