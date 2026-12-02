//using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace NumeralSystems {
    internal static class NumeralSystems {
        // Issue 3 — Numeric range and overflow
        // Issue 4 — Remove duplicated conversion logic
        private static int ConvertBase2Dec(List<int> digits, int numberBase) {
            if (digits == null || digits.Count == 0)
                throw new ArgumentException("The digit list cannot be empty.");

            if (numberBase != 2 && numberBase != 8 && numberBase != 16)
                throw new ArgumentOutOfRangeException(nameof(numberBase));

            int result = 0;

            // Input digits are stored least-significant-first.
            for (int i = digits.Count - 1; i >= 0; i--) {
                int digit = digits[i];

                if (digit < 0 || digit >= numberBase)
                    throw new ArgumentException("Invalid digit.");

                checked {
                    result = result * numberBase + digit;
                }
            }

            return result;
        }

        // Issue 4 — Remove duplicated conversion logic
        private static List<int> ConvertDec2Base(int n, int numberBase) {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n));

            if (numberBase != 2 && numberBase != 8 && numberBase != 16)
                throw new ArgumentOutOfRangeException(nameof(numberBase));

            List<int> digits = new List<int>();

            // Special case: zero
            if (n == 0) {
                digits.Add(0);
                return digits;
            }

            // Successive division algorithm
            while (n > 0) {
                digits.Add(n % numberBase);
                n /= numberBase;
            }

            // Return digits in most-significant-first order
            digits.Reverse();

            return digits;
        }

        // Dec2Bin, Bin2Oct
        static public List<int> ConvertDec2Bin(int n) {
            /*List<int> bits = new List<int>();
            // bug: if n was zero it would return an empty list!
            if (n == 0) {
                bits.Add(0);
                return bits;
            }
            int D, q, r;
            D = n;
            while (D > 0) {
                q = D / 2;
                r = D % 2;
                bits.Add(r);
                D = q;
            }
            bits.Reverse();
            return bits;*/
            return ConvertDec2Base(n, 2);
        }

        static public int ConvertBin2Dec(List<int> bits) {
            /*int weight = 1;
            int d = 0;

            foreach (int b in bits) {
                d += b * weight; // d = d + b * weight
                weight *= 2; // weight = weight * 2
            }

            return d;*/
            return ConvertBase2Dec(bits, 2);
        }

        // Dec2Oct, Oct2Dec
        static public List<int> ConvertDec2Oct(int n) {
            /*List<int> octs = new List<int>();
            // bug: if n was zero it would return an empty list!
            if (n == 0) {
                octs.Add(0);
                return octs;
            }
            int D, q, r;
            D = n;
            while (D > 0) {
                q = D / 8;
                r = D % 8;
                octs.Add(r);
                D = q;
            }
            octs.Reverse();
            return octs;*/
            return ConvertDec2Base(n, 8);
        }
        static public int ConvertOct2Dec(List<int> octs) {
            /*int weight = 1;
            int d = 0;

            foreach (int o in octs) {
                d += o * weight; // d = d + b * weight
                weight *= 8; // weight = weight * 8
            }

            return d;*/
            return ConvertBase2Dec(octs, 8);
        }

        // Dec2Hex, Hex2Dec
        static public List<int> ConvertDec2Hex(int n) {
            /*List<int> hexs = new List<int>();
            // bug: if n was zero it would return an empty list!
            if (n == 0) {
                hexs.Add(0);
                return hexs;
            }
            int D, q, r;
            D = n;
            while (D > 0) {
                q = D / 16;
                r = D % 16;
                hexs.Add(r);
                D = q;
            }
            hexs.Reverse();
            return hexs;*/
            return ConvertDec2Base(n, 16);
        }
        static public int ConvertHex2Dec(List<int> hexs) {
            /*int weight = 1;
            int d = 0;

            foreach (int h in hexs) {
                d += h * weight; // d = d + b * weight
                weight *= 16; // weight = weight * 16
            }

            return d;*/
            return ConvertBase2Dec(hexs, 16);
        }
    }
}
