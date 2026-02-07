using System.Text;
using System.Text.RegularExpressions;

namespace Kalkulator.Backend
{
    public class RimskiBroj
    {
        public int Vrednost { get; private set; }
        private const int MaksimalnaVrednost = 3999;

        public RimskiBroj(int vrednost)
        {
            if (vrednost <= 0)
                throw new ArgumentException("Rimski brojevi moraju biti pozitivni (veći od nule).");
            
            if (vrednost > MaksimalnaVrednost)
                throw new ArgumentException($"Broj ne može biti veći od {MaksimalnaVrednost}.");

            Vrednost = vrednost;
        }

        public RimskiBroj(string rimski)
        {
            if (!JeValidanRimski(rimski))
            {
                throw new ArgumentException($"Neispravan format rimskog broja: '{rimski}'.");
            }

            Vrednost = ParseRoman(rimski);
        }

        private bool JeValidanRimski(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            
            input = input.ToUpper();
            string pattern = "^M{0,3}(CM|CD|D?C{0,3})(XC|XL|L?X{0,3})(IX|IV|V?I{0,3})$";

            return Regex.IsMatch(input, pattern);
        }

        private static readonly Dictionary<char, int> RomanMap = new()
        {
            {'I', 1}, {'V', 5}, {'X', 10}, {'L', 50}, {'C', 100}, {'D', 500}, {'M', 1000}
        };

        private int ParseRoman(string roman)
        {
            roman = roman.ToUpper();
            int total = 0;
            int prevValue = 0;

            for (int i = roman.Length - 1; i >= 0; i--)
            {
                if (!RomanMap.ContainsKey(roman[i])) continue;

                int curValue = RomanMap[roman[i]];

                if (curValue < prevValue)
                    total -= curValue;
                else
                    total += curValue;

                prevValue = curValue;
            }
            return total;
        }

        public override string ToString()
        {
            if (Vrednost <= 0 || Vrednost > MaksimalnaVrednost) return "";

            var val = Vrednost;
            StringBuilder sb = new StringBuilder();

            string[] symbols = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
            int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };

            for (int i = 0; i < values.Length; i++)
            {
                while (val >= values[i])
                {
                    sb.Append(symbols[i]);
                    val -= values[i];
                }
            }

            return sb.ToString();
        }
        
        public static RimskiBroj operator +(RimskiBroj a, RimskiBroj b)
        {
            return new RimskiBroj(a.Vrednost + b.Vrednost);
        }

        public static RimskiBroj operator -(RimskiBroj a, RimskiBroj b)
        {
            return new RimskiBroj(a.Vrednost - b.Vrednost);
        }

        public static RimskiBroj operator *(RimskiBroj a, RimskiBroj b)
        {
            return new RimskiBroj(a.Vrednost * b.Vrednost);
        }

        public static RimskiBroj operator /(RimskiBroj a, RimskiBroj b)
        {
             if (b.Vrednost == 0) throw new DivideByZeroException();
             return new RimskiBroj(a.Vrednost / b.Vrednost);
        }
    }
}