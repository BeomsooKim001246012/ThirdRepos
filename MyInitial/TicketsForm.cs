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
        private RadioButton radBackStall;
        private RadioButton radBalcony;
        private RadioButton radGeneral;
        private RadioButton radBox;
        private TextBox txtQuantity;
        private CheckBox chkDiscount;
        private Label lblAmount;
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

            if (chkDiscount.Checked)
                { mDiscount = true; }

            if (radBalcony.Checked)
                { mSection = 1; }
            if (radGeneral.Checked)
                { mSection = 2; }
            if (radBox.Checked)
                { mSection = 3; }

            mTicketPrice = new TicketPrice(mSection, mQuantity, mDiscount);

            mTicketPrice.calculatePrice();
            lblAmount.Text = System.Convert.ToString(mTicketPrice.AmountDue);
        }

        private void InitializeComponent()
        {
            this.radBackStall = new System.Windows.Forms.RadioButton();
            this.radBalcony = new System.Windows.Forms.RadioButton();
            this.radGeneral = new System.Windows.Forms.RadioButton();
            this.radBox = new System.Windows.Forms.RadioButton();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.chkDiscount = new System.Windows.Forms.CheckBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // radBackStall
            // 
            this.radBackStall.AutoSize = true;
            this.radBackStall.Location = new System.Drawing.Point(12, 151);
            this.radBackStall.Name = "radBackStall";
            this.radBackStall.Size = new System.Drawing.Size(119, 24);
            this.radBackStall.TabIndex = 0;
            this.radBackStall.TabStop = true;
            this.radBackStall.Text = "Ｂａｃｋ　Ｓｔａｌｌ";
            this.radBackStall.UseVisualStyleBackColor = true;
            this.radBackStall.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radBalcony
            // 
            this.radBalcony.AutoSize = true;
            this.radBalcony.Location = new System.Drawing.Point(13, 22);
            this.radBalcony.Name = "radBalcony";
            this.radBalcony.Size = new System.Drawing.Size(90, 24);
            this.radBalcony.TabIndex = 1;
            this.radBalcony.TabStop = true;
            this.radBalcony.Text = "Balcony";
            this.radBalcony.UseVisualStyleBackColor = true;
            // 
            // radGeneral
            // 
            this.radGeneral.AutoSize = true;
            this.radGeneral.Location = new System.Drawing.Point(12, 72);
            this.radGeneral.Name = "radGeneral";
            this.radGeneral.Size = new System.Drawing.Size(91, 24);
            this.radGeneral.TabIndex = 2;
            this.radGeneral.TabStop = true;
            this.radGeneral.Text = "General";
            this.radGeneral.UseVisualStyleBackColor = true;
            // 
            // radBox
            // 
            this.radBox.AutoSize = true;
            this.radBox.Location = new System.Drawing.Point(12, 102);
            this.radBox.Name = "radBox";
            this.radBox.Size = new System.Drawing.Size(61, 24);
            this.radBox.TabIndex = 3;
            this.radBox.TabStop = true;
            this.radBox.Text = "Box";
            this.radBox.UseVisualStyleBackColor = true;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(87, 193);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 26);
            this.txtQuantity.TabIndex = 4;
            // 
            // chkDiscount
            // 
            this.chkDiscount.AutoSize = true;
            this.chkDiscount.Location = new System.Drawing.Point(131, 103);
            this.chkDiscount.Name = "chkDiscount";
            this.chkDiscount.Size = new System.Drawing.Size(150, 24);
            this.chkDiscount.TabIndex = 5;
            this.chkDiscount.Text = "Senior / Student";
            this.chkDiscount.UseVisualStyleBackColor = true;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new System.Drawing.Point(147, 41);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(40, 20);
            this.lblAmount.TabIndex = 6;
            this.lblAmount.Text = "0.00";
            // 
            // TicketsForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.chkDiscount);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.radBox);
            this.Controls.Add(this.radGeneral);
            this.Controls.Add(this.radBalcony);
            this.Controls.Add(this.radBackStall);
            this.Name = "TicketsForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radBalcony.Checked)
            { mSection = 1; }
            if (radGeneral.Checked)
            { mSection = 2; }
            if (radBox.Checked)
            { mSection = 3; }
            if (radBackStall.Checked)
            { mSection = 4; }
        }
      
        
        }
}

