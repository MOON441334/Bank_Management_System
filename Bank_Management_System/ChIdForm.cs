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
    public partial class ChIdForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public ChIdForm()
        {
            InitializeComponent();
        }

        public ChIdForm(string data)
        {
            InitializeComponent();
            userId = data;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OPForm oPForm = new OPForm(userId);
            oPForm.Show();
            this.Close();
            
        }

        private void btn_NewID_Click(object sender, EventArgs e)
        {

            string ckId = textBox1.Text.Trim();
            string newId = textBox2.Text.Trim();

            if (ckId == "" || newId == "")
            {
                MessageBox.Show("기존아이디와 변경할 아이디를 입력해주세요.");
                return;
            }
            if(ckId != userId)
            {
                MessageBox.Show("기존아이디를 다시확인해주세요.");
                return;
            }
            if (ckId == newId)
            {
                MessageBox.Show("기존 아이디와 동일합니다.");
                return;
            }
            string oldFilePath = Path.Combine(userFolderPath, $"{ckId}.txt");
            string newFilePath = Path.Combine(userFolderPath, $"{newId}.txt");
            if (File.Exists(newFilePath))
            {
                MessageBox.Show("이미 존재하는 아이디입니다. 다른 아이디를 입력해주세요.");
                return;
            }
            try
            {
                // 파일 내용 읽기
                List<string> lines = File.ReadAllLines(oldFilePath).ToList();

                // 내부의 아이디 줄 수정
                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith("아이디:"))
                    {
                        lines[i] = $"아이디:{newId}";
                        break;
                    }
                }

                // 수정된 내용 저장
                File.WriteAllLines(oldFilePath, lines);

                // 파일 이름 변경
                File.Move(oldFilePath, newFilePath);

                // 내부 변수도 새 아이디로 갱신
                userId = newId;

                MessageBox.Show("아이디가 성공적으로 변경되었습니다.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"아이디 변경 중 오류가 발생했습니다: {ex.Message}");
            }
            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void btn_NewPASS_Click(object sender, EventArgs e)
        {
            string ckId = textBox3.Text.Trim();
            string ckpass = textBox4.Text.Trim();
            string newpass1 = textBox5.Text.Trim();
            string newpass2 = textBox6.Text.Trim();
            string userFilePath = Path.Combine(userFolderPath, $"{ckId}.txt");
            List<string> lines = File.ReadAllLines(userFilePath).ToList();

            // 기존 비밀번호 일치 확인
            string savedPw = lines.FirstOrDefault(line => line.StartsWith("비밀번호:"))?.Replace("비밀번호:", "").Trim();
            
            if (ckId == "" || ckpass == "")
            {
                MessageBox.Show("기존아이디와 비밀번호를 확인해주세요.");
                return;
            }
            if (savedPw != ckpass)
            {
                MessageBox.Show("기존 비밀번호가 일치하지 않습니다.");
                return;
            }
            if (newpass1 != newpass2)
            {
                MessageBox.Show("새로운 비밀번호가 일치하지 않습니다.");
                return;
            }
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith("비밀번호:"))
                {
                    lines[i] = $"비밀번호:{newpass1}";
                    break;
                }
            }

            // 파일에 다시 저장
            File.WriteAllLines(userFilePath, lines);

            MessageBox.Show("비밀번호가 성공적으로 변경되었습니다.");
        }
    }
}
