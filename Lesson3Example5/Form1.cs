using Activity5_Payslip;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Lesson3Example5
{
    public partial class Form1 : Form
    {
        private void ComputeGross()
        {
            gross_income = basic_income + hono_income + other_income;
            gross_incomeTxtbox.Text = Money(gross_income);
        }
        // GLOBAL VARIABLES
        decimal basic_income = 0m, hono_income = 0m, other_income = 0m;
        decimal gross_income = 0m, net_income = 0m;

        decimal total_contrib = 0m, total_loan = 0m, total_deduction = 0m;
        public Form1()
        {
            InitializeComponent();
        }
        private decimal ReadDecimal(TextBox tb)
        {
            decimal value;
            if (decimal.TryParse(tb.Text, out value))
                return value;
            return 0m;
        }

        private string Money(decimal value)
        {
            return value.ToString("N2");
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void basic_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            decimal hrs = ReadDecimal(basic_numhrsTxtbox);
            decimal rate = ReadDecimal(basic_rateTxtbox);

            basic_income = hrs * rate;
            basic_neticomeTxtbox.Text = Money(basic_income);

            ComputeGross();
        }

        private void basic_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            decimal hrs = ReadDecimal(basic_numhrsTxtbox);
            decimal rate = ReadDecimal(basic_rateTxtbox);

            basic_income = hrs * rate;
            basic_neticomeTxtbox.Text = Money(basic_income);

            ComputeGross();
        }

        private void basic_neticomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void hono_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            decimal hrs = ReadDecimal(hono_numhrsTxtbox);
            decimal rate = ReadDecimal(hono_rateTxtbox);

            hono_income = hrs * rate;
            hono_neticomeTxtbox.Text = Money(hono_income);

            ComputeGross();
        }

        private void hono_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            decimal hrs = ReadDecimal(hono_numhrsTxtbox);
            decimal rate = ReadDecimal(hono_rateTxtbox);

            hono_income = hrs * rate;
            hono_neticomeTxtbox.Text = Money(hono_income);

            ComputeGross();
        }

        private void other_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            decimal hrs = ReadDecimal(other_numhrsTxtbox);
            decimal rate = ReadDecimal(other_rateTxtbox);

            other_income = hrs * rate;
            other_neticomeTxtbox.Text = Money(other_income);

            ComputeGross();
        }

        private void other_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            decimal hrs = ReadDecimal(other_numhrsTxtbox);
            decimal rate = ReadDecimal(other_rateTxtbox);

            other_income = hrs * rate;
            other_neticomeTxtbox.Text = Money(other_income);

            ComputeGross();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Contributions
            decimal sss = ReadDecimal(sss_contribTxtbox);
            decimal phil = ReadDecimal(philhealth_contribTxtbox);
            decimal pagibig = ReadDecimal(pagibig_contribTxtbox);
            decimal tax = ReadDecimal(tax_contribTxtbox);

            // Loans
            decimal sssLoan = ReadDecimal(sss_loanTxtbox);
            decimal pagibigLoan = ReadDecimal(pagibig_loanTxtbox);
            decimal fsDeposit = ReadDecimal(FSD_depositTxtbox);
            decimal fsLoan = ReadDecimal(FS_loanTxtbox);
            decimal salLoan = ReadDecimal(sal_loanTxtbox);
            decimal otherLoan = ReadDecimal(others_loanTxtbox);

            total_contrib = sss + phil + pagibig + tax;
            total_loan = sssLoan + pagibigLoan + fsDeposit + fsLoan + salLoan + otherLoan;

            total_deduction = total_contrib + total_loan;

            total_deductTxtbox.Text = Money(total_deduction);

            net_income = gross_income - total_deduction;
            net_incomeTxtbox.Text = Money(net_income);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPreviewPayslipDetails_Click(object sender, EventArgs e)
        {
            // make sure totals are updated
            btnCalculate_Click(sender, e);

            payslip_viewListBox.Items.Clear();

            payslip_viewListBox.Items.Add("PAYSLIP VIEW DETAILS");
            payslip_viewListBox.Items.Add("----------------------------------------");

            payslip_viewListBox.Items.Add("Employee Number: " + emp_nuTxtbox.Text);
            payslip_viewListBox.Items.Add("Firstname: " + firstnameTxtbox.Text);
            payslip_viewListBox.Items.Add("Middlename: " + MNameTxtbox.Text);
            payslip_viewListBox.Items.Add("Surname: " + surTxtbox.Text);
            payslip_viewListBox.Items.Add("Civil Status: " + civil_statusTxtbox.Text);
            payslip_viewListBox.Items.Add("Designation: " + desigTxtbox.Text);
            payslip_viewListBox.Items.Add("Employee Status: " + empStatusTxtbox.Text);
            payslip_viewListBox.Items.Add("Department: " + DeptNameTxtbox.Text);
            payslip_viewListBox.Items.Add("Pay Date: " + paydateDatePicker.Text);

            payslip_viewListBox.Items.Add("----------------------------------------");

            payslip_viewListBox.Items.Add("BP Num. of Hrs: " + basic_numhrsTxtbox.Text);
            payslip_viewListBox.Items.Add("BP Rate / Hr: " + basic_rateTxtbox.Text);
            payslip_viewListBox.Items.Add("Basic Pay Income: " + basic_neticomeTxtbox.Text);

            payslip_viewListBox.Items.Add("");

            payslip_viewListBox.Items.Add("H Num. of Hrs: " + hono_numhrsTxtbox.Text);
            payslip_viewListBox.Items.Add("H Rate / Hr: " + hono_rateTxtbox.Text);
            payslip_viewListBox.Items.Add("Honorarium Income: " + hono_neticomeTxtbox.Text);

            payslip_viewListBox.Items.Add("");

            payslip_viewListBox.Items.Add("OTI Num. of Hrs: " + other_numhrsTxtbox.Text);
            payslip_viewListBox.Items.Add("OTI Rate / Hr: " + other_rateTxtbox.Text);
            payslip_viewListBox.Items.Add("Other Income: " + other_neticomeTxtbox.Text);

            payslip_viewListBox.Items.Add("----------------------------------------");

            payslip_viewListBox.Items.Add("SSS Contribution: " + sss_contribTxtbox.Text);
            payslip_viewListBox.Items.Add("PhilHealth Contribution: " + philhealth_contribTxtbox.Text);
            payslip_viewListBox.Items.Add("Pagibig Contribution: " + pagibig_contribTxtbox.Text);
            payslip_viewListBox.Items.Add("Tax Contribution: " + tax_contribTxtbox.Text);

            payslip_viewListBox.Items.Add("");

            payslip_viewListBox.Items.Add("SSS Loan: " + sss_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Pagibig Loan: " + pagibig_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Faculty Savings Deposit: " + FSD_depositTxtbox.Text);
            payslip_viewListBox.Items.Add("Faculty Savings Loan: " + FS_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Salary Loan: " + sal_loanTxtbox.Text);
            payslip_viewListBox.Items.Add("Other Loan: " + others_loanTxtbox.Text);

            payslip_viewListBox.Items.Add("----------------------------------------");

            payslip_viewListBox.Items.Add("Total Deduction: " + total_deductTxtbox.Text);
            payslip_viewListBox.Items.Add("Gross Income: " + gross_incomeTxtbox.Text);
            payslip_viewListBox.Items.Add("Net Income: " + net_incomeTxtbox.Text);
        }

        private void btnPrintPayslip_Click(object sender, EventArgs e)
        {
            // ensure listbox has data
            if (payslip_viewListBox.Items.Count == 0)
                btnPreviewPayslipDetails_Click(sender, e);

            Activity5_PrintFrm printFrm = new Activity5_PrintFrm();
            printFrm.DisplayListBox.Items.Clear();

            foreach (var item in payslip_viewListBox.Items)
                printFrm.DisplayListBox.Items.Add(item);

            printFrm.Show();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            MNameTxtbox.Clear();
            surTxtbox.Clear();
            civil_statusTxtbox.Clear();
            desigTxtbox.Clear();
            numDependentTxtbox.Clear();
            empStatusTxtbox.Clear();
            DeptNameTxtbox.Clear();

            basic_numhrsTxtbox.Clear();
            basic_rateTxtbox.Clear();
            basic_neticomeTxtbox.Clear();

            hono_numhrsTxtbox.Clear();
            hono_rateTxtbox.Clear();
            hono_neticomeTxtbox.Clear();

            other_numhrsTxtbox.Clear();
            other_rateTxtbox.Clear();
            other_neticomeTxtbox.Clear();

            sss_contribTxtbox.Text = "0.00";
            philhealth_contribTxtbox.Text = "0.00";
            pagibig_contribTxtbox.Text = "0.00";
            tax_contribTxtbox.Text = "0.00";

            sss_loanTxtbox.Text = "0.00";
            pagibig_loanTxtbox.Text = "0.00";
            FSD_depositTxtbox.Text = "0.00";
            FS_loanTxtbox.Text = "0.00";
            sal_loanTxtbox.Text = "0.00";
            others_loanTxtbox.Text = "0.00";

            gross_incomeTxtbox.Clear();
            total_deductTxtbox.Clear();
            net_incomeTxtbox.Clear();

            payslip_viewListBox.Items.Clear();

            pictureBox2.Image = null;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image File|*.gif;*.jpg;*.jpeg;*.png;*.bmp";
            ofd.Title = "Select Employee Picture";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox2.Image = System.Drawing.Image.FromFile(ofd.FileName);
            }
        }
    }
}
