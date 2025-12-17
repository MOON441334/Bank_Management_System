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
    public partial class OPForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public OPForm()
        {
            InitializeComponent();
        }
        public OPForm(string data)
        {
            InitializeComponent();
            userId = data;

        }
        private void btn_Cid_Click(object sender, EventArgs e)
        {
            ChIdForm chIdForm = new ChIdForm(userId);
            chIdForm.Show();
            this.Close();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SignInForm signInForm = new SignInForm(userId);
            this.Close();
            signInForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string userFilePath = Path.Combine(userFolderPath, $"{userId}.txt");
            string[] lines = File.ReadAllLines(userFilePath);
            string name = lines.FirstOrDefault(line => line.StartsWith("이름:"))?.Replace("이름:", "").Trim();
            string account = lines.FirstOrDefault(line => line.StartsWith("계좌번호:"))?.Replace("계좌번호:", "").Trim();
            MessageBox.Show($"이름: {name}\n계좌번호: {account}", "내 정보");

        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            IDdel ddel = new IDdel(userId);
            ddel.ShowDialog();
            this.Close();

        }
    }
}
