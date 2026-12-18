# Memoria, garbage collector y limpieza

[Español](MEMORIA.md) · [English](MEMORY.en.md)

## Qué queremos enseñar

Distinguir tres cosas: dejar de usar un valor, recuperar su memoria y cerrar sus recursos externos. Un archivo abierto, una conexión o una suscripción no se resuelven necesariamente al recoger el objeto que los representa.

## Quién administra la memoria

El GC de .NET recupera memoria administrada que ya no es alcanzable desde las raíces del programa. Las generaciones y sus detalles son decisiones del runtime. Un struct puede contener referencias administradas: «tipo valor» no significa que todos sus datos estén siempre en el stack.

## Cómo limpiar correctamente

Usa using/IDisposable o await using/IAsyncDisposable para recursos poseídos. Dispose no equivale a liberar manualmente la memoria administrada de un objeto; libera recursos según su contrato. SafeHandle ayuda a encapsular handles nativos, en lugar de inventar finalizers.

```csharp
using var reader = new StringReader("C#");
Console.WriteLine(reader.ReadToEnd());
// Dispose se ejecuta al salir del alcance / Dispose runs at scope exit.
```

El fragmento ilustra la idea; si muestra una función o un método, debe colocarse en el contexto y con los imports del lenguaje. Consulta las lecciones de recursos para ejemplos completos.

## Qué puede salir mal

Eventos, timers y caches pueden mantener objetos vivos. Desuscribe o cancela lo que posees cuando termina su uso. No llames GC.Collect en cada operación; mide antes de ajustar. Tener GC no garantiza que desaparezcan todos los problemas de retención de memoria.

## Ejercicio para enseñar

Dibuja quién conserva cada referencia y quién posee cada recurso. Agrega un alias, una salida temprana o una excepción y explica qué se libera, cuándo y qué puede seguir vivo. Distingue los bytes lógicos, la capacidad reservada y la memoria que muestra el sistema operativo: no siempre bajan al mismo tiempo. No uses sleeps ni una llamada forzada al GC para demostrar una garantía inexistente.

## Referencias

[Fundamentos del GC](https://learn.microsoft.com/dotnet/standard/garbage-collection/fundamentals) · [IDisposable](https://learn.microsoft.com/dotnet/standard/garbage-collection/using-objects)

[README](README.md)
