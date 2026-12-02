//using System.Diagnostics.Eventing.Reader;
using System.ComponentModel;
// pt-PT
using System.Globalization;
using System.Threading;

namespace NumeralSystems {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();

            string language = Properties.Settings.Default.Language;
            Thread.CurrentThread.CurrentUICulture =
                new CultureInfo(language);
            cmb_Language.SelectedIndex =
                language == "pt-PT" ? 1 : 0;
        }
        private void Form1_Load(object sender, EventArgs e) {
            SetTabOrder();
            txt_Decimal.Focus();
        }

        // Issue 1 — Invalid input handling
        private bool TryGetDecimal(TextBox textBox, out int value) {
            if (int.TryParse(textBox.Text, out value) && value >= 0)
                return true;

            string message = Properties.Settings.Default.Language == "pt-PT"
                ? "Introduza um número inteiro válido entre 0 e 2147483647."
                : "Enter a valid integer between 0 and 2147483647.";

            string title = Properties.Settings.Default.Language == "pt-PT"
                ? "Valor inválido"
                : "Invalid value";

            MessageBox.Show(message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

            textBox.Focus();
            textBox.SelectAll();

            return false;
        }

        // Issue 2 — Invalid digits are accepted
        private bool TryGetDigits(TextBox textBox, int numberBase, out List<int> digits) {
            digits = new List<int>();

            string input = textBox.Text.Trim().ToUpperInvariant();

            if (input.Length > 0) {
                foreach (char c in input) {
                    int digit;

                    if (c >= '0' && c <= '9')
                        digit = c - '0';
                    else if (c >= 'A' && c <= 'F')
                        digit = c - 'A' + 10;
                    else
                        digit = -1;

                    if (digit < 0 || digit >= numberBase) {
                        digits.Clear();
                        break;
                    }

                    digits.Add(digit);
                }
            }

            if (digits.Count > 0) {
                // Existing conversion methods expect reversed digits.
                digits.Reverse();
                return true;
            }

            string baseName = numberBase switch {
                2 => "binary",
                8 => "octal",
                16 => "hexadecimal",
                _ => "numeral"
            };

            string message = Properties.Settings.Default.Language == "pt-PT"
                ? $"Introduza um número válido na base {numberBase}."
                : $"Enter a valid {baseName} number.";

            string title = Properties.Settings.Default.Language == "pt-PT"
                ? "Valor inválido"
                : "Invalid value";

            MessageBox.Show(message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

            textBox.Focus();
            textBox.SelectAll();

            return false;
        }
        //Issue 3 — Numeric range and overflow
        private bool TryConvertToDecimal(TextBox textBox, int numberBase, out int value) {
            value = 0;

            if (!TryGetDigits(textBox, numberBase, out List<int> digits))
                return false;

            try {
                value = numberBase switch {
                    2 => NumeralSystems.ConvertBin2Dec(digits),
                    8 => NumeralSystems.ConvertOct2Dec(digits),
                    16 => NumeralSystems.ConvertHex2Dec(digits),
                    _ => throw new ArgumentOutOfRangeException(nameof(numberBase))
                };

                return true;
            } catch (OverflowException) {
                string message = Properties.Settings.Default.Language == "pt-PT"
                    ? "O número excede o valor máximo permitido (2147483647)."
                    : "The number exceeds the maximum allowed value (2147483647).";

                string title = Properties.Settings.Default.Language == "pt-PT"
                    ? "Número demasiado grande"
                    : "Number too large";

                MessageBox.Show(message, title,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                textBox.Focus();
                textBox.SelectAll();

                return false;
            }
        }

        // Dec2Bin, Bin2Dec
        private void btn_ConvertDec2Bin_Click(object sender, EventArgs e) {
            //int d = Convert.ToInt32(txt_Decimal.Text);
            lbl_Dec2Bin_result.Text = "";
            lbl_Dec2Bin_check.Text = "";
            if (!TryGetDecimal(txt_Decimal, out int d))
                return;

            List<int> bits = NumeralSystems.ConvertDec2Bin(d);

            /*string s = "";
            foreach (int b in bits) {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Dec2Bin_result.Text = s;*/
            lbl_Dec2Bin_result.Text = string.Concat(bits);
        }

        private void btn_Dec2Bin2_check_Click(object sender, EventArgs e) {
            if (lbl_Dec2Bin_result.Text == "") return;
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
            /*List<int> bits = new List<int>();
            int length = txt_Binario.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Binario.Text[i]; // ASCII code
                bits.Add((int)ascii - '0'); // converts de 48,49 to 0,1
            }
            bits.Reverse(); // the list is inverted*/
            /*if (!TryGetDigits(txt_Binario, 2, out List<int> bits))
                return;*/
            lbl_Bin2Dec_result.Text = "";
            lbl_Bin2Dec_check.Text = "";
            if (!TryConvertToDecimal(txt_Binario, 2, out int d))
                return;

            lbl_Bin2Dec_result.Text = d.ToString();
        }

        private void btn_Bin2Dec_check_Click(object sender, EventArgs e) {
            //int d = Convert.ToInt32(lbl_Bin2Dec_result.Text);
            if (!int.TryParse(lbl_Bin2Dec_result.Text, out int d))
                return;

            List<int> bits = NumeralSystems.ConvertDec2Bin(d);

            string s = "";
            foreach (int b in bits) {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Bin2Dec_check.Text = s;
        }

        // Dec2Oct, Oct2Dec
        private void btn_ConvertDec2Oct_Click(object sender, EventArgs e) {
            //int d = Convert.ToInt32(txt_Decimal2.Text);
            lbl_Dec2Oct_result.Text = "";
            lbl_Dec2Oct_check.Text = "";
            if (!TryGetDecimal(txt_Decimal2, out int d))
                return;

            List<int> octs = NumeralSystems.ConvertDec2Oct(d);

            /*string s = "";
            foreach (int o in octs) {
                s += o.ToString(); // s = s + o.ToString()
            }
            lbl_Dec2Oct_result.Text = s;*/
            lbl_Dec2Oct_result.Text = string.Concat(octs);
        }

        private void btn_Dec2Oct_check_Click(object sender, EventArgs e) {
            if (lbl_Dec2Oct_result.Text == "") return;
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
            /*List<int> octs = new List<int>();
            int length = txt_Octal.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Octal.Text[i]; // ASCII code
                octs.Add((int)ascii - '0'); // converts de 48-55 to 0-7
            }
            octs.Reverse(); // the list is inverted*/
            /*if (!TryGetDigits(txt_Octal, 8, out List<int> octs))
                return;*/
            lbl_Oct2Dec_result.Text = "";
            lbl_Oct2Dec_check.Text = "";
            if (!TryConvertToDecimal(txt_Octal, 8, out int d))
                return;

            lbl_Oct2Dec_result.Text = d.ToString();
        }

        private void btn_Oct2Dec_check_Click(object sender, EventArgs e) {
            //int d = Convert.ToInt32(lbl_Oct2Dec_result.Text);
            if (!int.TryParse(lbl_Oct2Dec_result.Text, out int d))
                return;

            List<int> octs = NumeralSystems.ConvertDec2Oct(d);

            string s = "";
            foreach (int o in octs) {
                s += o.ToString(); // s = s + b.ToString()
            }
            lbl_Oct2Dec_check.Text = s;
        }

        // Dec2Hex, Hex2Dec

        // Issue 5 — Code Cleanup and Readability
        // 3. Replace repeated string concatenation
        private static string FormatHexDigits(List<int> digits) {
            return string.Concat(digits.Select(
                d => d < 10
                    ? d.ToString()
                    : ((char)('A' + d - 10)).ToString()));
        }

        private void btn_ConvertDec2Hex_Click(object sender, EventArgs e) {
            //int d = Convert.ToInt32(txt_Decimal3.Text);
            lbl_Dec2Hex_result.Text = "";
            lbl_Dec2Hex_check.Text = "";
            if (!TryGetDecimal(txt_Decimal3, out int d))
                return;

            List<int> hexs = NumeralSystems.ConvertDec2Hex(d);

            /*string s = "";
            foreach (int h in hexs) {
                if (h < 10) {
                    s += h.ToString(); // s = s + o.ToString()
                } else {
                    s += (char)((h - 10) + 'A');
                }
            }
            lbl_Dec2Hex_result.Text = s;*/
            lbl_Dec2Hex_result.Text = FormatHexDigits(hexs);
        }
        private void btn_Dec2Hex_check_Click(object sender, EventArgs e) {
            if (lbl_Dec2Hex_result.Text == "") return;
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
            /*List<int> hexs = new List<int>();
            int length = txt_Hexadecimal.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Hexadecimal.Text[i]; // ASCII code
                if (ascii < 'A') { // ASCII: numbers are before letters, 'A' is 65
                    hexs.Add((int)ascii - '0'); // converter de 48-57 to '0' to '9'
                } else {
                    hexs.Add((int)ascii - 'A' + 10); // converter de 65-70 to 'A' to 'F'
                }
            }
            hexs.Reverse(); // the list is inverted*/
            /*if (!TryGetDigits(txt_Hexadecimal, 16, out List<int> hexs))
                return;*/
            lbl_Hex2Dec_result.Text = "";
            lbl_Hex2Dec_check.Text = "";
            if (!TryConvertToDecimal(txt_Hexadecimal, 16, out int d))
                return;

            lbl_Hex2Dec_result.Text = d.ToString();
        }

        private void btn_Hex2Dec_check_Click(object sender, EventArgs e) {
            //int d = Convert.ToInt32(lbl_Hex2Dec_result.Text);
            if (!int.TryParse(lbl_Hex2Dec_result.Text, out int d))
                return;

            List<int> hexs = NumeralSystems.ConvertDec2Hex(d);

            /*string s = "";
            foreach (int h in hexs) {
                if (h < 10) {
                    s += h.ToString(); // s = s + o.ToString()
                } else {
                    s += (char)((h - 10) + 'A');
                }
            }
            lbl_Hex2Dec_check.Text = s;*/
            lbl_Hex2Dec_check.Text = FormatHexDigits(hexs);
        }
        
        // Localization: en/pt-PT
        private void ChangeLanguage(string language) {
            CultureInfo culture = new CultureInfo(language);

            Thread.CurrentThread.CurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;

            ComponentResourceManager resources =
                new ComponentResourceManager(typeof(Form1));

            ApplyResources(this, resources, culture);
        }
        private void ApplyResources(Control control,
                ComponentResourceManager resources,
                CultureInfo culture) {
            resources.ApplyResources(control, control.Name, culture);

            foreach (Control child in control.Controls)
                ApplyResources(child, resources, culture);
        }
        private void cmb_Language_SelectedIndexChanged(object sender, EventArgs e) {
            txt_Decimal.Focus(); 
            
            string language = cmb_Language.SelectedIndex == 0
                ? "en"
                : "pt-PT";
            if (Properties.Settings.Default.Language == language)
                return;

            ChangeLanguage(language);
            Properties.Settings.Default.Language = language;
            Properties.Settings.Default.Save();
        }

        // tab order for all objects
        void SetTabOrder() {
            System.Diagnostics.Debug.WriteLine("SetTabOrder executed!");

            txt_Decimal.TabIndex = 101;
            btn_ConvertDec2Bin.TabIndex = 102;
            btn_Dec2Bin2_check.TabIndex = 103;

            txt_Binario.TabIndex = 201;
            btn_ConvertBin2Dec.TabIndex = 202;
            btn_Bin2Dec_check.TabIndex = 203;

            txt_Decimal2.TabIndex = 301;
            btn_ConvertDec2Oct.TabIndex = 302;
            btn_Dec2Oct_check.TabIndex = 303;

            txt_Octal.TabIndex = 401;
            btn_ConvertOct2Dec.TabIndex = 402;
            btn_Oct2Dec_check.TabIndex = 403;

            txt_Decimal3.TabIndex = 501;
            btn_ConvertDec2Hex.TabIndex = 502;
            btn_Dec2Hex_check.TabIndex = 503;

            txt_Hexadecimal.TabIndex = 601;
            btn_ConvertHex2Dec.TabIndex = 602;
            btn_Hex2Dec_check.TabIndex = 603;

            cmb_Language.TabIndex = 701;
        }

    }
}
