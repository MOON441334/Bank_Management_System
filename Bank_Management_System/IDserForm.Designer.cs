namespace Bank_Management_System
{
    partial class IDserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IDserForm));
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBoxName = new TextBox();
            textBoxAccount = new TextBox();
            textBoxId = new TextBox();
            textBoxName2 = new TextBox();
            textBoxAccount2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label6 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(108, 232);
            button1.Name = "button1";
            button1.Size = new Size(100, 25);
            button1.TabIndex = 0;
            button1.Text = "아이디 찾기";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point);
            button2.Location = new Point(108, 378);
            button2.Name = "button2";
            button2.Size = new Size(100, 23);
            button2.TabIndex = 1;
            button2.Text = "비밀번호 변경";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(12, 12);
            button3.Name = "button3";
            button3.Size = new Size(75, 29);
            button3.TabIndex = 2;
            button3.Text = "뒤로가기";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(108, 174);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(100, 23);
            textBoxName.TabIndex = 3;
            // 
            // textBoxAccount
            // 
            textBoxAccount.Location = new Point(108, 203);
            textBoxAccount.Name = "textBoxAccount";
            textBoxAccount.Size = new Size(100, 23);
            textBoxAccount.TabIndex = 4;
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(108, 291);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(100, 23);
            textBoxId.TabIndex = 5;
            // 
            // textBoxName2
            // 
            textBoxName2.Location = new Point(108, 320);
            textBoxName2.Name = "textBoxName2";
            textBoxName2.Size = new Size(100, 23);
            textBoxName2.TabIndex = 6;
            // 
            // textBoxAccount2
            // 
            textBoxAccount2.Location = new Point(108, 349);
            textBoxAccount2.Name = "textBoxAccount2";
            textBoxAccount2.Size = new Size(100, 23);
            textBoxAccount2.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(49, 173);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 8;
            label1.Text = "이름 : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(19, 203);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 9;
            label2.Text = "계좌번호 : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.White;
            label3.Location = new Point(34, 291);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 10;
            label3.Text = "아이디 : ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label6.ForeColor = Color.White;
            label6.Location = new Point(49, 320);
            label6.Name = "label6";
            label6.Size = new Size(53, 20);
            label6.TabIndex = 13;
            label6.Text = "이름 : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(19, 348);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 14;
            label4.Text = "계좌번호 : ";
            // 
            // IDserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(284, 461);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxAccount2);
            Controls.Add(textBoxName2);
            Controls.Add(textBoxId);
            Controls.Add(textBoxAccount);
            Controls.Add(textBoxName);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            DoubleBuffered = true;
            Name = "IDserForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IDserForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBoxName;
        private TextBox textBoxAccount;
        private TextBox textBoxId;
        private TextBox textBoxName2;
        private TextBox textBoxAccount2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label6;
        private Label label4;
    }
}