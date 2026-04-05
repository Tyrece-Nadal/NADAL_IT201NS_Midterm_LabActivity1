namespace NADAL_IT201NS_Midterm_LabActivity1
{
    partial class Form1
    {
  
        private System.ComponentModel.IContainer components = null;

        #region Controls

        private System.Windows.Forms.GroupBox groupBasicIncome;
        private System.Windows.Forms.Label lblBasicRate;
        private System.Windows.Forms.Label lblBasicHours;
        private System.Windows.Forms.Label lblBasicIncome;
        private System.Windows.Forms.TextBox txtBasicRate;
        private System.Windows.Forms.TextBox txtBasicHours;
        private System.Windows.Forms.TextBox txtBasicIncome;

        private System.Windows.Forms.GroupBox groupHonorarium;
        private System.Windows.Forms.Label lblHonorRate;
        private System.Windows.Forms.Label lblHonorHours;
        private System.Windows.Forms.Label lblHonorIncome;
        private System.Windows.Forms.TextBox txtHonorRate;
        private System.Windows.Forms.TextBox txtHonorHours;
        private System.Windows.Forms.TextBox txtHonorIncome;

        private System.Windows.Forms.GroupBox groupOtherIncome;
        private System.Windows.Forms.Label lblOtherRate;
        private System.Windows.Forms.Label lblOtherHours;
        private System.Windows.Forms.Label lblOtherIncome;
        private System.Windows.Forms.TextBox txtOtherRate;
        private System.Windows.Forms.TextBox txtOtherHours;
        private System.Windows.Forms.TextBox txtOtherIncome;

        private System.Windows.Forms.GroupBox groupSummary;
        private System.Windows.Forms.Label lblGrossIncome;
        private System.Windows.Forms.Label lblNetIncome;
        private System.Windows.Forms.TextBox txtGrossIncome;
        private System.Windows.Forms.TextBox txtNetIncome;

        private System.Windows.Forms.GroupBox groupRegularDeductions;
        private System.Windows.Forms.Label lblSSSContrib;
        private System.Windows.Forms.Label lblPhilHealth;
        private System.Windows.Forms.Label lblPagIbig;
        private System.Windows.Forms.Label lblIncomeTax;
        private System.Windows.Forms.TextBox txtSSSContrib;
        private System.Windows.Forms.TextBox txtPhilHealth;
        private System.Windows.Forms.TextBox txtPagIbig;
        private System.Windows.Forms.TextBox txtIncomeTax;

        private System.Windows.Forms.GroupBox groupOtherDeductions;
        private System.Windows.Forms.Label lblSSSLoan;
        private System.Windows.Forms.Label lblPagibigLoan;
        private System.Windows.Forms.Label lblFacultySavingsDeposit;
        private System.Windows.Forms.Label lblFacultySavingsLoan;
        private System.Windows.Forms.Label lblSalaryLoan;
        private System.Windows.Forms.Label lblOtherLoans;
        private System.Windows.Forms.TextBox txtSSSLoan;
        private System.Windows.Forms.TextBox txtPagibigLoan;
        private System.Windows.Forms.TextBox txtFacultySavingsDeposit;
        private System.Windows.Forms.TextBox txtFacultySavingsLoan;
        private System.Windows.Forms.TextBox txtSalaryLoan;
        private System.Windows.Forms.TextBox txtOtherLoans;

        private System.Windows.Forms.GroupBox groupDeductionSummary;
        private System.Windows.Forms.Label lblTotalDeductions;
        private System.Windows.Forms.TextBox txtTotalDeductions;

        private System.Windows.Forms.Button btnGrossIncome;
        private System.Windows.Forms.Button btnNetIncome;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnNew;

       

     
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

       
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Basic Income group
            this.groupBasicIncome = new System.Windows.Forms.GroupBox();
            this.lblBasicRate = new System.Windows.Forms.Label();
            this.lblBasicHours = new System.Windows.Forms.Label();
            this.lblBasicIncome = new System.Windows.Forms.Label();
            this.txtBasicRate = new System.Windows.Forms.TextBox();
            this.txtBasicHours = new System.Windows.Forms.TextBox();
            this.txtBasicIncome = new System.Windows.Forms.TextBox();

            // Honorarium group
            this.groupHonorarium = new System.Windows.Forms.GroupBox();
            this.lblHonorRate = new System.Windows.Forms.Label();
            this.lblHonorHours = new System.Windows.Forms.Label();
            this.lblHonorIncome = new System.Windows.Forms.Label();
            this.txtHonorRate = new System.Windows.Forms.TextBox();
            this.txtHonorHours = new System.Windows.Forms.TextBox();
            this.txtHonorIncome = new System.Windows.Forms.TextBox();

            // Other Income group
            this.groupOtherIncome = new System.Windows.Forms.GroupBox();
            this.lblOtherRate = new System.Windows.Forms.Label();
            this.lblOtherHours = new System.Windows.Forms.Label();
            this.lblOtherIncome = new System.Windows.Forms.Label();
            this.txtOtherRate = new System.Windows.Forms.TextBox();
            this.txtOtherHours = new System.Windows.Forms.TextBox();
            this.txtOtherIncome = new System.Windows.Forms.TextBox();

            // Summary group
            this.groupSummary = new System.Windows.Forms.GroupBox();
            this.lblGrossIncome = new System.Windows.Forms.Label();
            this.lblNetIncome = new System.Windows.Forms.Label();
            this.txtGrossIncome = new System.Windows.Forms.TextBox();
            this.txtNetIncome = new System.Windows.Forms.TextBox();

            // Regular deductions group
            this.groupRegularDeductions = new System.Windows.Forms.GroupBox();
            this.lblSSSContrib = new System.Windows.Forms.Label();
            this.lblPhilHealth = new System.Windows.Forms.Label();
            this.lblPagIbig = new System.Windows.Forms.Label();
            this.lblIncomeTax = new System.Windows.Forms.Label();
            this.txtSSSContrib = new System.Windows.Forms.TextBox();
            this.txtPhilHealth = new System.Windows.Forms.TextBox();
            this.txtPagIbig = new System.Windows.Forms.TextBox();
            this.txtIncomeTax = new System.Windows.Forms.TextBox();

            // Other deductions group
            this.groupOtherDeductions = new System.Windows.Forms.GroupBox();
            this.lblSSSLoan = new System.Windows.Forms.Label();
            this.lblPagibigLoan = new System.Windows.Forms.Label();
            this.lblFacultySavingsDeposit = new System.Windows.Forms.Label();
            this.lblFacultySavingsLoan = new System.Windows.Forms.Label();
            this.lblSalaryLoan = new System.Windows.Forms.Label();
            this.lblOtherLoans = new System.Windows.Forms.Label();
            this.txtSSSLoan = new System.Windows.Forms.TextBox();
            this.txtPagibigLoan = new System.Windows.Forms.TextBox();
            this.txtFacultySavingsDeposit = new System.Windows.Forms.TextBox();
            this.txtFacultySavingsLoan = new System.Windows.Forms.TextBox();
            this.txtSalaryLoan = new System.Windows.Forms.TextBox();
            this.txtOtherLoans = new System.Windows.Forms.TextBox();

            // Deduction summary group
            this.groupDeductionSummary = new System.Windows.Forms.GroupBox();
            this.lblTotalDeductions = new System.Windows.Forms.Label();
            this.txtTotalDeductions = new System.Windows.Forms.TextBox();

            // Buttons
            this.btnGrossIncome = new System.Windows.Forms.Button();
            this.btnNetIncome = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();

            // Form
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(980, 720);
            this.Text = "Payroll - Lesson 5 Activity";

            // groupBasicIncome
            this.groupBasicIncome.Text = "Basic Income";
            this.groupBasicIncome.Location = new System.Drawing.Point(12, 12);
            this.groupBasicIncome.Size = new System.Drawing.Size(300, 120);
            this.groupBasicIncome.Controls.Add(this.lblBasicRate);
            this.groupBasicIncome.Controls.Add(this.txtBasicRate);
            this.groupBasicIncome.Controls.Add(this.lblBasicHours);
            this.groupBasicIncome.Controls.Add(this.txtBasicHours);
            this.groupBasicIncome.Controls.Add(this.lblBasicIncome);
            this.groupBasicIncome.Controls.Add(this.txtBasicIncome);

            // Basic labels and textboxes
            this.lblBasicRate.Text = "Rate / Hour:";
            this.lblBasicRate.AutoSize = true;
            this.lblBasicRate.Location = new System.Drawing.Point(12, 24);
            this.txtBasicRate.Location = new System.Drawing.Point(110, 20);
            this.txtBasicRate.Size = new System.Drawing.Size(170, 22);

            this.lblBasicHours.Text = "No. of Hours / Cut Off:";
            this.lblBasicHours.AutoSize = true;
            this.lblBasicHours.Location = new System.Drawing.Point(12, 52);
            this.txtBasicHours.Location = new System.Drawing.Point(160, 48);
            this.txtBasicHours.Size = new System.Drawing.Size(120, 22);

            this.lblBasicIncome.Text = "Income / Cut Off:";
            this.lblBasicIncome.AutoSize = true;
            this.lblBasicIncome.Location = new System.Drawing.Point(12, 80);
            this.txtBasicIncome.Location = new System.Drawing.Point(110, 76);
            this.txtBasicIncome.Size = new System.Drawing.Size(170, 22);
            this.txtBasicIncome.ReadOnly = true;

            // groupHonorarium
            this.groupHonorarium.Text = "Honorarium Income";
            this.groupHonorarium.Location = new System.Drawing.Point(12, 140);
            this.groupHonorarium.Size = new System.Drawing.Size(300, 120);
            this.groupHonorarium.Controls.Add(this.lblHonorRate);
            this.groupHonorarium.Controls.Add(this.txtHonorRate);
            this.groupHonorarium.Controls.Add(this.lblHonorHours);
            this.groupHonorarium.Controls.Add(this.txtHonorHours);
            this.groupHonorarium.Controls.Add(this.lblHonorIncome);
            this.groupHonorarium.Controls.Add(this.txtHonorIncome);

            this.lblHonorRate.Text = "Rate / Hour:";
            this.lblHonorRate.AutoSize = true;
            this.lblHonorRate.Location = new System.Drawing.Point(12, 24);
            this.txtHonorRate.Location = new System.Drawing.Point(110, 20);
            this.txtHonorRate.Size = new System.Drawing.Size(170, 22);

            this.lblHonorHours.Text = "No. of Hours / Cut Off:";
            this.lblHonorHours.AutoSize = true;
            this.lblHonorHours.Location = new System.Drawing.Point(12, 52);
            this.txtHonorHours.Location = new System.Drawing.Point(160, 48);
            this.txtHonorHours.Size = new System.Drawing.Size(120, 22);

            this.lblHonorIncome.Text = "Income / Cut Off:";
            this.lblHonorIncome.AutoSize = true;
            this.lblHonorIncome.Location = new System.Drawing.Point(12, 80);
            this.txtHonorIncome.Location = new System.Drawing.Point(110, 76);
            this.txtHonorIncome.Size = new System.Drawing.Size(170, 22);
            this.txtHonorIncome.ReadOnly = true;

            // groupOtherIncome
            this.groupOtherIncome.Text = "Other Income";
            this.groupOtherIncome.Location = new System.Drawing.Point(12, 268);
            this.groupOtherIncome.Size = new System.Drawing.Size(300, 120);
            this.groupOtherIncome.Controls.Add(this.lblOtherRate);
            this.groupOtherIncome.Controls.Add(this.txtOtherRate);
            this.groupOtherIncome.Controls.Add(this.lblOtherHours);
            this.groupOtherIncome.Controls.Add(this.txtOtherHours);
            this.groupOtherIncome.Controls.Add(this.lblOtherIncome);
            this.groupOtherIncome.Controls.Add(this.txtOtherIncome);

            this.lblOtherRate.Text = "Rate / Hour:";
            this.lblOtherRate.AutoSize = true;
            this.lblOtherRate.Location = new System.Drawing.Point(12, 24);
            this.txtOtherRate.Location = new System.Drawing.Point(110, 20);
            this.txtOtherRate.Size = new System.Drawing.Size(170, 22);

            this.lblOtherHours.Text = "No. of Hours / Cut Off:";
            this.lblOtherHours.AutoSize = true;
            this.lblOtherHours.Location = new System.Drawing.Point(12, 52);
            this.txtOtherHours.Location = new System.Drawing.Point(160, 48);
            this.txtOtherHours.Size = new System.Drawing.Size(120, 22);

            this.lblOtherIncome.Text = "Income / Cut Off:";
            this.lblOtherIncome.AutoSize = true;
            this.lblOtherIncome.Location = new System.Drawing.Point(12, 80);
            this.txtOtherIncome.Location = new System.Drawing.Point(110, 76);
            this.txtOtherIncome.Size = new System.Drawing.Size(170, 22);
            this.txtOtherIncome.ReadOnly = true;

            // groupSummary
            this.groupSummary.Text = "Summary Income";
            this.groupSummary.Location = new System.Drawing.Point(330, 12);
            this.groupSummary.Size = new System.Drawing.Size(300, 120);
            this.groupSummary.Controls.Add(this.lblGrossIncome);
            this.groupSummary.Controls.Add(this.txtGrossIncome);
            this.groupSummary.Controls.Add(this.lblNetIncome);
            this.groupSummary.Controls.Add(this.txtNetIncome);

            this.lblGrossIncome.Text = "Gross Income:";
            this.lblGrossIncome.AutoSize = true;
            this.lblGrossIncome.Location = new System.Drawing.Point(12, 28);
            this.txtGrossIncome.Location = new System.Drawing.Point(110, 24);
            this.txtGrossIncome.Size = new System.Drawing.Size(170, 22);
            this.txtGrossIncome.ReadOnly = true;

            this.lblNetIncome.Text = "Net Income:";
            this.lblNetIncome.AutoSize = true;
            this.lblNetIncome.Location = new System.Drawing.Point(12, 60);
            this.txtNetIncome.Location = new System.Drawing.Point(110, 56);
            this.txtNetIncome.Size = new System.Drawing.Size(170, 22);
            this.txtNetIncome.ReadOnly = true;

            // groupRegularDeductions
            this.groupRegularDeductions.Text = "Regular Deductions";
            this.groupRegularDeductions.Location = new System.Drawing.Point(330, 140);
            this.groupRegularDeductions.Size = new System.Drawing.Size(300, 140);
            this.groupRegularDeductions.Controls.Add(this.lblSSSContrib);
            this.groupRegularDeductions.Controls.Add(this.txtSSSContrib);
            this.groupRegularDeductions.Controls.Add(this.lblPhilHealth);
            this.groupRegularDeductions.Controls.Add(this.txtPhilHealth);
            this.groupRegularDeductions.Controls.Add(this.lblPagIbig);
            this.groupRegularDeductions.Controls.Add(this.txtPagIbig);
            this.groupRegularDeductions.Controls.Add(this.lblIncomeTax);
            this.groupRegularDeductions.Controls.Add(this.txtIncomeTax);

            this.lblSSSContrib.Text = "SSS Contribution:";
            this.lblSSSContrib.AutoSize = true;
            this.lblSSSContrib.Location = new System.Drawing.Point(12, 24);
            this.txtSSSContrib.Location = new System.Drawing.Point(130, 20);
            this.txtSSSContrib.Size = new System.Drawing.Size(150, 22);
            this.txtSSSContrib.ReadOnly = true;

            this.lblPhilHealth.Text = "PhilHealth Contribution:";
            this.lblPhilHealth.AutoSize = true;
            this.lblPhilHealth.Location = new System.Drawing.Point(12, 52);
            this.txtPhilHealth.Location = new System.Drawing.Point(170, 48);
            this.txtPhilHealth.Size = new System.Drawing.Size(110, 22);
            this.txtPhilHealth.ReadOnly = true;

            this.lblPagIbig.Text = "Pag-IBIG Contribution:";
            this.lblPagIbig.AutoSize = true;
            this.lblPagIbig.Location = new System.Drawing.Point(12, 80);
            this.txtPagIbig.Location = new System.Drawing.Point(170, 76);
            this.txtPagIbig.Size = new System.Drawing.Size(110, 22);
            this.txtPagIbig.ReadOnly = true;

            this.lblIncomeTax.Text = "Income Tax Contribution:";
            this.lblIncomeTax.AutoSize = true;
            this.lblIncomeTax.Location = new System.Drawing.Point(12, 108);
            this.txtIncomeTax.Location = new System.Drawing.Point(170, 104);
            this.txtIncomeTax.Size = new System.Drawing.Size(110, 22);
            this.txtIncomeTax.ReadOnly = true;

            // groupOtherDeductions
            this.groupOtherDeductions.Text = "Other Deductions";
            this.groupOtherDeductions.Location = new System.Drawing.Point(330, 300);
            this.groupOtherDeductions.Size = new System.Drawing.Size(300, 220);
            this.groupOtherDeductions.Controls.Add(this.lblSSSLoan);
            this.groupOtherDeductions.Controls.Add(this.txtSSSLoan);
            this.groupOtherDeductions.Controls.Add(this.lblPagibigLoan);
            this.groupOtherDeductions.Controls.Add(this.txtPagibigLoan);
            this.groupOtherDeductions.Controls.Add(this.lblFacultySavingsDeposit);
            this.groupOtherDeductions.Controls.Add(this.txtFacultySavingsDeposit);
            this.groupOtherDeductions.Controls.Add(this.lblFacultySavingsLoan);
            this.groupOtherDeductions.Controls.Add(this.txtFacultySavingsLoan);
            this.groupOtherDeductions.Controls.Add(this.lblSalaryLoan);
            this.groupOtherDeductions.Controls.Add(this.txtSalaryLoan);
            this.groupOtherDeductions.Controls.Add(this.lblOtherLoans);
            this.groupOtherDeductions.Controls.Add(this.txtOtherLoans);

            this.lblSSSLoan.Text = "SSS Loan:";
            this.lblSSSLoan.AutoSize = true;
            this.lblSSSLoan.Location = new System.Drawing.Point(12, 24);
            this.txtSSSLoan.Location = new System.Drawing.Point(140, 20);
            this.txtSSSLoan.Size = new System.Drawing.Size(130, 22);

            this.lblPagibigLoan.Text = "Pag-IBIG Loan:";
            this.lblPagibigLoan.AutoSize = true;
            this.lblPagibigLoan.Location = new System.Drawing.Point(12, 52);
            this.txtPagibigLoan.Location = new System.Drawing.Point(140, 48);
            this.txtPagibigLoan.Size = new System.Drawing.Size(130, 22);

            this.lblFacultySavingsDeposit.Text = "Faculty Savings Deposit:";
            this.lblFacultySavingsDeposit.AutoSize = true;
            this.lblFacultySavingsDeposit.Location = new System.Drawing.Point(12, 80);
            this.txtFacultySavingsDeposit.Location = new System.Drawing.Point(170, 76);
            this.txtFacultySavingsDeposit.Size = new System.Drawing.Size(100, 22);

            this.lblFacultySavingsLoan.Text = "Faculty Savings Loan:";
            this.lblFacultySavingsLoan.AutoSize = true;
            this.lblFacultySavingsLoan.Location = new System.Drawing.Point(12, 108);
            this.txtFacultySavingsLoan.Location = new System.Drawing.Point(170, 104);
            this.txtFacultySavingsLoan.Size = new System.Drawing.Size(100, 22);

            this.lblSalaryLoan.Text = "Salary Loan:";
            this.lblSalaryLoan.AutoSize = true;
            this.lblSalaryLoan.Location = new System.Drawing.Point(12, 136);
            this.txtSalaryLoan.Location = new System.Drawing.Point(140, 132);
            this.txtSalaryLoan.Size = new System.Drawing.Size(130, 22);

            this.lblOtherLoans.Text = "Other Loans:";
            this.lblOtherLoans.AutoSize = true;
            this.lblOtherLoans.Location = new System.Drawing.Point(12, 164);
            this.txtOtherLoans.Location = new System.Drawing.Point(140, 160);
            this.txtOtherLoans.Size = new System.Drawing.Size(130, 22);

            // Deduction summary
            this.groupDeductionSummary.Text = "Deduction Summary";
            this.groupDeductionSummary.Location = new System.Drawing.Point(650, 12);
            this.groupDeductionSummary.Size = new System.Drawing.Size(300, 120);
            this.groupDeductionSummary.Controls.Add(this.lblTotalDeductions);
            this.groupDeductionSummary.Controls.Add(this.txtTotalDeductions);

            this.lblTotalDeductions.Text = "Total Deductions:";
            this.lblTotalDeductions.AutoSize = true;
            this.lblTotalDeductions.Location = new System.Drawing.Point(12, 28);
            this.txtTotalDeductions.Location = new System.Drawing.Point(140, 24);
            this.txtTotalDeductions.Size = new System.Drawing.Size(140, 22);
            this.txtTotalDeductions.ReadOnly = true;

            // Buttons
            this.btnGrossIncome.Text = "GROSS INCOME";
            this.btnGrossIncome.Location = new System.Drawing.Point(12, 410);
            this.btnGrossIncome.Size = new System.Drawing.Size(150, 34);

            this.btnNetIncome.Text = "NET INCOME";
            this.btnNetIncome.Location = new System.Drawing.Point(170, 410);
            this.btnNetIncome.Size = new System.Drawing.Size(150, 34);

            this.btnSave.Text = "SAVE";
            this.btnSave.Location = new System.Drawing.Point(330, 530);
            this.btnSave.Size = new System.Drawing.Size(100, 30);

            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.Location = new System.Drawing.Point(440, 530);
            this.btnUpdate.Size = new System.Drawing.Size(100, 30);

            this.btnNew.Text = "NEW";
            this.btnNew.Location = new System.Drawing.Point(550, 530);
            this.btnNew.Size = new System.Drawing.Size(100, 30);

            // Wire up button events
            this.btnGrossIncome.Click += new System.EventHandler(this.btnGrossIncome_Click);
            this.btnNetIncome.Click += new System.EventHandler(this.btnNetIncome_Click);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);

            // Add all controls to the Form
            this.Controls.Add(this.groupBasicIncome);
            this.Controls.Add(this.groupHonorarium);
            this.Controls.Add(this.groupOtherIncome);
            this.Controls.Add(this.groupSummary);
            this.Controls.Add(this.groupRegularDeductions);
            this.Controls.Add(this.groupOtherDeductions);
            this.Controls.Add(this.groupDeductionSummary);
            this.Controls.Add(this.btnGrossIncome);
            this.Controls.Add(this.btnNetIncome);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnNew);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

