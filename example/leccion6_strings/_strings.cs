// ES: Texto y Unicode — _strings.md
// EN: Text and Unicode — _strings.en.md

using System.Text;
string text = "café";
// ES: Length cuenta unidades UTF-16, no grafemas; UTF8.GetByteCount mide bytes.
// EN: Length counts UTF-16 units, not graphemes; UTF8.GetByteCount measures bytes.
Console.WriteLine($"{text.Length} {Encoding.UTF8.GetByteCount(text)}");
if (text.Length != 4) throw new Exception("Unexpected length");
