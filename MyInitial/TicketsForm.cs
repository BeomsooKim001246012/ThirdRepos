using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Ticketing
{
    public partial class TicketsForm : Form
    {
        TicketPrice mTicketPrice;
        int mSection = 2;
        int mQuantity = 0;
        private RadioButton radBalcony;
        private RadioButton radGeneral;
        private RadioButton radBox;
        private RadioButton radBackStall;
        private TextBox txtQuantity;
        private Label lblAmount;
        private CheckBox chkDiscount;
        private CheckBox chkChildDiscount;
        private Button cmdCalculate;
        bool mDiscount = false;

        public TicketsForm()
        {
            InitializeComponent();
        }

        private void TicketsForm_Load(object sender, EventArgs e)
        {

        }

        private void cmdCalculate_Click(object sender, EventArgs e)
        {
            mQuantity = int.Parse(txtQuantity.Text);

            if (radBalcony.Checked)
            { mSection = 1; }
            if (radGeneral.Checked)
            { mSection = 2; }
            if (radBox.Checked)
            { mSection = 3; }

            // normal senior/student discount
            mDiscount = chkDiscount.Checked;

            mTicketPrice = new TicketPrice(mSection, mQuantity, mDiscount);
            mTicketPrice.calculatePrice();

            decimal finalAmount = mTicketPrice.AmountDue;

            // child discount branch feature
            if (chkChildDiscount.Checked)
            {
                finalAmount -= 10.0m;
            }

            lblAmount.Text = finalAmount.ToString("0.00");
        }

        private void InitializeComponent()
        {
            this.radBalcony = new System.Windows.Forms.RadioButton();
            this.radGeneral = new System.Windows.Forms.RadioButton();
            this.radBox = new System.Windows.Forms.RadioButton();
            this.radBackStall = new System.Windows.Forms.RadioButton();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.chkDiscount = new System.Windows.Forms.CheckBox();
            this.chkChildDiscount = new System.Windows.Forms.CheckBox();
            this.cmdCalculate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // radBalcony
            // 
            this.radBalcony.AutoSize = true;
            this.radBalcony.Location = new System.Drawing.Point(0, 0);
            this.radBalcony.Name = "radBalcony";
            this.radBalcony.Size = new System.Drawing.Size(90, 24);
            this.radBalcony.TabIndex = 0;
            this.radBalcony.TabStop = true;
            this.radBalcony.Text = "Balcony";
            this.radBalcony.UseVisualStyleBackColor = true;
            // 
            // radGeneral
            // 
            this.radGeneral.AutoSize = true;
            this.radGeneral.Location = new System.Drawing.Point(0, 30);
            this.radGeneral.Name = "radGeneral";
            this.radGeneral.Size = new System.Drawing.Size(91, 24);
            this.radGeneral.TabIndex = 1;
            this.radGeneral.TabStop = true;
            this.radGeneral.Text = "General";
            this.radGeneral.UseVisualStyleBackColor = true;
            // 
            // radBox
            // 
            this.radBox.AutoSize = true;
            this.radBox.Location = new System.Drawing.Point(0, 60);
            this.radBox.Name = "radBox";
            this.radBox.Size = new System.Drawing.Size(61, 24);
            this.radBox.TabIndex = 2;
            this.radBox.TabStop = true;
            this.radBox.Text = "Box";
            this.radBox.UseVisualStyleBackColor = true;
            // 
            // radBackStall
            // 
            this.radBackStall.AutoSize = true;
            this.radBackStall.Location = new System.Drawing.Point(0, 90);
            this.radBackStall.Name = "radBackStall";
            this.radBackStall.Size = new System.Drawing.Size(105, 24);
            this.radBackStall.TabIndex = 3;
            this.radBackStall.TabStop = true;
            this.radBackStall.Text = "Back Stall";
            this.radBackStall.UseVisualStyleBackColor = true;
            this.radBackStall.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(148, 28);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 26);
            this.txtQuantity.TabIndex = 4;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(158, 81);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(40, 20);
            this.lblAmount.TabIndex = 5;
            this.lblAmount.Text = "0.00";
            // 
            // chkDiscount
            // 
            this.chkDiscount.AutoSize = true;
            this.chkDiscount.Location = new System.Drawing.Point(0, 129);
            this.chkDiscount.Name = "chkDiscount";
            this.chkDiscount.Size = new System.Drawing.Size(150, 24);
            this.chkDiscount.TabIndex = 6;
            this.chkDiscount.Text = "Senior / Student";
            this.chkDiscount.UseVisualStyleBackColor = true;
            this.chkDiscount.CheckedChanged += new System.EventHandler(this.chkDiscount_CheckedChanged);
            // 
            // chkChildDiscount
            // 
            this.chkChildDiscount.AutoSize = true;
            this.chkChildDiscount.Location = new System.Drawing.Point(0, 171);
            this.chkChildDiscount.Name = "chkChildDiscount";
            this.chkChildDiscount.Size = new System.Drawing.Size(134, 24);
            this.chkChildDiscount.TabIndex = 7;
            this.chkChildDiscount.Text = "Child below 12";
            this.chkChildDiscount.UseVisualStyleBackColor = true;
            // 
            // cmdCalculate
            // 
            this.cmdCalculate.Click += new System.EventHandler(this.cmdCalculate_Click);
            this.cmdCalculate.Location = new System.Drawing.Point(173, 197);
            this.cmdCalculate.Name = "cmdCalculate";
            this.cmdCalculate.Size = new System.Drawing.Size(75, 23);
            this.cmdCalculate.TabIndex = 8;
            this.cmdCalculate.Text = "Calculate";
            this.cmdCalculate.UseVisualStyleBackColor = true;
            // 
            // TicketsForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Controls.Add(this.cmdCalculate);
            this.Controls.Add(this.chkChildDiscount);
            this.Controls.Add(this.chkDiscount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.radBackStall);
            this.Controls.Add(this.radBox);
            this.Controls.Add(this.radGeneral);
            this.Controls.Add(this.radBalcony);
            this.Name = "TicketsForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkDiscount_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
