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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bank_Management_System
{
    public partial class SignInForm : Form
    {
        string userFolderPath = @"C:\Temp\user";
        string userId;
        public SignInForm()
        {
            InitializeComponent();
        }
        public SignInForm(string data)
        {
            InitializeComponent();
            userId = data;
            UpdateBalance();

        }
        public void UpdateBalance()
        {
            string userFilePath = Path.Combine(userFolderPath, $"{userId}.txt");

            if (File.Exists(userFilePath))
            {
                var lines = File.ReadAllLines(userFilePath);
                var balanceLine = lines.FirstOrDefault(l => l.StartsWith("현재잔액:"));

                if (balanceLine != null)
                {
                    string amount = balanceLine.Replace("현재잔액:", "").Trim();
                    lb_Money.Text = $"잔액: {amount}원";
                }
                else
                {
                    lb_Money.Text = "잔액: 정보 없음";
                }
            }
            else
            {
                lb_Money.Text = "잔액: 파일 없음";
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        private void SignInForm_Load(object sender, EventArgs e)
        {
            label2.Text = userId + "님 반갑습니다.";
            timer1.Interval = 1000; // 1초마다
            timer1.Tick += timer1_Tick;
            timer1.Start();
        }

        private void MoneyP_Click(object sender, EventArgs e)
        {
            MoneyPForm moneyPForm = new MoneyPForm(userId);
            moneyPForm.Owner = this;
            moneyPForm.ShowDialog();

        }

        private void MoneyM_Click(object sender, EventArgs e)
        {
            MoneyMForm moneymForm = new MoneyMForm(userId);
            moneymForm.Owner = this;
            moneymForm.ShowDialog();
        }

        private void MoneySend_Click(object sender, EventArgs e)
        {
            MoneySendForm moneysendForm = new MoneySendForm(userId);
            moneysendForm.Owner = this;
            moneysendForm.ShowDialog();
        }

        

        private void btnNow_Click(object sender, EventArgs e)
        {
            MonShow monShow = new MonShow(userId);
            monShow.ShowDialog();
        }

        private void btn_Op_Click(object sender, EventArgs e)
        {
            OPForm opform = new OPForm(userId);
            opform.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
