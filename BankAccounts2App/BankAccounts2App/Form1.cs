namespace BankAccounts2App
{
    public partial class Form1 : Form
    {
        List<BankAccount> BankAccounts = new List<BankAccount>();

        public Form1()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OwnerTxt.Text))
            {
                MessageBox.Show("Enter Owner name please.",
                    "Enter data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                OwnerTxt.Focus();
                return;
            }

            if (InterestRateNum.Value > 0)
            { 
                //Saving Account
                SavingAccount savingAccount = new SavingAccount(OwnerTxt.Text, InterestRateNum.Value);
                BankAccounts.Add(savingAccount);
            }
            else
            {
                // Regular Account
                BankAccount bankAccount = new BankAccount(OwnerTxt.Text);
                BankAccounts.Add(bankAccount);
            }



            RefreshGrid();
            OwnerTxt.Text = string.Empty;
            InterestRateNum.Value = 0;

        }

        private void RefreshGrid()
        {
            BankAccountGrid.DataSource = null;
            BankAccountGrid.DataSource = BankAccounts;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountGrid.SelectedRows.Count == 1)
            {
                BankAccount selectedBankAccount = BankAccountGrid.SelectedRows[0].DataBoundItem as BankAccount;

                if (selectedBankAccount != null)
                {
                    string message = selectedBankAccount.Deposit(AmountNum.Value);
                    MessageBox.Show(message);

                    RefreshGrid();
                    AmountNum.Value = 0;
                }
            }
        }

        private void WithdrwaBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountGrid.SelectedRows.Count == 1)
            {
                BankAccount selectedBankAccount = BankAccountGrid.SelectedRows[0].DataBoundItem as BankAccount;

                if (selectedBankAccount != null)
                {
                    string message = selectedBankAccount.Withdraw(AmountNum.Value);
                    MessageBox.Show(message);

                    RefreshGrid();
                    AmountNum.Value = 0;
                }
            }

        }
    }
}
