using System;
using System.Windows.Forms;

namespace BankAccountApp
{
    public partial class Form1 : Form
    {
        private BankAccount account;
        private TextBox txtAccountNumber;
        private TextBox txtAmount;
        private Button btnCreate;
        private Button btnDeposit;
        private Button btnWithdraw;
        private Label lblBalance;
        private Label lblInfo;
        private ListBox listLog;

        public Form1()
        {
            InitializeComponent();
            account = null;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAccountNumber.Text))
            {
                MessageBox.Show("Введите номер счета!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            account = new BankAccount();
            account.AccountNumber = txtAccountNumber.Text;

            lblBalance.Text = $"Баланс: {account.Balance}";
            AddToLog($"Счет {account.AccountNumber} создан");
            AddToLog($"Начальный баланс: {account.Balance}");

            txtAccountNumber.Enabled = false;
            btnCreate.Enabled = false;
            btnDeposit.Enabled = true;
            btnWithdraw.Enabled = true;
            txtAmount.Enabled = true;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (account == null)
            {
                MessageBox.Show("Сначала создайте счет!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtAmount.Text, out double amount))
            {
                MessageBox.Show("Введите корректную сумму!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = account.Deposit(amount);
            AddToLog(result);
            lblBalance.Text = $"Баланс: {account.Balance}";
            txtAmount.Clear();
            txtAmount.Focus();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (account == null)
            {
                MessageBox.Show("Сначала создайте счет!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtAmount.Text, out double amount))
            {
                MessageBox.Show("Введите корректную сумму!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = account.Withdraw(amount);
            AddToLog(result);
            lblBalance.Text = $"Баланс: {account.Balance}";
            txtAmount.Clear();
            txtAmount.Focus();
        }

        private void AddToLog(string message)
        {
            listLog.Items.Insert(0, $"{DateTime.Now:HH:mm:ss} - {message}");
        }
    }
}