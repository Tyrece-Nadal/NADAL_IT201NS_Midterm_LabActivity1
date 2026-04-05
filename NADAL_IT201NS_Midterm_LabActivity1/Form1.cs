using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NADAL_IT201NS_Midterm_LabActivity1
{
    public partial class Form1 : Form
    {
        
        private const decimal PAGIBIG_FIXED = 200.00m;
        private const decimal SSS_CONTRIB_RATE = 0.15m; 
        private const decimal SSS_MSC_CAP = 35000.00m;  
        private const decimal SSS_WISP = 750.00m;      

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            // Compute incomes per cut-off 
            var basicRate = ParseDecimal(txtBasicRate);
            var basicHours = ParseDecimal(txtBasicHours);
            var basicIncome = basicRate * basicHours;
            txtBasicIncome.Text = FormatAmount(basicIncome);

            var honorRate = ParseDecimal(txtHonorRate);
            var honorHours = ParseDecimal(txtHonorHours);
            var honorIncome = honorRate * honorHours;
            txtHonorIncome.Text = FormatAmount(honorIncome);

            var otherRate = ParseDecimal(txtOtherRate);
            var otherHours = ParseDecimal(txtOtherHours);
            var otherIncome = otherRate * otherHours;
            txtOtherIncome.Text = FormatAmount(otherIncome);

            // Gross income 
            var grossIncome = basicIncome + honorIncome + otherIncome;
            txtGrossIncome.Text = FormatAmount(grossIncome);

            
            txtPagIbig.Text = FormatAmount(PAGIBIG_FIXED);

            
            var sssContribution = CalculateSSS(grossIncome);
            txtSSSContrib.Text = FormatAmount(sssContribution);

           
            var philHealth = CalculatePhilHealth(grossIncome);
            txtPhilHealth.Text = FormatAmount(philHealth);

           
            var incomeTax = CalculateIncomeTax(grossIncome);
            txtIncomeTax.Text = FormatAmount(incomeTax);

           
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
           
            var sssContrib = ParseDecimal(txtSSSContrib);
            var philHealth = ParseDecimal(txtPhilHealth);
            var pagibig = ParseDecimal(txtPagIbig);
            var incomeTax = ParseDecimal(txtIncomeTax);

           
            var sssLoan = ParseDecimal(txtSSSLoan);
            var pagibigLoan = ParseDecimal(txtPagibigLoan);
            var facultySavingsDeposit = ParseDecimal(txtFacultySavingsDeposit);
            var facultySavingsLoan = ParseDecimal(txtFacultySavingsLoan);
            var salaryLoan = ParseDecimal(txtSalaryLoan);
            var otherLoans = ParseDecimal(txtOtherLoans);

            
            var totalDeductions = sssContrib + philHealth + pagibig + incomeTax
                                  + sssLoan + pagibigLoan + facultySavingsDeposit
                                  + facultySavingsLoan + salaryLoan + otherLoans
                                  + SSS_WISP;

            txtTotalDeductions.Text = FormatAmount(totalDeductions);

            // Net Income = Gross Income - Total Deductions
            var grossIncome = ParseDecimal(txtGrossIncome);
            var netIncome = grossIncome - totalDeductions;
            txtNetIncome.Text = FormatAmount(netIncome);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAllTextBoxes();
        }


        private decimal ParseDecimal(TextBox tb)
        {
            if (tb == null) return 0m;
            var text = (tb.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(text)) return 0m;
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                return v;
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out v))
                return v;
            return 0m;
        }

        private string FormatAmount(decimal amount) => amount.ToString("F2", CultureInfo.InvariantCulture);

      
        private decimal CalculateSSS(decimal gross)
        {
            
            var msc = gross;
            if (msc > SSS_MSC_CAP) msc = SSS_MSC_CAP;
            var contrib = Math.Round(msc * SSS_CONTRIB_RATE, 2);
            var maxContrib = Math.Round(SSS_MSC_CAP * SSS_CONTRIB_RATE, 2);
            if (contrib > maxContrib) contrib = maxContrib;
            return contrib;
        }

        
        private decimal CalculatePhilHealth(decimal gross)
        {
            
            return Math.Round(gross * 0.03m, 2);
        }

       
        private decimal CalculateIncomeTax(decimal gross)
        {
            
            return Math.Round(gross * 0.10m, 2);
        }

        private void ClearAllTextBoxes()
        {
            foreach (Control c in this.Controls)
            {
                ClearTextBoxesRecursive(c);
            }
        }

        private void ClearTextBoxesRecursive(Control parent)
        {
            foreach (Control c in parent.Controls.Cast<Control>())
            {
                if (c is TextBox tb)
                {
                    tb.Text = string.Empty;
                }
                else if (c.HasChildren)
                {
                    ClearTextBoxesRecursive(c);
                }
            }
        }
    }
}
