namespace demka1
{
    partial class LoginForm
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
            LoginButton = new Button();
            LoginTextBox = new TextBox();
            PasswordTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            GuestButton = new Button();
            SuspendLayout();
            // 
            // LoginButton
            // 
            LoginButton.Cursor = Cursors.Hand;
            LoginButton.Location = new Point(127, 295);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(173, 29);
            LoginButton.TabIndex = 0;
            LoginButton.Text = "Войти";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButtonClick;
            // 
            // LoginTextBox
            // 
            LoginTextBox.Location = new Point(127, 166);
            LoginTextBox.Name = "LoginTextBox";
            LoginTextBox.Size = new Size(385, 30);
            LoginTextBox.TabIndex = 1;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(127, 214);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.Size = new Size(385, 30);
            PasswordTextBox.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 169);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 3;
            label1.Text = "Логин:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 222);
            label2.Name = "label2";
            label2.Size = new Size(78, 22);
            label2.TabIndex = 4;
            label2.Text = "Пароль:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(103, 114);
            label3.Name = "label3";
            label3.Size = new Size(392, 22);
            label3.TabIndex = 5;
            label3.Text = "Для входа в систему введите логин и пароль.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 24F);
            label4.Location = new Point(161, 54);
            label4.Name = "label4";
            label4.Size = new Size(271, 46);
            label4.TabIndex = 6;
            label4.Text = "Вход в систему";
            // 
            // GuestButton
            // 
            GuestButton.Cursor = Cursors.Hand;
            GuestButton.Location = new Point(318, 295);
            GuestButton.Name = "GuestButton";
            GuestButton.Size = new Size(194, 29);
            GuestButton.TabIndex = 7;
            GuestButton.Text = "Войти как гость";
            GuestButton.UseVisualStyleBackColor = true;
            GuestButton.Click += GuestButtonClick;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(589, 370);
            Controls.Add(GuestButton);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(PasswordTextBox);
            Controls.Add(LoginTextBox);
            Controls.Add(LoginButton);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "LoginForm";
            Text = "Авторизация";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LoginButton;
        private TextBox LoginTextBox;
        private TextBox PasswordTextBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button GuestButton;
    }
}