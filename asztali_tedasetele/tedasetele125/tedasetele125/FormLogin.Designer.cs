namespace tedasetele125
{
    partial class FormLogin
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
            Login1 = new Button();
            Register1 = new Button();
            label1 = new Label();
            UserName = new Label();
            Password1 = new TextBox();
            UserName1 = new TextBox();
            SuspendLayout();
            // 
            // Login1
            // 
            Login1.Location = new Point(288, 352);
            Login1.Name = "Login1";
            Login1.Size = new Size(224, 37);
            Login1.TabIndex = 11;
            Login1.Text = "Bejelentkezés";
            Login1.UseVisualStyleBackColor = true;
            // 
            // Register1
            // 
            Register1.Location = new Point(288, 284);
            Register1.Name = "Register1";
            Register1.Size = new Size(224, 37);
            Register1.TabIndex = 10;
            Register1.Text = "Regisztráció";
            Register1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(362, 155);
            label1.Name = "label1";
            label1.Size = new Size(67, 28);
            label1.TabIndex = 9;
            label1.Text = "Jelszó:";
            // 
            // UserName
            // 
            UserName.AutoSize = true;
            UserName.Font = new Font("Segoe UI", 15F);
            UserName.Location = new Point(314, 61);
            UserName.Name = "UserName";
            UserName.Size = new Size(148, 28);
            UserName.TabIndex = 8;
            UserName.Text = "Felhasználónév:";
            // 
            // Password1
            // 
            Password1.Location = new Point(288, 204);
            Password1.Name = "Password1";
            Password1.Size = new Size(224, 23);
            Password1.TabIndex = 7;
            // 
            // UserName1
            // 
            UserName1.Location = new Point(288, 111);
            UserName1.Name = "UserName1";
            UserName1.Size = new Size(224, 23);
            UserName1.TabIndex = 6;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Login1);
            Controls.Add(Register1);
            Controls.Add(label1);
            Controls.Add(UserName);
            Controls.Add(Password1);
            Controls.Add(UserName1);
            Name = "FormLogin";
            Text = "FormLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Login1;
        private Button Register1;
        private Label label1;
        private Label UserName;
        private TextBox Password1;
        private TextBox UserName1;
    }
}