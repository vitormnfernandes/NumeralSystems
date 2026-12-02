using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumeralSystems {
    internal static class NumeralSystems {
        // Dec2Bin, Bin2Oct
        static public List<int> ConvertDec2Bin(int n) {
            List<int> bits = new List<int>();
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
            return bits;
        }

        static public int ConvertBin2Dec(List<int> bits) {
            int weight = 1;
            int d = 0;

            foreach (int b in bits) {
                d += b * weight; // d = d + b * weight
                weight *= 2; // weight = weight * 2
            }

            return d;
        }

        // Dec2Oct, Oct2Dec
        static public List<int> ConvertDec2Oct(int n) {
            List<int> octs = new List<int>();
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
            return octs;
        }
        static public int ConvertOct2Dec(List<int> octs) {
            int weight = 1;
            int d = 0;

            foreach (int o in octs) {
                d += o * weight; // d = d + b * weight
                weight *= 8; // weight = weight * 8
            }

            return d;
        }

        // Dec2Hex, Hex2Dec
        static public List<int> ConvertDec2Hex(int n) {
            List<int> hexs = new List<int>();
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
            return hexs;
        }
        static public int ConvertHex2Dec(List<int> hexs) {
            int weight = 1;
            int d = 0;

            foreach (int h in hexs) {
                d += h * weight; // d = d + b * weight
                weight *= 16; // weight = weight * 16
            }

            return d;
        }
    }
}
