namespace NumericSystems
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_ConvertDec2Bin_Click(object sender, EventArgs e)
        {
            int d = Convert.ToInt16(txt_Decimal.Text);

            List<int> bits = NumericSystems.ConvertDec2Bin(d);

            string s = "";
            foreach (int b in bits)
            {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Dec2Bin_result.Text = s;
        }

        private void btn_Dec2Bin2_check_Click(object sender, EventArgs e)
        {
            List<int> bits = new List<int>();
            int length = lbl_Dec2Bin_result.Text.Length;
            for (int i = 0; i < length; i++)
            {
                char ascii = lbl_Dec2Bin_result.Text[i]; // código ASCII
                bits.Add((int)ascii - '0'); // converter de 48/49 to 0/1
            }
            bits.Reverse(); // a lista está invertida!

            int d = NumericSystems.ConvertBin2Dec(bits);

            lbl_Dec2Bin_check.Text = d.ToString();
        }

        private void btn_ConvertBin2Dec_Click(object sender, EventArgs e)
        {
            List<int> bits = new List<int>();
            int length = txt_Binario.Text.Length;
            for (int i = 0; i < length; i++)
            {
                char ascii = txt_Binario.Text[i]; // código ASCII
                bits.Add((int)ascii - '0'); // converter de 48/49 to 0/1
            }
            bits.Reverse(); // a lista está invertida!

            int d = NumericSystems.ConvertBin2Dec(bits);

            lbl_Bin2Dec_result.Text = d.ToString();
        }

        private void btn_Bin2Dec_check_Click(object sender, EventArgs e)
        {
            int d = Convert.ToInt16(lbl_Bin2Dec_result.Text);

            List<int> bits = NumericSystems.ConvertDec2Bin(d);

            string s = "";
            foreach (int b in bits)
            {
                s += b.ToString(); // s = s + b.ToString()
            }
            lbl_Bin2Dec_check.Text = s;
        }
    }
}
