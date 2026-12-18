# 12. Genéricos

[Español](_generics.md) · [English](_generics.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

T, reutilización y preservación del tipo.

- T conserva el tipo sin convertir todos los valores a object.

## Paso a paso

1. Lee el [archivo fuente](_generics.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 12
```

## Código comentado

```csharp
// T conserva el tipo sin convertir todos los valores a object.
static T Identity<T>(T value) => value;
Console.WriteLine(Identity(42));
Console.WriteLine(Identity("C#"));
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
