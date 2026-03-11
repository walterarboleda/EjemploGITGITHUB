namespace EjemploGITGITHUB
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
            btnLaura = new Button();
            SuspendLayout();
            // 
            // btnLaura
            // 
            btnLaura.Location = new Point(372, 208);
            btnLaura.Name = "btnLaura";
            btnLaura.Size = new Size(75, 23);
            btnLaura.TabIndex = 0;
            btnLaura.Text = "Laura";
            btnLaura.UseVisualStyleBackColor = true;
            btnLaura.Click += btnLaura_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLaura);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnLaura;
    }
}
