namespace lab3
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
            BookListBox = new ListBox();
            btnShowInfo = new Button();
            SuspendLayout();
            // 
            // BookListBox
            // 
            BookListBox.BackColor = Color.FromArgb(128, 255, 255);
            BookListBox.FormattingEnabled = true;
            BookListBox.ItemHeight = 15;
            BookListBox.Location = new Point(176, 52);
            BookListBox.Name = "BookListBox";
            BookListBox.Size = new Size(427, 244);
            BookListBox.TabIndex = 0;
            BookListBox.SelectedIndexChanged += BookListBox_SelectedIndexChanged;
            // 
            // btnShowInfo
            // 
            btnShowInfo.BackColor = Color.FromArgb(128, 255, 255);
            btnShowInfo.Location = new Point(324, 331);
            btnShowInfo.Name = "btnShowInfo";
            btnShowInfo.Size = new Size(122, 51);
            btnShowInfo.TabIndex = 1;
            btnShowInfo.Text = "Show Info";
            btnShowInfo.UseVisualStyleBackColor = false;
            btnShowInfo.Click += btnShowInfo_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowInfo);
            Controls.Add(BookListBox);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Software Testing and Quality  ";
            ResumeLayout(false);
        }

        #endregion

        private ListBox BookListBox;
        private Button btnShowInfo;
    }
}
