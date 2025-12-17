namespace Bank_Management_System
{
    partial class SignUpForm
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
            txtName = new TextBox();
            button1 = new Button();
            label1 = new Label();
            txtId = new TextBox();
            txtPassword = new TextBox();
            txtPwConfirm = new TextBox();
            groupBox1 = new GroupBox();
            richTextBox1 = new RichTextBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            button2 = new Button();
            txtadress1 = new TextBox();
            txtadress2 = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            button3 = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(145, 35);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Location = new Point(251, 64);
            button1.Name = "button1";
            button1.Size = new Size(113, 23);
            button1.TabIndex = 1;
            button1.Text = "중복 확인";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(91, 34);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 2;
            label1.Text = "이름";
            // 
            // txtId
            // 
            txtId.Location = new Point(145, 64);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(145, 93);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 6;
            // 
            // txtPwConfirm
            // 
            txtPwConfirm.Location = new Point(145, 122);
            txtPwConfirm.Name = "txtPwConfirm";
            txtPwConfirm.PasswordChar = '*';
            txtPwConfirm.Size = new Size(100, 23);
            txtPwConfirm.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(richTextBox1);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(40, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(324, 127);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "개인정보활용동의";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(6, 22);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(312, 71);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(257, 99);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(61, 19);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "비동의";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(202, 99);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(49, 19);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "동의";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Location = new Point(162, 358);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 8;
            button2.Text = "회원가입";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtadress1
            // 
            txtadress1.Location = new Point(145, 151);
            txtadress1.Name = "txtadress1";
            txtadress1.Size = new Size(100, 23);
            txtadress1.TabIndex = 10;
            // 
            // txtadress2
            // 
            txtadress2.Location = new Point(269, 151);
            txtadress2.Name = "txtadress2";
            txtadress2.Size = new Size(100, 23);
            txtadress2.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(251, 154);
            label6.Name = "label6";
            label6.Size = new Size(12, 15);
            label6.TabIndex = 12;
            label6.Text = "-";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.White;
            label7.Location = new Point(85, 63);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 13;
            label7.Text = "아이디";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label8.ForeColor = Color.White;
            label8.Location = new Point(70, 92);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 14;
            label8.Text = "비밀번호";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label9.ForeColor = Color.White;
            label9.Location = new Point(35, 121);
            label9.Name = "label9";
            label9.Size = new Size(104, 20);
            label9.TabIndex = 15;
            label9.Text = "비밀번호 확인";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label10.ForeColor = Color.White;
            label10.Location = new Point(40, 150);
            label10.Name = "label10";
            label10.Size = new Size(99, 20);
            label10.TabIndex = 16;
            label10.Text = "주민등록번호";
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            button3.ForeColor = Color.White;
            button3.Location = new Point(12, 12);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 17;
            button3.Text = "뒤로가기";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click_1;
            // 
            // SignUpForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 70, 255);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(414, 411);
            Controls.Add(button3);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtadress2);
            Controls.Add(txtadress1);
            Controls.Add(button2);
            Controls.Add(groupBox1);
            Controls.Add(txtPwConfirm);
            Controls.Add(txtPassword);
            Controls.Add(txtId);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txtName);
            Name = "SignUpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SignUpForm";
            Load += SignUpForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Button button1;
        private Label label1;
        private TextBox txtId;
        private TextBox txtPassword;
        private TextBox txtPwConfirm;
        private GroupBox groupBox1;
        private RichTextBox richTextBox1;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Button button2;
        private TextBox ADR1;
        private TextBox txtadress2;
        private Label label6;
        private TextBox txtadress1;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button button3;
    }
}