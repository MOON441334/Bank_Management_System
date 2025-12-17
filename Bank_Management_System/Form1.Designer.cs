namespace Bank_Management_System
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_log = new Button();
            btn_New = new Button();
            button1 = new Button();
            lb_Pass = new Label();
            lb_Id = new Label();
            txtId = new TextBox();
            txtPassword = new TextBox();
            btn_IDser = new Button();
            SuspendLayout();
            // 
            // btn_log
            // 
            btn_log.BackColor = Color.White;
            btn_log.Location = new Point(54, 296);
            btn_log.Name = "btn_log";
            btn_log.Size = new Size(186, 38);
            btn_log.TabIndex = 4;
            btn_log.Text = "로그인";
            btn_log.UseVisualStyleBackColor = false;
            btn_log.Click += btn_log_Click;
            // 
            // btn_New
            // 
            btn_New.BackColor = Color.White;
            btn_New.Location = new Point(54, 340);
            btn_New.Name = "btn_New";
            btn_New.Size = new Size(90, 26);
            btn_New.TabIndex = 5;
            btn_New.Text = "회원가입";
            btn_New.UseVisualStyleBackColor = false;
            btn_New.Click += btn_New_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("맑은 고딕", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "뒤로가기";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lb_Pass
            // 
            lb_Pass.AutoSize = true;
            lb_Pass.BackColor = Color.Transparent;
            lb_Pass.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lb_Pass.ForeColor = SystemColors.ButtonFace;
            lb_Pass.Location = new Point(54, 247);
            lb_Pass.Name = "lb_Pass";
            lb_Pass.Size = new Size(52, 19);
            lb_Pass.TabIndex = 3;
            lb_Pass.Text = "PW : ";
            // 
            // lb_Id
            // 
            lb_Id.AutoSize = true;
            lb_Id.BackColor = Color.Transparent;
            lb_Id.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lb_Id.ForeColor = SystemColors.ButtonFace;
            lb_Id.Location = new Point(62, 209);
            lb_Id.Name = "lb_Id";
            lb_Id.Size = new Size(44, 19);
            lb_Id.TabIndex = 2;
            lb_Id.Text = "ID : ";
            // 
            // txtId
            // 
            txtId.Location = new Point(112, 209);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = SystemColors.Window;
            txtPassword.Location = new Point(112, 248);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 1;
            // 
            // btn_IDser
            // 
            btn_IDser.BackColor = Color.White;
            btn_IDser.Location = new Point(150, 340);
            btn_IDser.Name = "btn_IDser";
            btn_IDser.Size = new Size(90, 26);
            btn_IDser.TabIndex = 7;
            btn_IDser.Text = "계정찾기";
            btn_IDser.UseVisualStyleBackColor = false;
            btn_IDser.Click += btn_IDser_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(284, 461);
            Controls.Add(btn_IDser);
            Controls.Add(txtPassword);
            Controls.Add(txtId);
            Controls.Add(button1);
            Controls.Add(lb_Id);
            Controls.Add(lb_Pass);
            Controls.Add(btn_New);
            Controls.Add(btn_log);
            DoubleBuffered = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btn_log;
        private Button btn_New;
        private Button button1;
        private Label lb_Pass;
        private Label lb_Id;
        private TextBox txtId;
        private TextBox txtPassword;
        private Button btn_IDser;
    }
}
