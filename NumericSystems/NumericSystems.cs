using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumericSystems {
    internal static class NumericSystems {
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
    }
}
