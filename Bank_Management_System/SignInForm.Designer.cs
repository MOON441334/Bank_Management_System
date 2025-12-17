namespace Bank_Management_System
{
    partial class SignInForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignInForm));
            lblTime = new Label();
            MoneyP = new Button();
            MoneyM = new Button();
            MoneySend = new Button();
            btnNow = new Button();
            btn_Op = new Button();
            button1 = new Button();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lb_Money = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.BackColor = Color.Transparent;
            lblTime.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblTime.ForeColor = Color.White;
            lblTime.Location = new Point(36, 163);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(21, 20);
            lblTime.TabIndex = 1;
            lblTime.Text = "--";
            // 
            // MoneyP
            // 
            MoneyP.BackColor = Color.White;
            MoneyP.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            MoneyP.ForeColor = SystemColors.ControlText;
            MoneyP.Location = new Point(12, 260);
            MoneyP.Name = "MoneyP";
            MoneyP.Size = new Size(75, 45);
            MoneyP.TabIndex = 2;
            MoneyP.Text = "입금";
            MoneyP.UseVisualStyleBackColor = false;
            MoneyP.Click += MoneyP_Click;
            // 
            // MoneyM
            // 
            MoneyM.BackColor = Color.White;
            MoneyM.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            MoneyM.Location = new Point(105, 260);
            MoneyM.Name = "MoneyM";
            MoneyM.Size = new Size(75, 45);
            MoneyM.TabIndex = 3;
            MoneyM.Text = "출금";
            MoneyM.UseVisualStyleBackColor = false;
            MoneyM.Click += MoneyM_Click;
            // 
            // MoneySend
            // 
            MoneySend.BackColor = Color.White;
            MoneySend.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            MoneySend.Location = new Point(197, 260);
            MoneySend.Name = "MoneySend";
            MoneySend.Size = new Size(75, 45);
            MoneySend.TabIndex = 4;
            MoneySend.Text = "송금";
            MoneySend.UseVisualStyleBackColor = false;
            MoneySend.Click += MoneySend_Click;
            // 
            // btnNow
            // 
            btnNow.BackColor = Color.White;
            btnNow.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnNow.Location = new Point(12, 311);
            btnNow.Name = "btnNow";
            btnNow.Size = new Size(260, 56);
            btnNow.TabIndex = 6;
            btnNow.Text = "입출금내역";
            btnNow.UseVisualStyleBackColor = false;
            btnNow.Click += btnNow_Click;
            // 
            // btn_Op
            // 
            btn_Op.BackColor = Color.White;
            btn_Op.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Op.Location = new Point(12, 373);
            btn_Op.Name = "btn_Op";
            btn_Op.Size = new Size(120, 45);
            btn_Op.TabIndex = 7;
            btn_Op.Text = "설정";
            btn_Op.UseVisualStyleBackColor = false;
            btn_Op.Click += btn_Op_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            button1.Location = new Point(152, 373);
            button1.Name = "button1";
            button1.Size = new Size(120, 45);
            button1.TabIndex = 8;
            button1.Text = "종료";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(36, 8);
            label2.Name = "label2";
            label2.Size = new Size(24, 21);
            label2.TabIndex = 9;
            label2.Text = "--";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lb_Money
            // 
            lb_Money.AutoSize = true;
            lb_Money.BackColor = Color.Transparent;
            lb_Money.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lb_Money.ForeColor = Color.White;
            lb_Money.Location = new Point(27, 25);
            lb_Money.Name = "lb_Money";
            lb_Money.Size = new Size(21, 20);
            lb_Money.TabIndex = 10;
            lb_Money.Text = "--";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(0, 70, 255);
            groupBox1.Controls.Add(lb_Money);
            groupBox1.Font = new Font("UD Digi Kyokasho NP-B", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(12, 195);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(260, 59);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "현재잔액";
            // 
            // SignInForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(284, 461);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(btn_Op);
            Controls.Add(btnNow);
            Controls.Add(MoneySend);
            Controls.Add(MoneyM);
            Controls.Add(MoneyP);
            Controls.Add(lblTime);
            DoubleBuffered = true;
            Name = "SignInForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SignInForm";
            Load += SignInForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTime;
        private Button MoneyP;
        private Button MoneyM;
        private Button MoneySend;
        private Button btnNow;
        private Button btn_Op;
        private Button button1;
        private Label label2;
        private System.Windows.Forms.Timer timer1;
        private Panel panel1;
        private Label lb_Money;
        private GroupBox groupBox1;
    }
}