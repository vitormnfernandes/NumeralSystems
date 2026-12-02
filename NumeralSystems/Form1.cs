using System.Diagnostics.Eventing.Reader;

namespace NumeralSystems
{
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e) {

        }

        // Dec2Bin, Bin2Dec
        private void btn_ConvertDec2Bin_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(txt_Decimal.Text);

            List<int> bits = NumeralSystems.ConvertDec2Bin(d);

            string s = "";
            foreach (int b in bits) {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Dec2Bin_result.Text = s;
        }

        private void btn_Dec2Bin2_check_Click(object sender, EventArgs e) {
            List<int> bits = new List<int>();
            int length = lbl_Dec2Bin_result.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = lbl_Dec2Bin_result.Text[i]; // ASCII code
                bits.Add((int)ascii - '0'); // converts de 48,49 to 0,1
            }
            bits.Reverse(); // the list is inverted

            int d = NumeralSystems.ConvertBin2Dec(bits);

            lbl_Dec2Bin_check.Text = d.ToString();
        }

        private void btn_ConvertBin2Dec_Click(object sender, EventArgs e) {
            List<int> bits = new List<int>();
            int length = txt_Binario.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Binario.Text[i]; // ASCII code
                bits.Add((int)ascii - '0'); // converts de 48,49 to 0,1
            }
            bits.Reverse(); // the list is inverted

            int d = NumeralSystems.ConvertBin2Dec(bits);

            lbl_Bin2Dec_result.Text = d.ToString();
        }

        private void btn_Bin2Dec_check_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(lbl_Bin2Dec_result.Text);

            List<int> bits = NumeralSystems.ConvertDec2Bin(d);

            string s = "";
            foreach (int b in bits) {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Bin2Dec_check.Text = s;
        }

        // Dec2Oct, Oct2Dec
        private void btn_ConvertDec2Oct_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(txt_Decimal2.Text);

            List<int> octs = NumeralSystems.ConvertDec2Oct(d);

            string s = "";
            foreach (int o in octs) {
                s += o.ToString(); // s = s + o.ToString()
            }
            lbl_Dec2Oct_result.Text = s;
        }

        private void btn_Dec2Oct_check_Click(object sender, EventArgs e) {
            List<int> octs = new List<int>();
            int length = lbl_Dec2Oct_result.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = lbl_Dec2Oct_result.Text[i]; // ASCII code
                octs.Add((int)ascii - '0'); // converts de 48-55 to 0-7
            }
            octs.Reverse(); // the list is inverted

            int d = NumeralSystems.ConvertOct2Dec(octs);

            lbl_Dec2Oct_check.Text = d.ToString();
        }

        private void btn_ConvertOct2Dec_Click(object sender, EventArgs e) {
            List<int> octs = new List<int>();
            int length = txt_Octal.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Octal.Text[i]; // ASCII code
                octs.Add((int)ascii - '0'); // converts de 48-55 to 0-7
            }
            octs.Reverse(); // the list is inverted

            int d = NumeralSystems.ConvertOct2Dec(octs);

            lbl_Oct2Dec_result.Text = d.ToString();
        }

        private void btn_Oct2Dec_check_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(lbl_Oct2Dec_result.Text);

            List<int> octs = NumeralSystems.ConvertDec2Oct(d);

            string s = "";
            foreach (int o in octs) {
                s += o.ToString(); // s = s + b.ToString()
            }
            lbl_Oct2Dec_check.Text = s;
        }

        // Dec2Hex, Hex2Dec
        private void btn_ConvertDec2Hex_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(txt_Decimal3.Text);

            List<int> hexs = NumeralSystems.ConvertDec2Hex(d);

            string s = "";
            foreach (int h in hexs) {
                if (h < 10) {
                    s += h.ToString(); // s = s + o.ToString()
                } else {
                    s += (char)((h - 10) + 'A');
                }
            }
            lbl_Dec2Hex_result.Text = s;
        }
        private void btn_Dec2Hex_check_Click(object sender, EventArgs e) {
            List<int> hexs = new List<int>();
            int length = lbl_Dec2Hex_result.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = lbl_Dec2Hex_result.Text[i]; // código ASCII
                if (ascii < 'A') { // ASCII: numbers are before letters, 'A' is 65
                    hexs.Add((int)ascii - '0'); // converter de 48-57 to '0' to '9'
                } else {
                    hexs.Add((int)ascii - 'A' + 10); // converter de 65-70 to 'A' to 'F'
                }
            }
            hexs.Reverse(); // the list is inverted

            int d = NumeralSystems.ConvertHex2Dec(hexs);

            lbl_Dec2Hex_check.Text = d.ToString();
        }
        private void btn_ConvertHex2Dec_Click(object sender, EventArgs e) {
            List<int> hexs = new List<int>();
            int length = txt_Hexadecimal.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Hexadecimal.Text[i]; // ASCII code
                if (ascii < 'A') { // ASCII: numbers are before letters, 'A' is 65
                    hexs.Add((int)ascii - '0'); // converter de 48-57 to '0' to '9'
                } else {
                    hexs.Add((int)ascii - 'A' + 10); // converter de 65-70 to 'A' to 'F'
                }
            }
            hexs.Reverse(); // the list is inverted

            int d = NumeralSystems.ConvertHex2Dec(hexs);

            lbl_Hex2Dec_result.Text = d.ToString();
        }

        private void btn_Hex2Dec_check_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(lbl_Hex2Dec_result.Text);

            List<int> hexs = NumeralSystems.ConvertDec2Hex(d);

            string s = "";
            foreach (int h in hexs) {
                if (h < 10) {
                    s += h.ToString(); // s = s + o.ToString()
                } else {
                    s += (char)((h - 10) + 'A');
                }
            }
            lbl_Hex2Dec_check.Text = s;
        }
    }
}
