namespace NumericSystems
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

            List<int> bits = NumericSystems.ConvertDec2Bin(d);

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
                char ascii = lbl_Dec2Bin_result.Text[i]; // código ASCII
                bits.Add((int)ascii - '0'); // converter de 48/49 to 0/1
            }
            bits.Reverse(); // a lista está invertida!

            int d = NumericSystems.ConvertBin2Dec(bits);

            lbl_Dec2Bin_check.Text = d.ToString();
        }

        private void btn_ConvertBin2Dec_Click(object sender, EventArgs e) {
            List<int> bits = new List<int>();
            int length = txt_Binario.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Binario.Text[i]; // código ASCII
                bits.Add((int)ascii - '0'); // converter de 48/49 to 0/1
            }
            bits.Reverse(); // a lista está invertida!

            int d = NumericSystems.ConvertBin2Dec(bits);

            lbl_Bin2Dec_result.Text = d.ToString();
        }

        private void btn_Bin2Dec_check_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(lbl_Bin2Dec_result.Text);

            List<int> bits = NumericSystems.ConvertDec2Bin(d);

            string s = "";
            foreach (int b in bits) {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Bin2Dec_check.Text = s;
        }

        // Dec2Oct, Oct2Dec
        private void btn_ConvertDec2Oct_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(txt_Decimal2.Text);

            List<int> octs = NumericSystems.ConvertDec2Oct(d);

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
                char ascii = lbl_Dec2Oct_result.Text[i]; // código ASCII
                octs.Add((int)ascii - '0'); // converter de 48/49 to 0/1
            }
            octs.Reverse(); // a lista está invertida!

            int d = NumericSystems.ConvertOct2Dec(octs);

            lbl_Dec2Oct_check.Text = d.ToString();
        }

        private void btn_ConvertOct2Dec_Click(object sender, EventArgs e) {
            List<int> octs = new List<int>();
            int length = txt_Octal.Text.Length;
            for (int i = 0; i < length; i++) {
                char ascii = txt_Octal.Text[i]; // código ASCII
                octs.Add((int)ascii - '0'); // converter de 48/49 to 0/1
            }
            octs.Reverse(); // a lista está invertida!

            int d = NumericSystems.ConvertOct2Dec(octs);

            lbl_Oct2Dec_result.Text = d.ToString();
        }

        private void btn_Oct2Dec_check_Click(object sender, EventArgs e) {
            int d = Convert.ToInt32(lbl_Oct2Dec_result.Text);

            List<int> octs = NumericSystems.ConvertDec2Oct(d);

            string s = "";
            foreach (int o in octs) {
                s += o.ToString(); // s = s + b.ToString()
            }
            lbl_Oct2Dec_check.Text = s;
        }
    }
}
