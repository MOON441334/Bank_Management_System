using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Bank_Management_System
{
    public partial class SignUpForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        public SignUpForm()
        {
            InitializeComponent();
        }
        bool ID = true;
        private void SignUpForm_Load(object sender, EventArgs e) //개인정보활용 동의서
        {
            richTextBox1.Text = "[개인정보 수집 및 활용 동의서]\n\n" +
       "저희 프로그램은 원활한 서비스 제공을 위해 이름, 아이디, 비밀번호 등의 최소한의 개인정보를 수집합니다. " +
       "이 정보는 오직 로그인 및 거래내역 관리를 위한 용도로만 사용되며, 프로그램 종료시 삭제됩니다. " +
       "가입을 계속 진행하시면 이에 동의하는 것으로 간주됩니다.";
        }

        private void button2_Click(object sender, EventArgs e) //회원가입
        {

            string name = txtName.Text.Trim();
            string id = txtId.Text.Trim();
            string pw = txtPassword.Text.Trim();
            string pwConfirm = txtPwConfirm.Text.Trim();
            string adress1 = txtadress1.Text.Trim();
            string adress2 = txtadress2.Text.Trim();
            string consent = radioButton1.Checked ? "예" : "아니오";

            if (name == "" || id == "" || pw == "" || pwConfirm == "" || adress1 == "" || adress2 == "")
            {
                MessageBox.Show("모든 항목을 입력해주세요.");
                return;
            }

            if (pw != pwConfirm)
            {
                MessageBox.Show("비밀번호가 일치하지 않습니다.");
                return;
            }

            if (adress1.Length != 6 || adress2.Length != 7)
            {
                MessageBox.Show("알맞은 주민번호를 입력해주세요");
                return;
            }

            if (!radioButton1.Checked)
            {
                MessageBox.Show("개인정보 동의가 필요합니다.");
                return;
            }

            string filePath = Path.Combine(userFolderPath, $"{id}.txt");
            if (File.Exists(filePath))
            {
                MessageBox.Show("이미 존재하는 아이디입니다.");
                return;
            }
            if (ID)
            {
                MessageBox.Show("아이디 중복을 확인해주세요.");
                return;
            }
            // 중복 없는 계좌번호 생성
            string accountNumber = GenerateUniqueAccountNumber();

            // 사용자 정보 저장
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine($"이름: {name}");
                sw.WriteLine($"아이디: {id}");
                sw.WriteLine($"비밀번호: {pw}");
                sw.WriteLine("실패횟수: 0");
                sw.WriteLine($"개인정보 동의: {consent}");
                sw.WriteLine($"생년월일 : {adress1}");
                sw.WriteLine($"계좌번호: {accountNumber}");
                sw.WriteLine("현재잔액: 0");
                sw.WriteLine("입출금내역:");
            }

            MessageBox.Show($"회원가입이 완료되었습니다!\n계좌번호: {accountNumber}");
            this.Close();
        }
        private string GenerateUniqueAccountNumber()
        {
            Random rand = new Random();
            HashSet<string> existingAccounts = new HashSet<string>();

            // 모든 사용자 계좌번호 불러오기
            foreach (string file in Directory.GetFiles(userFolderPath, "*.txt"))
            {
                var lines = File.ReadAllLines(file);
                var accountLine = lines.FirstOrDefault(x => x.StartsWith("계좌번호:"));
                if (accountLine != null)
                {
                    string acc = accountLine.Replace("계좌번호:", "").Trim();
                    existingAccounts.Add(acc);
                }
            }

            // 중복되지 않는 번호 생성
            string newAccount;
            do
            {
                newAccount = rand.Next(1000000, 9999999).ToString(); // 7자리
            } while (existingAccounts.Contains(newAccount));

            return newAccount;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (id == "")
            {
                MessageBox.Show("아이디를 입력하세요.");
                return;
            }

            string filePath = Path.Combine(userFolderPath, $"{id}.txt");

            if (File.Exists(filePath))
            {
                MessageBox.Show("이미 존재하는 아이디입니다.");
            }
            else
            {
                MessageBox.Show("사용 가능한 아이디입니다.");
                ID = false;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Close();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
