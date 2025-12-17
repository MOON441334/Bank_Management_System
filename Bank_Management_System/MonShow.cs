using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System
{
    public partial class MonShow : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public MonShow()
        {
            InitializeComponent();
        }
        public MonShow(string data)
        {
            InitializeComponent();
            userId = data;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MonShow_Load(object sender, EventArgs e)
        {
            string userFilePath = Path.Combine(userFolderPath, $"{userId}.txt");

            if (!File.Exists(userFilePath))
            {
                MessageBox.Show("파일을 찾을 수 없습니다.");
                return;
            }

            string[] lines = File.ReadAllLines(userFilePath);
            bool historyStarted = false;

            foreach (string line in lines)
            {
                if (line.StartsWith("입출금내역:"))
                {
                    historyStarted = true;
                    continue;
                }

                if (!historyStarted || string.IsNullOrWhiteSpace(line))
                    continue;

                // 줄 예: "+1000, 25.07.31 11:35" 또는 "-2000, 25.07.31 12:10 → 홍길동"
                string[] parts = line.Split(',');
                if (parts.Length < 2) continue;

                string amountStr = parts[0].Trim();
                string dateTimeStr = parts[1].Trim();

                string type = "기타";

                if (amountStr.StartsWith("+"))
                    type = "입금";
                else if (amountStr.StartsWith("-"))
                {
                    if (line.Contains("→"))   // 전체 line에서 이체 여부 확인
                        type = "이체";
                    else
                        type = "출금";
                }

                dataGridView1.Rows.Add(type, dateTimeStr, amountStr);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
