using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bank_Management_System
{
    public partial class IDserForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        public IDserForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputName = textBoxName.Text.Trim();
            string inputAccount = textBoxAccount.Text.Trim();

            if (string.IsNullOrWhiteSpace(inputName) || string.IsNullOrWhiteSpace(inputAccount))
            {
                MessageBox.Show("이름과 계좌번호를 모두 입력해주세요.");
                return;
            }

            string[] userFiles = Directory.GetFiles(userFolderPath, "*.txt");

            foreach (string file in userFiles)
            {
                string[] lines = File.ReadAllLines(file);
                string name = lines.FirstOrDefault(l => l.StartsWith("이름:"))?.Replace("이름:", "").Trim();
                string account = lines.FirstOrDefault(l => l.StartsWith("계좌번호:"))?.Replace("계좌번호:", "").Trim();

                if (name == inputName && account == inputAccount)
                {
                    string userId = Path.GetFileNameWithoutExtension(file);
                    MessageBox.Show($"아이디는 '{userId}'입니다.");
                    return;
                }
            }

            MessageBox.Show("일치하는 계정이 없습니다.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string inputId = textBoxId.Text.Trim();
            string inputName = textBoxName2.Text.Trim();
            string inputAccount = textBoxAccount2.Text.Trim();

            if (string.IsNullOrWhiteSpace(inputId) || string.IsNullOrWhiteSpace(inputName) || string.IsNullOrWhiteSpace(inputAccount))
            {
                MessageBox.Show("아이디, 이름, 계좌번호를 모두 입력해주세요.");
                return;
            }

            string userFilePath = Path.Combine(userFolderPath, $"{inputId}.txt");

            if (!File.Exists(userFilePath))
            {
                MessageBox.Show("해당 아이디는 존재하지 않습니다.");
                return;
            }

            List<string> lines = File.ReadAllLines(userFilePath).ToList();

            string savedName = lines.FirstOrDefault(l => l.StartsWith("이름:"))?.Replace("이름:", "").Trim();
            string savedAccount = lines.FirstOrDefault(l => l.StartsWith("계좌번호:"))?.Replace("계좌번호:", "").Trim();

            if (savedName == inputName && savedAccount == inputAccount)
            {
                // 새 비밀번호 2번 입력받기
                string newPw1 = Interaction.InputBox("새 비밀번호를 입력하세요.", "비밀번호 재설정");
                string newPw2 = Interaction.InputBox("비밀번호를 한 번 더 입력하세요.", "비밀번호 확인");

                if (string.IsNullOrWhiteSpace(newPw1) || string.IsNullOrWhiteSpace(newPw2))
                {
                    MessageBox.Show("비밀번호 입력이 취소되었습니다.");
                    return;
                }

                if (newPw1 != newPw2)
                {
                    MessageBox.Show("비밀번호가 일치하지 않습니다.");
                    return;
                }
                bool pwChanged = false;
                bool failReset = false;
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith("비밀번호:"))
                    {
                        lines[i] = $"비밀번호:{newPw1}";
                        pwChanged = true;
                    }

                    if (lines[i].StartsWith("실패횟수:"))
                    {
                        lines[i] = "실패횟수:0";
                        failReset = true;
                    }
                }
                if (!failReset)
                {
                    lines.Add("실패횟수:0");
                }

                if (pwChanged)
                {
                    File.WriteAllLines(userFilePath, lines);
                    MessageBox.Show("비밀번호가 성공적으로 변경되었으며, 실패 횟수가 초기화되었습니다.");
                }
                else
                {
                    MessageBox.Show("비밀번호 항목을 찾을 수 없습니다.");
                }
            }
            else
            {
                MessageBox.Show("이름 또는 계좌번호가 일치하지 않습니다.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
