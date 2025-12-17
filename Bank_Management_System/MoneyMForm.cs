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
    public partial class MoneyMForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public MoneyMForm()
        {
            InitializeComponent();
        }
        public MoneyMForm(string data)
        {
            InitializeComponent();
            userId = data;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();  // 출금액 입력
            string userFilePath = Path.Combine(userFolderPath, $"{userId}.txt");

            if (!int.TryParse(input, out int withdrawAmount) || withdrawAmount <= 0)
            {
                MessageBox.Show("유효한 금액을 입력해주세요. 숫자만 입력 가능합니다.");
                return;
            }

            if (!File.Exists(userFilePath))
            {
                MessageBox.Show("사용자 정보 파일이 존재하지 않습니다.");
                return;
            }

            // 비밀번호 재확인
            string inputPw = Microsoft.VisualBasic.Interaction.InputBox("비밀번호를 입력해주세요.", "출금 확인");

            if (string.IsNullOrWhiteSpace(inputPw))
            {
                MessageBox.Show("비밀번호를 입력하지 않았습니다.");
                return;
            }

            List<string> lines = File.ReadAllLines(userFilePath).ToList();

            // 저장된 비밀번호 확인
            string savedPw = lines.FirstOrDefault(line => line.StartsWith("비밀번호:"))?.Replace("비밀번호:", "").Trim();
            if (savedPw != inputPw)
            {
                MessageBox.Show("비밀번호가 일치하지 않습니다.");
                return;
            }

            int currentBalance = 0;
            int balanceLineIndex = -1;
            int historyStartIndex = -1;

            // 현재잔액 및 입출금내역 위치 확인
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

            // 잔액 부족 확인
            if (withdrawAmount > currentBalance)
            {
                MessageBox.Show("잔액이 부족합니다.");
                return;
            }

            // 잔액 차감
            currentBalance -= withdrawAmount;
            if (balanceLineIndex >= 0)
            {
                lines[balanceLineIndex] = $"현재잔액:{currentBalance}";
            }

            // 입출금 내역에 -출금액 추가
            string now = DateTime.Now.ToString("yy.MM.dd HH:mm");
            if (historyStartIndex >= 0)
            {
                lines.Insert(historyStartIndex + 1, $"-{withdrawAmount},{now}");
            }
            else
            {

                lines.Add($"-{withdrawAmount},{now}");
            }

            // 저장
            File.WriteAllLines(userFilePath, lines);

            MessageBox.Show($"{withdrawAmount}원이 출금되었습니다.\n현재 잔액: {currentBalance}원");
            if (Owner is SignInForm mainMenu)
            {
                mainMenu.UpdateBalance();
            }
            textBox1.Clear();
        }

        
    }

}
