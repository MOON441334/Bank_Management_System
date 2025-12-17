namespace Bank_Management_System
{
    partial class MonShow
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
            button1 = new Button();
            dataGridView1 = new DataGridView();
            TypeColumn = new DataGridViewTextBoxColumn();
            DateTimeColumn = new DataGridViewTextBoxColumn();
            AmountColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(42, 24);
            button1.TabIndex = 3;
            button1.Text = "뒤로";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { TypeColumn, DateTimeColumn, AmountColumn });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(414, 411);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // TypeColumn
            // 
            TypeColumn.HeaderText = "입금/출금/이체";
            TypeColumn.Name = "TypeColumn";
            TypeColumn.Width = 115;
            // 
            // DateTimeColumn
            // 
            DateTimeColumn.HeaderText = "날짜 및 시간";
            DateTimeColumn.Name = "DateTimeColumn";
            DateTimeColumn.Width = 160;
            // 
            // AmountColumn
            // 
            AmountColumn.HeaderText = "금액";
            AmountColumn.Name = "AmountColumn";
            AmountColumn.Width = 95;
            // 
            // MonShow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(414, 411);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "MonShow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MonShow";
            Load += MonShow_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn TypeColumn;
        private DataGridViewTextBoxColumn DateTimeColumn;
        private DataGridViewTextBoxColumn AmountColumn;
    }
}