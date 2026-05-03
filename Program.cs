using System;

namespace ColorSystem
{

    public enum ColorChannel { Red, Green, Blue }

    public struct RGB
    {
        public byte R, G, B;

        public RGB(byte r, byte g, byte b)
        {
            R = r; G = g; B = b;
        }

        public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";

        public string ToCMYK()
        {
            float rf = R / 255f, gf = G / 255f, bf = B / 255f;
            float k = 1 - Math.Max(rf, Math.Max(gf, bf));

            if (k == 1) return "C:0% M:0% Y:0% K:100%";

            int c = (int)((1 - rf - k) / (1 - k) * 100);
            int m = (int)((1 - gf - k) / (1 - k) * 100);
            int y = (int)((1 - bf - k) / (1 - k) * 100);
            return $"C:{c}% M:{m}% Y:{y}% K:{(int)(k * 100)}%";
        }
        public string ToHSL()
        {
            float rf = R / 255f, gf = G / 255f, bf = B / 255f;
            float min = Math.Min(rf, Math.Min(gf, bf)), max = Math.Max(rf, Math.Max(gf, bf));
            float l = (max + min) / 2;
            float s = (max == min) ? 0 : (l > 0.5f ? (max - min) / (2 - max - min) : (max - min) / (max + min));
            float h = 0;

            if (max != min)
            {
                float d = max - min;
                if (max == rf) h = (gf - bf) / d + (gf < bf ? 6 : 0);
                else if (max == gf) h = (bf - rf) / d + 2;
                else h = (rf - gf) / d + 4;
            }
            return $"H:{(int)(h * 60)}° S:{(int)(s * 100)}% L:{(int)(l * 100)}%";
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Welcome to the Color System!");

        Console.Write("Enter Red (0-255): ");
        int r = int.Parse(Console.ReadLine());

        Console.Write("Enter Green (0-255): ");
        int g = int.Parse(Console.ReadLine());

        Console.Write("Enter Blue (0-255): ");
        int b = int.Parse(Console.ReadLine());

        ColorSystem.RGB myColor = new ColorSystem.RGB((byte)r, (byte)g, (byte)b);

        Console.WriteLine("\nResults");

        Console.WriteLine($"Colour in HEX: {myColor.ToHex()}");
        Console.WriteLine($"Colour in CMYK: {myColor.ToCMYK()}");
        Console.WriteLine($"Colour in HSL: {myColor.ToHSL()}");
    }
}