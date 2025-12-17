using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class MoneyPForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public MoneyPForm()
        {
            InitializeComponent();
        }
        public MoneyPForm(string data)
        {
            InitializeComponent();
            userId = data;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();
            string userFilePath = Path.Combine(userFolderPath, $"{userId}.txt");
            if (!int.TryParse(input, out int depositAmount) || depositAmount <= 0)
            {
                MessageBox.Show("유효한 금액을 입력해주세요. 숫자만 입력가능합니다.");
                return;
            }
            List<string> lines = File.ReadAllLines(userFilePath).ToList();
            int currentBalance = 0;
            int balanceLineIndex = -1;
            int historyStartIndex = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith("현재잔액:"))
                {
                    balanceLineIndex = i;
                    int.TryParse(lines[i].Replace("현재잔액:", "").Trim(), out currentBalance);
                }

                if (lines[i].StartsWith("입출금내역:"))
                {
                    historyStartIndex = i;
                }
            }

            // 잔액 갱신
            currentBalance += depositAmount;
            if (balanceLineIndex >= 0)
            {
                lines[balanceLineIndex] = $"현재잔액:{currentBalance}";
            }


            string now = DateTime.Now.ToString("yy.MM.dd HH:mm");
            // 입출금내역이 있는지 확인하고 +입금액 한 줄 추가
            if (historyStartIndex >= 0)
            {
                // 첫 번째 입출금내역 아래에 새 줄 추가
                
                lines.Insert(historyStartIndex + 1, $"+{depositAmount},{now}");
            }
            else
            {
                // 없으면 새로 추가
                lines.Add($"+{depositAmount},{now}");
            }

            // 파일 저장
            File.WriteAllLines(userFilePath, lines);

            MessageBox.Show($"{depositAmount}원이 입금되었습니다.\n현재 잔액: {currentBalance}원");
            if (Owner is SignInForm mainMenu)
            {
                mainMenu.UpdateBalance();
            }
            textBox1.Clear();

        }
    }
}
