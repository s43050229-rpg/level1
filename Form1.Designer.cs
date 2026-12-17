namespace level1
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
        private void InitializeComponent()
        {
            rdoM = new RadioButton();
            rdoL = new RadioButton();
            btnCalc = new Button();
            lb1Total = new Label();
            chkp = new CheckBox();
            chkC = new CheckBox();
            chkPudd = new CheckBox();
            txtPay = new TextBox();
            btnCalb = new Button();
            lblChange = new Label();
            SuspendLayout();
            // 
            // rdoM
            // 
            rdoM.AutoSize = true;
            rdoM.Location = new Point(197, 116);
            rdoM.Name = "rdoM";
            rdoM.Size = new Size(81, 19);
            rdoM.TabIndex = 8;
            rdoM.TabStop = true;
            rdoM.Text = "中杯 40 元";
            rdoM.UseVisualStyleBackColor = true;
            // 
            // rdoL
            // 
            rdoL.AutoSize = true;
            rdoL.Location = new Point(298, 116);
            rdoL.Name = "rdoL";
            rdoL.Size = new Size(81, 19);
            rdoL.TabIndex = 1;
            rdoL.TabStop = true;
            rdoL.Text = "大杯 50 元";
            rdoL.UseVisualStyleBackColor = true;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(337, 216);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(75, 23);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "計算總價";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lb1Total
            // 
            lb1Total.AutoSize = true;
            lb1Total.Location = new Point(347, 258);
            lb1Total.Name = "lb1Total";
            lb1Total.Size = new Size(43, 15);
            lb1Total.TabIndex = 3;
            lb1Total.Text = "總價：";
            lb1Total.Click += lb1Total_Click;
            // 
            // chkp
            // 
            chkp.AutoSize = true;
            chkp.Location = new Point(197, 141);
            chkp.Name = "chkp";
            chkp.Size = new Size(76, 19);
            chkp.TabIndex = 4;
            chkp.Text = "珍珠10元";
            chkp.UseVisualStyleBackColor = true;
            // 
            // chkC
            // 
            chkC.AutoSize = true;
            chkC.Location = new Point(197, 166);
            chkC.Name = "chkC";
            chkC.Size = new Size(76, 19);
            chkC.TabIndex = 5;
            chkC.Text = "椰果10元";
            chkC.UseVisualStyleBackColor = true;
            // 
            // chkPudd
            // 
            chkPudd.AutoSize = true;
            chkPudd.Location = new Point(197, 191);
            chkPudd.Name = "chkPudd";
            chkPudd.Size = new Size(76, 19);
            chkPudd.TabIndex = 6;
            chkPudd.Text = "布丁15元";
            chkPudd.UseVisualStyleBackColor = true;
            // 
            // txtPay
            // 
            txtPay.Location = new Point(197, 216);
            txtPay.Name = "txtPay";
            txtPay.Size = new Size(100, 23);
            txtPay.TabIndex = 7;
            txtPay.TextChanged += textBox1_TextChanged;
            // 
            // btnCalb
            // 
            btnCalb.Location = new Point(203, 254);
            btnCalb.Name = "btnCalb";
            btnCalb.Size = new Size(75, 23);
            btnCalb.TabIndex = 0;
            btnCalb.Text = "計算找錢";
            btnCalb.UseVisualStyleBackColor = true;
            btnCalb.Click += btnCalb_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(477, 258);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(43, 15);
            lblChange.TabIndex = 9;
            lblChange.Text = "找錢：";
            lblChange.Click += lblChange_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblChange);
            Controls.Add(btnCalb);
            Controls.Add(txtPay);
            Controls.Add(chkPudd);
            Controls.Add(chkC);
            Controls.Add(chkp);
            Controls.Add(lb1Total);
            Controls.Add(btnCalc);
            Controls.Add(rdoL);
            Controls.Add(rdoM);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoM;
        private RadioButton rdoL;
        private Button btnCalc;
        private Label lb1Total;
        private CheckBox chkp;
        private CheckBox chkC;
        private CheckBox chkPudd;
        private TextBox txtPay;
        private Button btnCalb;
        private Label lblChange;
    }
}
