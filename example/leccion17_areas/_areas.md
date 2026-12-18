# 17. Áreas con menú y validación

[Español](_areas.md) · [English](_areas.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Menú 1–4, números positivos finitos, reintentos, cuatro fórmulas y pruebas de sesiones.

- El modo de pruebas usa los mismos flujos que la aplicación real.
- InvariantCulture exige punto decimal y no acepta separadores de miles.
- Validar entradas no garantiza que el producto quepa en double.

## Paso a paso

1. Lee el [archivo fuente](_areas.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 17
```

Elige 1 cuadrado, 2 triángulo, 3 círculo o 4 rectángulo. Ingresa medidas positivas en metros con punto decimal. Texto, cero, negativos y no finitos se rechazan; la pregunta se repite. El fin de entrada termina con error. Un producto fuera de rango vuelve a pedir medidas.

| Figura | Fórmula | Ejemplo | Área |
| --- | --- | --- | --- |
| Cuadrado | lado × lado | 4 | 16.00 m² |
| Triángulo | base × altura perpendicular / 2 | 6 y 3 | 9.00 m² |
| Círculo | π × radio² | 2 | 12.57 m² |
| Rectángulo | ancho × altura | 5 y 3 | 15.00 m² |

El radio no es el diámetro. Mostrar dos decimales no cambia el valor calculado; un valor positivo muy pequeño puede mostrarse como 0.00.

```sh
python tools/run.py 17 --test
```

## Código comentado

```csharp
using System.Globalization;

// El modo de pruebas usa los mismos flujos que la aplicación real.
if (args.Contains("--test")) Areas.Test();
else Areas.Run(Console.In, Console.Out);

static class Areas {
    public static double? ParsePositive(string text) {
        // InvariantCulture exige punto decimal y no acepta separadores de miles.
        return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            && double.IsFinite(value) && value > 0 ? value : null;
    }
    public static double Calculate(string shape, double first, double second = 0) => shape switch {
        "1" => first * first, "2" => first * second / 2,
        "3" => Math.PI * first * first, "4" => first * second,
        _ => throw new ArgumentException("Invalid shape")
    };
    static string Read(TextReader input, TextWriter output, string prompt) {
        output.Write(prompt); output.Flush();
        return input.ReadLine()?.Trim() ?? throw new EndOfStreamException("Input closed / Entrada cerrada");
    }
    static double Positive(TextReader input, TextWriter output, string prompt) {
        while (true) {
            double? value = ParsePositive(Read(input, output, prompt));
            if (value is double number) return number;
            output.WriteLine("Invalid number / Número inválido: positive and finite / positivo y finito.");
        }
    }
    public static void Run(TextReader input, TextWriter output) {
        output.WriteLine("1. Cuadrado / Square\n2. Triángulo / Triangle\n3. Círculo / Circle\n4. Rectángulo / Rectangle");
        string choice;
        while (true) {
            choice = Read(input, output, "Opción / Choice (1-4): ");
            if (choice is "1" or "2" or "3" or "4") break;
            output.WriteLine("Invalid choice / Opción inválida.");
        }
        while (true) {
            string prompt = choice switch { "1" => "Lado / Side", "2" => "Base", "3" => "Radio / Radius", _ => "Ancho / Width" };
            double first = Positive(input, output, prompt + " (m): ");
            double second = choice is "2" or "4" ? Positive(input, output, "Altura perpendicular / Perpendicular height (m): ") : 0;
            double result = Calculate(choice, first, second);
            // Validar entradas no garantiza que el producto quepa en double.
            if (!double.IsFinite(result) || result <= 0) { output.WriteLine("Area out of range / Área fuera de rango."); continue; }
            output.WriteLine("Area: " + result.ToString("F2", CultureInfo.InvariantCulture) + " m²");
            return;
        }
    }
    public static void Test() {
        foreach (var (text, expected) in new[] { ("1\n4\n", "16.00"), ("2\n6\n3\n", "9.00"), ("3\n2\n", "12.57"), ("4\n5\n3\n", "15.00") }) {
            using var output = new StringWriter(); Run(new StringReader(text), output);
            if (!output.ToString().Contains(expected)) throw new Exception("Wrong area");
        }
        foreach (string text in new[] { "", "oops", "0", "-1", "NaN", "Infinity", "1e999", "2m", "2,5" })
            if (ParsePositive(text) != null) throw new Exception("Accepted invalid input");
        using var retry = new StringWriter(); Run(new StringReader("0\n1\nno\n0\n-1\nNaN\n4\n"), retry);
        if (!retry.ToString().Contains("16.00")) throw new Exception("Retry failed");
        foreach (string text in new[] { "", "1\n", "2\n6\n" }) {
            bool failed = false;
            try { Run(new StringReader(text), new StringWriter()); } catch (EndOfStreamException) { failed = true; }
            if (!failed) throw new Exception("EOF not detected");
        }
        foreach (string text in new[] { "1\n1e308\n4\n", "1\n1e-300\n4\n" }) {
            using var output = new StringWriter(); Run(new StringReader(text), output);
            if (!output.ToString().Contains("Area out of range")) throw new Exception("Range not checked");
        }
        Console.WriteLine("Area tests passed");
    }
}
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
