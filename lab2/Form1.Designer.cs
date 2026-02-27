namespace lab2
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
            txtArrayInput = new TextBox();
            btnCalculateFactorial = new Button();
            labelFactorialResult = new Label();
            btnCalculateSum = new Button();
            textBox1 = new TextBox();
            lblSumResult = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(182, 341);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(150, 31);
            txtArrayInput.TabIndex = 0;
            txtArrayInput.TextChanged += txtArrayInput_TextChanged;
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(182, 78);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(143, 34);
            btnCalculateFactorial.TabIndex = 1;
            btnCalculateFactorial.Text = "Calculate";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click;
            // 
            // labelFactorialResult
            // 
            labelFactorialResult.AutoSize = true;
            labelFactorialResult.Location = new Point(38, 130);
            labelFactorialResult.Name = "labelFactorialResult";
            labelFactorialResult.Size = new Size(129, 25);
            labelFactorialResult.TabIndex = 2;
            labelFactorialResult.Text = "Factorial Result";
            labelFactorialResult.Click += labelFactorialResult_Click;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(182, 292);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(143, 34);
            btnCalculateSum.TabIndex = 3;
            btnCalculateSum.Text = "Calculate Sum";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCaculateSum_Click_1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(182, 124);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(38, 347);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(100, 25);
            lblSumResult.TabIndex = 5;
            lblSumResult.Text = "Sum Result";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 257);
            label1.Name = "label1";
            label1.Size = new Size(64, 25);
            label1.TabIndex = 6;
            label1.Text = "Task 2.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 40);
            label2.Name = "label2";
            label2.Size = new Size(60, 25);
            label2.TabIndex = 7;
            label2.Text = "Task 1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblSumResult);
            Controls.Add(textBox1);
            Controls.Add(btnCalculateSum);
            Controls.Add(labelFactorialResult);
            Controls.Add(btnCalculateFactorial);
            Controls.Add(txtArrayInput);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtArrayInput;
        private Button btnCalculateFactorial;
        private Label labelFactorialResult;
        private Button btnCalculateSum;
        private TextBox textBox1;
        private Label lblSumResult;
        private Label label1;
        private Label label2;
    }
}
