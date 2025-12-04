namespace tedasetele125
{
    partial class FormRegister
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            asd = new Label();
            label2 = new Label();
            UserName2 = new TextBox();
            Password2 = new TextBox();
            Password3 = new TextBox();
            label3 = new Label();
            Login2 = new Button();
            Register2 = new Button();
            SuspendLayout();
            // 
            // asd
            // 
            asd.AutoSize = true;
            asd.Font = new Font("Segoe UI", 15F);
            asd.Location = new Point(190, 61);
            asd.Name = "asd";
            asd.Size = new Size(148, 28);
            asd.TabIndex = 0;
            asd.Text = "Felhasználónév:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(227, 125);
            label2.Name = "label2";
            label2.Size = new Size(67, 28);
            label2.TabIndex = 1;
            label2.Text = "Jelszó:";
            label2.Click += label2_Click;
            // 
            // UserName2
            // 
            UserName2.Location = new Point(190, 92);
            UserName2.Name = "UserName2";
            UserName2.Size = new Size(148, 23);
            UserName2.TabIndex = 2;
            // 
            // Password2
            // 
            Password2.Location = new Point(190, 156);
            Password2.Name = "Password2";
            Password2.PasswordChar = '☭';
            Password2.Size = new Size(148, 23);
            Password2.TabIndex = 3;
            // 
            // Password3
            // 
            Password3.Location = new Point(190, 225);
            Password3.Name = "Password3";
            Password3.PasswordChar = '☭';
            Password3.Size = new Size(148, 23);
            Password3.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F);
            label3.Location = new Point(205, 194);
            label3.Name = "label3";
            label3.Size = new Size(119, 28);
            label3.TabIndex = 4;
            label3.Text = "Jelszó ismét:";
            // 
            // Login2
            // 
            Login2.Location = new Point(157, 361);
            Login2.Name = "Login2";
            Login2.Size = new Size(224, 37);
            Login2.TabIndex = 7;
            Login2.Text = "Bejelentkezés";
            Login2.UseVisualStyleBackColor = true;
            Login2.Click += Login2_Click;
            // 
            // Register2
            // 
            Register2.Location = new Point(157, 293);
            Register2.Name = "Register2";
            Register2.Size = new Size(224, 37);
            Register2.TabIndex = 6;
            Register2.Text = "Regisztráció";
            Register2.UseVisualStyleBackColor = true;
            Register2.Click += Register2_Click;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(579, 450);
            Controls.Add(Login2);
            Controls.Add(Register2);
            Controls.Add(Password3);
            Controls.Add(label3);
            Controls.Add(Password2);
            Controls.Add(UserName2);
            Controls.Add(label2);
            Controls.Add(asd);
            Name = "FormRegister";
            Text = "FormRegister";
            Load += FormRegister_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label asd;
        private Label label2;
        private TextBox UserName2;
        private TextBox Password2;
        private TextBox Password3;
        private Label label3;
        private Button Login2;
        private Button Register2;
    }
}