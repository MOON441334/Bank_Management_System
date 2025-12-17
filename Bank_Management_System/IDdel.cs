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
    public partial class IDdel : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public IDdel()
        {
            InitializeComponent();
        }
        public IDdel(string data)
        {
            InitializeComponent();
            userId = data;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OPForm oPForm = new OPForm();
            oPForm.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string inputPw = textBox1.Text.Trim();
            string userFilePath = Path.Combine(userFolderPath, $"{userId}.txt");
            string[] lines = File.ReadAllLines(userFilePath);
            string savedPw = lines.FirstOrDefault(line => line.StartsWith("비밀번호:"))?.Replace("비밀번호:", "").Trim();
            
            if (savedPw == inputPw)
            {
                DialogResult result = MessageBox.Show("정말 탈퇴하시겠습니까?", "회원 탈퇴", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    //File.Delete(userFilePath);
                   
                    // 로그인 화면으로 이동
                    MessageBox.Show("회원 탈퇴가 완료되었습니다.");
                    Form1 form = new Form1();
                    form.Show();
                    Close();

                }
            }
            else
                MessageBox.Show("비밀번호를 다시 입력해주세요.");

        }
    }
}
