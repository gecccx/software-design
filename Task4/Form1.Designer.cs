namespace Task4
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
            btnSort = new Button();
            ListBoxResult = new ListBox();
            SuspendLayout();
            // 
            // btnSort
            // 
            btnSort.BackColor = SystemColors.InactiveCaption;
            btnSort.Location = new Point(57, 180);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(112, 34);
            btnSort.TabIndex = 0;
            btnSort.Text = "Sort";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;
            // 
            // ListBoxResult
            // 
            ListBoxResult.BackColor = SystemColors.InactiveCaption;
            ListBoxResult.FormattingEnabled = true;
            ListBoxResult.Location = new Point(227, 29);
            ListBoxResult.Name = "ListBoxResult";
            ListBoxResult.Size = new Size(544, 404);
            ListBoxResult.TabIndex = 1;
            ListBoxResult.SelectedIndexChanged += ListBoxResult_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(ListBoxResult);
            Controls.Add(btnSort);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnSort;
        private ListBox ListBoxResult;
    }
}
