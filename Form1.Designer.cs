namespace StudentRegistrationApp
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
            lblID = new Label();
            label1 = new Label();
            lblFamily = new Label();
            lblMiddle = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(30, 30);
            lblID.Name = "lblID";
            lblID.Size = new Size(112, 15);
            lblID.TabIndex = 0;
            lblID.Text = "Student ID Number:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(226, 170);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 1;
            label1.Text = "Student ID Number:";
            // 
            // lblFamily
            // 
            lblFamily.AutoSize = true;
            lblFamily.Location = new Point(30, 61);
            lblFamily.Name = "lblFamily";
            lblFamily.Size = new Size(80, 15);
            lblFamily.TabIndex = 2;
            lblFamily.Text = "Family Name:";
            lblFamily.Click += lblFamily_Click;
            // 
            // lblMiddle
            // 
            lblMiddle.AutoSize = true;
            lblMiddle.Location = new Point(30, 98);
            lblMiddle.Name = "lblMiddle";
            lblMiddle.Size = new Size(82, 15);
            lblMiddle.TabIndex = 3;
            lblMiddle.Text = "Middle Name:";
            lblMiddle.Click += lblMiddle_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(132, 270);
            label4.Name = "label4";
            label4.Size = new Size(112, 15);
            label4.TabIndex = 4;
            label4.Text = "Student ID Number:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(413, 401);
            Controls.Add(label4);
            Controls.Add(lblMiddle);
            Controls.Add(lblFamily);
            Controls.Add(label1);
            Controls.Add(lblID);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private Label label1;
        private Label lblFamily;
        private Label lblMiddle;
        private Label label4;
    }
}
