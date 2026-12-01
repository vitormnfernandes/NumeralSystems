namespace NumeralSystems
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            lbl_Title = new Label();
            lbl_Dec2Bin = new Label();
            txt_Decimal = new TextBox();
            btn_ConvertDec2Bin = new Button();
            lbl_Dec2Bin_result = new Label();
            btn_ConvertBin2Dec = new Button();
            lbl_Dec2Bin_check = new Label();
            txt_Binario = new TextBox();
            lbl_Bin2Dec_result = new Label();
            btn_Bin2Dec_check = new Button();
            lbl_Bin2Dec_check = new Label();
            btn_Dec2Bin2_check = new Button();
            btn_Dec2Oct_check = new Button();
            lbl_Oct2Dec_check = new Label();
            btn_Oct2Dec_check = new Button();
            lbl_Oct2Dec_result = new Label();
            txt_Octal = new TextBox();
            lbl_Dec2Oct_check = new Label();
            btn_ConvertOct2Dec = new Button();
            lbl_Dec2Oct_result = new Label();
            btn_ConvertDec2Oct = new Button();
            txt_Decimal2 = new TextBox();
            SuspendLayout();
            // 
            // lbl_Title
            // 
            lbl_Title.AutoSize = true;
            lbl_Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbl_Title.Location = new Point(12, 9);
            lbl_Title.Name = "lbl_Title";
            lbl_Title.Size = new Size(465, 21);
            lbl_Title.TabIndex = 0;
            lbl_Title.Text = "NumeralSystems (Conversão entre Sistemas de Numeração)";
            // 
            // lbl_Dec2Bin
            // 
            lbl_Dec2Bin.AutoSize = true;
            lbl_Dec2Bin.Location = new Point(12, 44);
            lbl_Dec2Bin.Name = "lbl_Dec2Bin";
            lbl_Dec2Bin.Size = new Size(176, 15);
            lbl_Dec2Bin.TabIndex = 1;
            lbl_Dec2Bin.Text = "Conversão de Decimal ⮂ Binário";
            // 
            // txt_Decimal
            // 
            txt_Decimal.Font = new Font("Segoe UI", 9F);
            txt_Decimal.Location = new Point(12, 72);
            txt_Decimal.Name = "txt_Decimal";
            txt_Decimal.Size = new Size(100, 23);
            txt_Decimal.TabIndex = 2;
            txt_Decimal.TextAlign = HorizontalAlignment.Right;
            // 
            // btn_ConvertDec2Bin
            // 
            btn_ConvertDec2Bin.Location = new Point(118, 72);
            btn_ConvertDec2Bin.Name = "btn_ConvertDec2Bin";
            btn_ConvertDec2Bin.Size = new Size(118, 23);
            btn_ConvertDec2Bin.TabIndex = 3;
            btn_ConvertDec2Bin.Text = "Convert Dec -> Bin";
            btn_ConvertDec2Bin.UseVisualStyleBackColor = true;
            btn_ConvertDec2Bin.Click += btn_ConvertDec2Bin_Click;
            // 
            // lbl_Dec2Bin_result
            // 
            lbl_Dec2Bin_result.BorderStyle = BorderStyle.FixedSingle;
            lbl_Dec2Bin_result.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Dec2Bin_result.Location = new Point(242, 72);
            lbl_Dec2Bin_result.Name = "lbl_Dec2Bin_result";
            lbl_Dec2Bin_result.Size = new Size(100, 23);
            lbl_Dec2Bin_result.TabIndex = 4;
            lbl_Dec2Bin_result.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_ConvertBin2Dec
            // 
            btn_ConvertBin2Dec.Location = new Point(118, 101);
            btn_ConvertBin2Dec.Name = "btn_ConvertBin2Dec";
            btn_ConvertBin2Dec.Size = new Size(118, 23);
            btn_ConvertBin2Dec.TabIndex = 8;
            btn_ConvertBin2Dec.Text = "Convert Bin -> Dec";
            btn_ConvertBin2Dec.UseVisualStyleBackColor = true;
            btn_ConvertBin2Dec.Click += btn_ConvertBin2Dec_Click;
            // 
            // lbl_Dec2Bin_check
            // 
            lbl_Dec2Bin_check.BorderStyle = BorderStyle.FixedSingle;
            lbl_Dec2Bin_check.Font = new Font("Segoe UI", 9F);
            lbl_Dec2Bin_check.Location = new Point(418, 73);
            lbl_Dec2Bin_check.Name = "lbl_Dec2Bin_check";
            lbl_Dec2Bin_check.Size = new Size(100, 23);
            lbl_Dec2Bin_check.TabIndex = 6;
            lbl_Dec2Bin_check.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_Binario
            // 
            txt_Binario.Font = new Font("Courier New", 9F);
            txt_Binario.Location = new Point(12, 103);
            txt_Binario.Name = "txt_Binario";
            txt_Binario.Size = new Size(100, 21);
            txt_Binario.TabIndex = 7;
            txt_Binario.TextAlign = HorizontalAlignment.Right;
            // 
            // lbl_Bin2Dec_result
            // 
            lbl_Bin2Dec_result.BorderStyle = BorderStyle.FixedSingle;
            lbl_Bin2Dec_result.Font = new Font("Segoe UI", 9F);
            lbl_Bin2Dec_result.Location = new Point(242, 101);
            lbl_Bin2Dec_result.Name = "lbl_Bin2Dec_result";
            lbl_Bin2Dec_result.Size = new Size(100, 23);
            lbl_Bin2Dec_result.TabIndex = 9;
            lbl_Bin2Dec_result.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_Bin2Dec_check
            // 
            btn_Bin2Dec_check.Location = new Point(348, 101);
            btn_Bin2Dec_check.Name = "btn_Bin2Dec_check";
            btn_Bin2Dec_check.Size = new Size(64, 23);
            btn_Bin2Dec_check.TabIndex = 10;
            btn_Bin2Dec_check.Text = "Verificar";
            btn_Bin2Dec_check.UseVisualStyleBackColor = true;
            btn_Bin2Dec_check.Click += btn_Bin2Dec_check_Click;
            // 
            // lbl_Bin2Dec_check
            // 
            lbl_Bin2Dec_check.BorderStyle = BorderStyle.FixedSingle;
            lbl_Bin2Dec_check.Font = new Font("Segoe UI", 9F);
            lbl_Bin2Dec_check.Location = new Point(418, 101);
            lbl_Bin2Dec_check.Name = "lbl_Bin2Dec_check";
            lbl_Bin2Dec_check.Size = new Size(100, 23);
            lbl_Bin2Dec_check.TabIndex = 11;
            lbl_Bin2Dec_check.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_Dec2Bin2_check
            // 
            btn_Dec2Bin2_check.Location = new Point(348, 72);
            btn_Dec2Bin2_check.Name = "btn_Dec2Bin2_check";
            btn_Dec2Bin2_check.Size = new Size(64, 23);
            btn_Dec2Bin2_check.TabIndex = 12;
            btn_Dec2Bin2_check.Text = "Verificar";
            btn_Dec2Bin2_check.UseVisualStyleBackColor = true;
            btn_Dec2Bin2_check.Click += btn_Dec2Bin2_check_Click;
            // 
            // btn_Dec2Oct_check
            // 
            btn_Dec2Oct_check.Location = new Point(348, 130);
            btn_Dec2Oct_check.Name = "btn_Dec2Oct_check";
            btn_Dec2Oct_check.Size = new Size(64, 23);
            btn_Dec2Oct_check.TabIndex = 22;
            btn_Dec2Oct_check.Text = "Verificar";
            btn_Dec2Oct_check.UseVisualStyleBackColor = true;
            btn_Dec2Oct_check.Click += btn_Dec2Oct_check_Click;
            // 
            // lbl_Oct2Dec_check
            // 
            lbl_Oct2Dec_check.BorderStyle = BorderStyle.FixedSingle;
            lbl_Oct2Dec_check.Font = new Font("Segoe UI", 9F);
            lbl_Oct2Dec_check.Location = new Point(418, 160);
            lbl_Oct2Dec_check.Name = "lbl_Oct2Dec_check";
            lbl_Oct2Dec_check.Size = new Size(100, 23);
            lbl_Oct2Dec_check.TabIndex = 21;
            lbl_Oct2Dec_check.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_Oct2Dec_check
            // 
            btn_Oct2Dec_check.Location = new Point(348, 160);
            btn_Oct2Dec_check.Name = "btn_Oct2Dec_check";
            btn_Oct2Dec_check.Size = new Size(64, 23);
            btn_Oct2Dec_check.TabIndex = 20;
            btn_Oct2Dec_check.Text = "Verificar";
            btn_Oct2Dec_check.UseVisualStyleBackColor = true;
            btn_Oct2Dec_check.Click += btn_Oct2Dec_check_Click;
            // 
            // lbl_Oct2Dec_result
            // 
            lbl_Oct2Dec_result.BorderStyle = BorderStyle.FixedSingle;
            lbl_Oct2Dec_result.Font = new Font("Segoe UI", 9F);
            lbl_Oct2Dec_result.Location = new Point(242, 160);
            lbl_Oct2Dec_result.Name = "lbl_Oct2Dec_result";
            lbl_Oct2Dec_result.Size = new Size(100, 23);
            lbl_Oct2Dec_result.TabIndex = 19;
            lbl_Oct2Dec_result.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_Octal
            // 
            txt_Octal.Font = new Font("Courier New", 9F);
            txt_Octal.Location = new Point(12, 162);
            txt_Octal.Name = "txt_Octal";
            txt_Octal.Size = new Size(100, 21);
            txt_Octal.TabIndex = 17;
            txt_Octal.TextAlign = HorizontalAlignment.Right;
            // 
            // lbl_Dec2Oct_check
            // 
            lbl_Dec2Oct_check.BorderStyle = BorderStyle.FixedSingle;
            lbl_Dec2Oct_check.Font = new Font("Segoe UI", 9F);
            lbl_Dec2Oct_check.Location = new Point(418, 131);
            lbl_Dec2Oct_check.Name = "lbl_Dec2Oct_check";
            lbl_Dec2Oct_check.Size = new Size(100, 23);
            lbl_Dec2Oct_check.TabIndex = 16;
            lbl_Dec2Oct_check.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_ConvertOct2Dec
            // 
            btn_ConvertOct2Dec.Location = new Point(118, 160);
            btn_ConvertOct2Dec.Name = "btn_ConvertOct2Dec";
            btn_ConvertOct2Dec.Size = new Size(118, 23);
            btn_ConvertOct2Dec.TabIndex = 18;
            btn_ConvertOct2Dec.Text = "Convert Oct -> Dec";
            btn_ConvertOct2Dec.UseVisualStyleBackColor = true;
            btn_ConvertOct2Dec.Click += btn_ConvertOct2Dec_Click;
            // 
            // lbl_Dec2Oct_result
            // 
            lbl_Dec2Oct_result.BorderStyle = BorderStyle.FixedSingle;
            lbl_Dec2Oct_result.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_Dec2Oct_result.Location = new Point(242, 131);
            lbl_Dec2Oct_result.Name = "lbl_Dec2Oct_result";
            lbl_Dec2Oct_result.Size = new Size(100, 23);
            lbl_Dec2Oct_result.TabIndex = 15;
            lbl_Dec2Oct_result.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_ConvertDec2Oct
            // 
            btn_ConvertDec2Oct.Location = new Point(118, 131);
            btn_ConvertDec2Oct.Name = "btn_ConvertDec2Oct";
            btn_ConvertDec2Oct.Size = new Size(118, 23);
            btn_ConvertDec2Oct.TabIndex = 14;
            btn_ConvertDec2Oct.Text = "Convert Dec -> Oct";
            btn_ConvertDec2Oct.UseVisualStyleBackColor = true;
            btn_ConvertDec2Oct.Click += btn_ConvertDec2Oct_Click;
            // 
            // txt_Decimal2
            // 
            txt_Decimal2.Font = new Font("Segoe UI", 9F);
            txt_Decimal2.Location = new Point(12, 131);
            txt_Decimal2.Name = "txt_Decimal2";
            txt_Decimal2.Size = new Size(100, 23);
            txt_Decimal2.TabIndex = 13;
            txt_Decimal2.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 253);
            Controls.Add(btn_Dec2Oct_check);
            Controls.Add(lbl_Oct2Dec_check);
            Controls.Add(btn_Oct2Dec_check);
            Controls.Add(lbl_Oct2Dec_result);
            Controls.Add(txt_Octal);
            Controls.Add(lbl_Dec2Oct_check);
            Controls.Add(btn_ConvertOct2Dec);
            Controls.Add(lbl_Dec2Oct_result);
            Controls.Add(btn_ConvertDec2Oct);
            Controls.Add(txt_Decimal2);
            Controls.Add(btn_Dec2Bin2_check);
            Controls.Add(lbl_Bin2Dec_check);
            Controls.Add(btn_Bin2Dec_check);
            Controls.Add(lbl_Bin2Dec_result);
            Controls.Add(txt_Binario);
            Controls.Add(lbl_Dec2Bin_check);
            Controls.Add(btn_ConvertBin2Dec);
            Controls.Add(lbl_Dec2Bin_result);
            Controls.Add(btn_ConvertDec2Bin);
            Controls.Add(txt_Decimal);
            Controls.Add(lbl_Dec2Bin);
            Controls.Add(lbl_Title);
            Name = "Form1";
            Text = "NumeralSystems";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Title;
        private Label lbl_Dec2Bin;
        private TextBox txt_Decimal;
        private Button btn_ConvertDec2Bin;
        private Label lbl_Dec2Bin_result;
        private Button btn_ConvertBin2Dec;
        private Label lbl_Dec2Bin_check;
        private TextBox txt_Binario;
        private Label lbl_Bin2Dec_result;
        private Button btn_Bin2Dec_check;
        private Label lbl_Bin2Dec_check;
        private Button btn_Dec2Bin2_check;
        private Button btn_Dec2Oct_check;
        private Label lbl_Oct2Dec_check;
        private Button btn_Oct2Dec_check;
        private Label lbl_Oct2Dec_result;
        private TextBox txt_Octal;
        private Label lbl_Dec2Oct_check;
        private Button btn_ConvertOct2Dec;
        private Label lbl_Dec2Oct_result;
        private Button btn_ConvertDec2Oct;
        private TextBox txt_Decimal2;
    }
}
