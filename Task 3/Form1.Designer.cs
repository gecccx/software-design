namespace Task_3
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
            btnCalculateFibonacci = new Button();
            lblResult = new Label();
            txtFibonacciSequence = new TextBox();
            PowerResult1 = new Label();
            btnCalculatePower = new Button();
            txtBase = new TextBox();
            txtExponent = new TextBox();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnCalculateFibonacci
            // 
            btnCalculateFibonacci.Location = new Point(278, 72);
            btnCalculateFibonacci.Name = "btnCalculateFibonacci";
            btnCalculateFibonacci.Size = new Size(150, 34);
            btnCalculateFibonacci.TabIndex = 0;
            btnCalculateFibonacci.Text = "Calculate FS";
            btnCalculateFibonacci.UseVisualStyleBackColor = true;
            btnCalculateFibonacci.Click += btnCalculateFibonacci_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(36, 129);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(219, 25);
            lblResult.TabIndex = 1;
            lblResult.Text = "Fibonacci Sequence Result";
            lblResult.Click += lblResult_Click;
            // 
            // txtFibonacciSequence
            // 
            txtFibonacciSequence.Location = new Point(278, 126);
            txtFibonacciSequence.Name = "txtFibonacciSequence";
            txtFibonacciSequence.Size = new Size(150, 31);
            txtFibonacciSequence.TabIndex = 2;
            // 
            // PowerResult1
            // 
            PowerResult1.AutoSize = true;
            PowerResult1.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            PowerResult1.Location = new Point(36, 302);
            PowerResult1.Name = "PowerResult1";
            PowerResult1.Size = new Size(112, 25);
            PowerResult1.TabIndex = 4;
            PowerResult1.Text = "Power Result";
            PowerResult1.Click += label1_Click;
            // 
            // btnCalculatePower
            // 
            btnCalculatePower.Location = new Point(278, 245);
            btnCalculatePower.Name = "btnCalculatePower";
            btnCalculatePower.Size = new Size(150, 34);
            btnCalculatePower.TabIndex = 3;
            btnCalculatePower.Text = "Calculate Power";
            btnCalculatePower.UseVisualStyleBackColor = true;
            btnCalculatePower.Click += btnCalculatePower_Click;
            // 
            // txtBase
            // 
            txtBase.Location = new Point(278, 299);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(150, 31);
            txtBase.TabIndex = 5;
            txtBase.TextChanged += textBox1_TextChanged;
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(278, 350);
            txtExponent.Name = "txtExponent";
            txtExponent.Size = new Size(150, 31);
            txtExponent.TabIndex = 6;
            txtExponent.TextChanged += txtExponent_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(449, 305);
            label2.Name = "label2";
            label2.Size = new Size(48, 25);
            label2.TabIndex = 7;
            label2.Text = "Base";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(449, 353);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 8;
            label3.Text = "Exponent";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtExponent);
            Controls.Add(txtBase);
            Controls.Add(PowerResult1);
            Controls.Add(btnCalculatePower);
            Controls.Add(txtFibonacciSequence);
            Controls.Add(lblResult);
            Controls.Add(btnCalculateFibonacci);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalculateFibonacci;
        private Label lblResult;
        private TextBox txtFibonacciSequence;
        private Label PowerResult1;
        private Button btnCalculatePower;
        private TextBox txtBase;
        private TextBox txtExponent;
        private Label label2;
        private Label label3;
    }
}
