namespace Bank_Management_System
{
    partial class OPForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OPForm));
            btn_Cid = new Button();
            btn_del = new Button();
            btn_logout = new Button();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // btn_Cid
            // 
            btn_Cid.BackColor = Color.White;
            btn_Cid.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Cid.Location = new Point(67, 228);
            btn_Cid.Name = "btn_Cid";
            btn_Cid.Size = new Size(140, 60);
            btn_Cid.TabIndex = 0;
            btn_Cid.Text = "개인정보 변경";
            btn_Cid.UseVisualStyleBackColor = false;
            btn_Cid.Click += btn_Cid_Click;
            // 
            // btn_del
            // 
            btn_del.BackColor = Color.White;
            btn_del.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btn_del.Location = new Point(67, 360);
            btn_del.Name = "btn_del";
            btn_del.Size = new Size(140, 60);
            btn_del.TabIndex = 2;
            btn_del.Text = "탈퇴하기";
            btn_del.UseVisualStyleBackColor = false;
            btn_del.Click += btn_del_Click;
            // 
            // btn_logout
            // 
            btn_logout.BackColor = Color.White;
            btn_logout.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btn_logout.Location = new Point(67, 294);
            btn_logout.Name = "btn_logout";
            btn_logout.Size = new Size(140, 60);
            btn_logout.TabIndex = 3;
            btn_logout.Text = "로그아웃";
            btn_logout.UseVisualStyleBackColor = false;
            btn_logout.Click += btn_logout_Click;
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
            button1.TabIndex = 4;
            button1.Text = "뒤로가기";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button2.Location = new Point(67, 162);
            button2.Name = "button2";
            button2.Size = new Size(140, 60);
            button2.TabIndex = 5;
            button2.Text = "내정보";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // OPForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(284, 461);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btn_logout);
            Controls.Add(btn_del);
            Controls.Add(btn_Cid);
            DoubleBuffered = true;
            Name = "OPForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OP";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_Cid;
        private Button btn_del;
        private Button btn_logout;
        private Button button1;
        private Button button2;
    }
}