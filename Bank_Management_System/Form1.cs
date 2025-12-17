
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace Bank_Management_System
{
    public partial class Form1 : Form
    {
        SignInForm SI;
        public Form1()
        {
            InitializeComponent();
        }


        string userFolderPath = @"C:\Temp\user";
        private void btn_New_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.ShowDialog();  // 새로운 회원가입 창을 모달로 띄움
        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            string pw = txtPassword.Text.Trim();

            if (id == "" || pw == "")
            {
                MessageBox.Show("아이디와 비밀번호를 입력하세요.");
                return;
            }

            string userFilePath = Path.Combine(userFolderPath, $"{id}.txt");

            if (!File.Exists(userFilePath))
            {
                MessageBox.Show("계정이 존재하지 않습니다.");
                return;
            }

            List<string> lines = File.ReadAllLines(userFilePath).ToList();

            string savedPw = lines.FirstOrDefault(line => line.StartsWith("비밀번호:"))?.Replace("비밀번호:", "").Trim();
            string idname = lines.FirstOrDefault(line => line.StartsWith("이름:"))?.Replace("이름:", "").Trim();
            int failCount = int.TryParse(lines.FirstOrDefault(line => line.StartsWith("실패횟수:"))?.Replace("실패횟수:", "").Trim(), out int f) ? f : 0;

            // 비밀번호가 맞더라도 실패횟수가 5 이상이면 로그인 차단
            if (failCount >= 5)
            {
                MessageBox.Show("계정이 잠겨 있습니다. 비밀번호를 변경해야 로그인할 수 있습니다.");
                return;
            }

            if (savedPw == pw)
            {
                // 로그인 성공 → 실패횟수 초기화
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith("실패횟수:"))
                    {
                        lines[i] = "실패횟수: 0";
                        break;
                    }
                }
                File.WriteAllLines(userFilePath, lines);

                MessageBox.Show($"{idname}님 반갑습니다.");
                SignInForm signInForm = new SignInForm(id);
                signInForm.Show();
                this.Close();
            }
            else
            {
                // 로그인 실패 → 실패횟수 증가
                failCount++;
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith("실패횟수:"))
                    {
                        lines[i] = $"실패횟수: {failCount}";
                        break;
                    }
                }

                File.WriteAllLines(userFilePath, lines);

                if (failCount >= 5)
                {
                    MessageBox.Show("비밀번호 5회 이상 틀렸습니다. 계정이 잠겼습니다.\n비밀번호를 변경해야 로그인할 수 있습니다.");
                }
                else
                {
                    MessageBox.Show($"비밀번호가 일치하지 않습니다. 실패횟수: {failCount}/5");
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form0 form0 = new Form0();

            this.Close();
            form0.Show();
        }

        private void btn_IDser_Click(object sender, EventArgs e)
        {
            IDserForm form = new IDserForm();
            form.ShowDialog();

        }
    }
}
