using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Management_System
{

    public partial class MoneySendForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public MoneySendForm()
        {
            InitializeComponent();
        }
        public MoneySendForm(string data)
        {
            InitializeComponent();
            userId = data;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string inputAmount = txtAmount.Text.Trim();
            string targetAccount = txtAccount.Text.Trim();
            string inputPw = txtPassword.Text.Trim();

            if (!int.TryParse(inputAmount, out int amount) || amount <= 0)
            {
                MessageBox.Show("유효한 금액을 입력하세요.");
                return;
            }

            if (string.IsNullOrWhiteSpace(targetAccount) || string.IsNullOrWhiteSpace(inputPw))
            {
                MessageBox.Show("계좌번호와 비밀번호를 모두 입력해주세요.");
                return;
            }

            string senderFilePath = Path.Combine(userFolderPath, $"{userId}.txt");

            if (!File.Exists(senderFilePath))
            {
                MessageBox.Show("송신자 정보가 존재하지 않습니다.");
                return;
            }

            List<string> senderLines = File.ReadAllLines(senderFilePath).ToList();
            string savedPw = senderLines.FirstOrDefault(l => l.StartsWith("비밀번호:"))?.Replace("비밀번호:", "").Trim();

            if (savedPw != inputPw)
            {
                MessageBox.Show("비밀번호가 일치하지 않습니다.");
                return;
            }

            int senderBalance = 0, senderBalanceIndex = -1, senderHistoryIndex = -1;
            for (int i = 0; i < senderLines.Count; i++)
            {
                if (senderLines[i].StartsWith("현재잔액:"))
                {
                    senderBalanceIndex = i;
                    int.TryParse(senderLines[i].Replace("현재잔액:", "").Trim(), out senderBalance);
                }
                if (senderLines[i].StartsWith("입출금내역:"))
                {
                    senderHistoryIndex = i;
                }
            }

            if (amount > senderBalance)
            {
                MessageBox.Show("잔액이 부족합니다.");
                return;
            }

            // 계좌번호 탐색 (모든 사용자 파일 확인)
            string receiverFilePath = null;
            string receiverName = null;

            foreach (string file in Directory.GetFiles(userFolderPath, "*.txt"))
            {
                string[] lines = File.ReadAllLines(file);
                string acc = lines.FirstOrDefault(l => l.StartsWith("계좌번호:"))?.Replace("계좌번호:", "").Trim();
                if (acc == targetAccount)
                {
                    receiverFilePath = file;
                    receiverName = lines.FirstOrDefault(l => l.StartsWith("이름:"))?.Replace("이름:", "").Trim();
                    break;
                }
            }

            if (receiverFilePath == null)
            {
                MessageBox.Show("계좌번호가 올바르지 않습니다.");
                return;
            }

            // 확인 메시지
            DialogResult result = MessageBox.Show($"{receiverName}님에게 {amount}원을 송금하시겠습니까?", "송금 확인", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes) return;

            // 송신자 데이터 수정
            senderBalance -= amount;
            if (senderBalanceIndex >= 0) senderLines[senderBalanceIndex] = $"현재잔액:{senderBalance}";
            string time = DateTime.Now.ToString("yy.MM.dd HH:mm");
            if (senderHistoryIndex >= 0)
                senderLines.Insert(senderHistoryIndex + 1, $"-{amount}, {time} → {receiverName}");
            else
            {
                senderLines.Add("입출금내역:");
                senderLines.Add($"-{amount}, {time} → {receiverName}");
            }
            File.WriteAllLines(senderFilePath, senderLines);

            // 수신자 데이터 수정
            List<string> receiverLines = File.ReadAllLines(receiverFilePath).ToList();
            int receiverBalance = 0, receiverBalanceIndex = -1, receiverHistoryIndex = -1;
            for (int i = 0; i < receiverLines.Count; i++)
            {
                if (receiverLines[i].StartsWith("현재잔액:"))
                {
                    receiverBalanceIndex = i;
                    int.TryParse(receiverLines[i].Replace("현재잔액:", "").Trim(), out receiverBalance);
                }
                if (receiverLines[i].StartsWith("입출금내역:"))
                {
                    receiverHistoryIndex = i;
                }
            }

            receiverBalance += amount;
            if (receiverBalanceIndex >= 0) receiverLines[receiverBalanceIndex] = $"현재잔액:{receiverBalance}";
            if (receiverHistoryIndex >= 0)
                receiverLines.Insert(receiverHistoryIndex + 1, $"+{amount}, {time} ← {userId}");
            else
            {
                receiverLines.Add("입출금내역:");
                receiverLines.Add($"+{amount}, {time} ← {userId}");
            }

            File.WriteAllLines(receiverFilePath, receiverLines);

            MessageBox.Show($"{receiverName}님에게 {amount}원이 송금되었습니다.\n남은 잔액: {senderBalance}원");
            if (Owner is SignInForm mainMenu)
            {
                mainMenu.UpdateBalance();
            }

            txtAmount.Clear();
            txtAccount.Clear();
            txtPassword.Clear();
        }
    }
    
}
