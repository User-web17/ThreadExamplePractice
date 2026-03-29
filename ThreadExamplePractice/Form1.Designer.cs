namespace ThreadExamplePractice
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
            components = new System.ComponentModel.Container();
            lblShowTime = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            btnShowConsole = new Button();
            SuspendLayout();
            // 
            // lblShowTime
            // 
            lblShowTime.AutoSize = true;
            lblShowTime.Location = new Point(359, 169);
            lblShowTime.Name = "lblShowTime";
            lblShowTime.Size = new Size(0, 20);
            lblShowTime.TabIndex = 0;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // btnShowConsole
            // 
            btnShowConsole.Location = new Point(694, 409);
            btnShowConsole.Name = "btnShowConsole";
            btnShowConsole.Size = new Size(94, 29);
            btnShowConsole.TabIndex = 1;
            btnShowConsole.Text = "Show";
            btnShowConsole.UseVisualStyleBackColor = true;
            btnShowConsole.Click += btnShowConsole_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnShowConsole);
            Controls.Add(lblShowTime);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblShowTime;
        private System.Windows.Forms.Timer timer1;
        private Button btnShowConsole;
    }
}
