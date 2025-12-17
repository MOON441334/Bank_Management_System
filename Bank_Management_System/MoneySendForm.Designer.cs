namespace Bank_Management_System
{
    partial class MoneySendForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MoneySendForm));
            button1 = new Button();
            button2 = new Button();
            txtAccount = new TextBox();
            txtAmount = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 70, 255);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(85, 31);
            button1.TabIndex = 0;
            button1.Text = "뒤로가기";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(103, 334);
            button2.Name = "button2";
            button2.Size = new Size(100, 25);
            button2.TabIndex = 1;
            button2.Text = "송금하기";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtAccount
            // 
            txtAccount.Location = new Point(103, 219);
            txtAccount.Name = "txtAccount";
            txtAccount.Size = new Size(100, 23);
            txtAccount.TabIndex = 2;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(103, 258);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 23);
            txtAmount.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(103, 296);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.CausesValidation = false;
            label1.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(24, 221);
            label1.Name = "label1";
            label1.Size = new Size(73, 17);
            label1.TabIndex = 5;
            label1.Text = "계좌번호 : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.CausesValidation = false;
            label4.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(24, 260);
            label4.Name = "label4";
            label4.Size = new Size(73, 17);
            label4.TabIndex = 8;
            label4.Text = "송금금액 : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.CausesValidation = false;
            label5.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.White;
            label5.Location = new Point(24, 298);
            label5.Name = "label5";
            label5.Size = new Size(73, 17);
            label5.TabIndex = 9;
            label5.Text = "비밀번호 : ";
            // 
            // MoneySendForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(284, 461);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(txtAmount);
            Controls.Add(txtAccount);
            Controls.Add(button2);
            Controls.Add(button1);
            DoubleBuffered = true;
            Name = "MoneySendForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MoneySendForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox txtAccount;
        private TextBox txtAmount;
        private TextBox txtPassword;
        private Label label1;
        private Label label4;
        private Label label5;
    }
}