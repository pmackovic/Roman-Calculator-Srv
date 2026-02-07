using System.Numerics;
using System.Text;

namespace Kalkulator.Backend
{
    public class VelikiBroj
    {
        public string OriginalniString { get; private set; }
        public BigInteger CelaVrednost { get; private set; }
        public int BrojDecimala { get; private set; }

        public VelikiBroj(string broj)
        {
            if (string.IsNullOrWhiteSpace(broj)) broj = "0";
            
            if (!System.Text.RegularExpressions.Regex.IsMatch(broj, @"^-?[0-9]*\.?[0-9]+$"))
                throw new ArgumentException("Nevažeći format broja.");

            OriginalniString = broj;
            Parsiraj(broj);
        }

        private void Parsiraj(string broj)
        {
            int tackaIndex = broj.IndexOf('.');
            if (tackaIndex == -1)
            {
                BrojDecimala = 0;
                CelaVrednost = BigInteger.Parse(broj);
            }
            else
            {
                BrojDecimala = broj.Length - tackaIndex - 1;
                string bezTacke = broj.Remove(tackaIndex, 1);
                CelaVrednost = BigInteger.Parse(bezTacke);
            }
        }

        public override string ToString()
        {
            string s = CelaVrednost.ToString();
            
            if (BrojDecimala == 0) return s;

            bool isNegative = s.StartsWith("-");
            if (isNegative) s = s.Substring(1);

            if (s.Length <= BrojDecimala)
            {
                s = s.PadLeft(BrojDecimala + 1, '0');
            }

            s = s.Insert(s.Length - BrojDecimala, ".");

            return isNegative ? "-" + s : s;
        }

        public static VelikiBroj operator +(VelikiBroj a, VelikiBroj b)
        {
            int maxDec = Math.Max(a.BrojDecimala, b.BrojDecimala);
            
            BigInteger valA = Skaliraj(a, maxDec);
            BigInteger valB = Skaliraj(b, maxDec);

            VelikiBroj rez = new VelikiBroj("0");
            rez.CelaVrednost = valA + valB;
            rez.BrojDecimala = maxDec;
            return rez;
        }

        public static VelikiBroj operator -(VelikiBroj a, VelikiBroj b)
        {
            int maxDec = Math.Max(a.BrojDecimala, b.BrojDecimala);
            
            BigInteger valA = Skaliraj(a, maxDec);
            BigInteger valB = Skaliraj(b, maxDec);

            VelikiBroj rez = new VelikiBroj("0");
            rez.CelaVrednost = valA - valB;
            rez.BrojDecimala = maxDec;
            return rez;
        }

        public static VelikiBroj operator *(VelikiBroj a, VelikiBroj b)
        {
            VelikiBroj rez = new VelikiBroj("0");
            rez.CelaVrednost = a.CelaVrednost * b.CelaVrednost;
            rez.BrojDecimala = a.BrojDecimala + b.BrojDecimala;

            return rez;
        }

        private static BigInteger Skaliraj(VelikiBroj br, int ciljaniBrojDecimala)
        {
            if (br.BrojDecimala == ciljaniBrojDecimala) 
                return br.CelaVrednost;

            int razlika = ciljaniBrojDecimala - br.BrojDecimala;
            return br.CelaVrednost * BigInteger.Pow(10, razlika);
        }
    }
}