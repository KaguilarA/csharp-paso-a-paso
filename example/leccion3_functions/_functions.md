# 03. Funciones

[Español](_functions.md) · [English](_functions.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Parámetros, retorno y argumentos opcionales.

- Una función local puede usarse desde instrucciones de nivel superior.

## Paso a paso

1. Lee el [archivo fuente](_functions.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 3
```

## Código comentado

```csharp
// Una función local puede usarse desde instrucciones de nivel superior.
static int Add(int left, int right = 1) => left + right;
Console.WriteLine(Add(2, 3));
if (Add(2) != 3) throw new Exception("Unexpected sum");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
