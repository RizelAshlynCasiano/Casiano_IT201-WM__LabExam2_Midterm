using System;
using System.Drawing;
using System.Windows.Forms;

namespace Casiano_IT201WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        
        int qty;
        double price;
        double discount_amt;
        double discounted_amt;
        int total_quantity = 0; 
        double total_discount_given = 0;
        double total_sales = 0;

 
        TextBox quantitytxtbox;
        TextBox pricetextbox;
        TextBox discounttxtbox;
        TextBox discountedtxtbox;
        TextBox itemnametxtbox;
        TextBox totalQuantityTxtbox;
        TextBox totalDiscountTxtbox;
        TextBox totalSalesTxtbox;
        TextBox cashRenderedTxtbox;
        TextBox changeTxtbox;

        Label name1lbl;
        Label name2lbl;
        PictureBox pictureBox1;
        PictureBox pictureBox2;

        RadioButton seniorRadioButton;
        RadioButton discCardRadioButton;
        RadioButton employeeRadioButton;
        RadioButton noDiscountRadioButton;

        Button addToSummaryButton;
        Button calcChangeButton;

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Text = "Sales Transaction";
            this.ClientSize = new Size(800, 420);

            int leftCol = 10;
            int top = 10;

            var lblItemName = new Label { Location = new Point(leftCol, top - 2), Text = "Item Name:", AutoSize = true };
            var lblPrice = new Label { Location = new Point(leftCol + 210, top - 2), Text = "Price:", AutoSize = true };
            var lblQuantity = new Label { Location = new Point(leftCol + 300, top - 2), Text = "Quantity:", AutoSize = true };
            this.Controls.Add(lblItemName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(lblQuantity);

            itemnametxtbox = new TextBox { Location = new Point(leftCol, top + 16), Width = 200, ReadOnly = true };
            this.Controls.Add(itemnametxtbox);

            pricetextbox = new TextBox { Location = new Point(leftCol + 210, top + 16), Width = 80, Name = "pricetextbox", ReadOnly = true };
            this.Controls.Add(pricetextbox);

            quantitytxtbox = new TextBox { Location = new Point(leftCol + 300, top + 16), Width = 60, Name = "quantitytxtbox" };
            this.Controls.Add(quantitytxtbox);

            var lblDiscount = new Label { Location = new Point(leftCol, top + 50), Text = "Discount:", AutoSize = true };
            var lblDiscounted = new Label { Location = new Point(leftCol + 130, top + 50), Text = "Discounted Total:", AutoSize = true };
            this.Controls.Add(lblDiscount);
            this.Controls.Add(lblDiscounted);

            discounttxtbox = new TextBox { Location = new Point(leftCol, top + 70), Width = 120, ReadOnly = true };
            discountedtxtbox = new TextBox { Location = new Point(leftCol + 130, top + 70), Width = 120, ReadOnly = true };
            this.Controls.Add(discounttxtbox);
            this.Controls.Add(discountedtxtbox);

            var lblSelectItem = new Label { Location = new Point(leftCol, top + 110), Text = "Select Item:", AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 9F, FontStyle.Bold) };
            this.Controls.Add(lblSelectItem);

            name1lbl = new Label { Location = new Point(leftCol, top + 135), Text = "Item 1", Width = 80 };
            pictureBox1 = new PictureBox { Location = new Point(leftCol + 90, top + 125), Size = new Size(64, 64), BackColor = Color.LightGray, Cursor = Cursors.Hand };
            pictureBox1.Click += PictureBox1_Click;
            name2lbl = new Label { Location = new Point(leftCol + 170, top + 135), Text = "Item 2", Width = 80 };
            pictureBox2 = new PictureBox { Location = new Point(leftCol + 260, top + 125), Size = new Size(64, 64), BackColor = Color.LightGray, Cursor = Cursors.Hand };
            pictureBox2.Click += PictureBox2_Click;

            this.Controls.Add(name1lbl);
            this.Controls.Add(pictureBox1);
            this.Controls.Add(name2lbl);
            this.Controls.Add(pictureBox2);

            var lblDiscounts = new Label { Location = new Point(leftCol, top + 210), Text = "Choose Discount:", AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 9F, FontStyle.Bold) };
            this.Controls.Add(lblDiscounts);

            seniorRadioButton = new RadioButton { Location = new Point(leftCol, top + 235), Text = "Senior Citizen" };
            discCardRadioButton = new RadioButton { Location = new Point(leftCol + 140, top + 235), Text = "With Disc. Card" };
            employeeRadioButton = new RadioButton { Location = new Point(leftCol + 300, top + 235), Text = "Employee Disc." };
            noDiscountRadioButton = new RadioButton { Location = new Point(leftCol + 440, top + 235), Text = "No Discount" };

            seniorRadioButton.Click += SeniorRadioButton_Click;
            discCardRadioButton.Click += DiscCardRadioButton_Click;
            employeeRadioButton.Click += EmployeeRadioButton_Click;
            noDiscountRadioButton.Click += NoDiscountRadioButton_Click;

            this.Controls.Add(seniorRadioButton);
            this.Controls.Add(discCardRadioButton);
            this.Controls.Add(employeeRadioButton);
            this.Controls.Add(noDiscountRadioButton);

            var lblTotals = new Label { Location = new Point(leftCol, top + 280), Text = "Running Totals:", AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 9F, FontStyle.Bold) };
            this.Controls.Add(lblTotals);

            var lblTotalQty = new Label { Location = new Point(leftCol, top + 305), Text = "Total Quantity:", AutoSize = true };
            totalQuantityTxtbox = new TextBox { Location = new Point(leftCol + 110, top + 300), Width = 100, ReadOnly = true };

            var lblTotalDiscount = new Label { Location = new Point(leftCol + 220, top + 305), Text = "Total Discount:", AutoSize = true };
            totalDiscountTxtbox = new TextBox { Location = new Point(leftCol + 320, top + 300), Width = 120, ReadOnly = true };

            var lblTotalSales = new Label { Location = new Point(leftCol + 460, top + 305), Text = "Total Sales:", AutoSize = true };
            totalSalesTxtbox = new TextBox { Location = new Point(leftCol + 540, top + 300), Width = 120, ReadOnly = true };

            this.Controls.Add(lblTotalQty);
            this.Controls.Add(totalQuantityTxtbox);
            this.Controls.Add(lblTotalDiscount);
            this.Controls.Add(totalDiscountTxtbox);
            this.Controls.Add(lblTotalSales);
            this.Controls.Add(totalSalesTxtbox);

            addToSummaryButton = new Button { Location = new Point(leftCol + 700, top + 295), Text = "Add to Summary" };
            addToSummaryButton.Click += AddToSummaryButton_Click;
            this.Controls.Add(addToSummaryButton);

            var lblCash = new Label { Location = new Point(leftCol, top + 340), Text = "Cash Rendered:", AutoSize = true };
            cashRenderedTxtbox = new TextBox { Location = new Point(leftCol + 100, top + 336), Width = 120 };
            calcChangeButton = new Button { Location = new Point(leftCol + 230, top + 334), Text = "Calculate Change" };
            calcChangeButton.Click += CalcChangeButton_Click;
            var lblChange = new Label { Location = new Point(leftCol + 370, top + 340), Text = "Change:", AutoSize = true };
            changeTxtbox = new TextBox { Location = new Point(leftCol + 420, top + 336), Width = 120, ReadOnly = true };
            this.Controls.Add(lblCash);
            this.Controls.Add(cashRenderedTxtbox);
            this.Controls.Add(calcChangeButton);
            this.Controls.Add(lblChange);
            this.Controls.Add(changeTxtbox);

            this.Controls.Add(new Label { Location = new Point(leftCol, top + 260), Text = "(Use picture boxes to select items and enter quantity then choose discount).", AutoSize = true });
        }



        private void quantityTxtbox()
        {
            quantitytxtbox.Clear();
            quantitytxtbox.Focus();
        }

        private void quantity_price_Convert()
        {
            qty = Convert.ToInt32(quantitytxtbox.Text);
            price = Convert.ToDouble(pricetextbox.Text);
        }

        private void computation_Formula_and_DisplayData()
        {
            discounted_amt = (qty * price) - discount_amt;
            discounttxtbox.Text = discount_amt.ToString("n");
            discountedtxtbox.Text = discounted_amt.ToString("n");
        }

        public void price_item_TextValue(string itemname, string price)
        {
            itemnametxtbox.Text = itemname;
            pricetextbox.Text = price;
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
          
            price_item_TextValue(name1lbl.Text, "89.50");
            quantityTxtbox();
        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {
            
            price_item_TextValue(name2lbl.Text, "120.00");
            quantityTxtbox();
        }

        
        private void SeniorRadioButton_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.30;
                computation_Formula_and_DisplayData();
                discCardRadioButton.Checked = false;
                employeeRadioButton.Checked = false;
                noDiscountRadioButton.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
            }
        }

        private void DiscCardRadioButton_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.30;
                computation_Formula_and_DisplayData();
                seniorRadioButton.Checked = false;
                employeeRadioButton.Checked = false;
                noDiscountRadioButton.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
            }
        }

        private void EmployeeRadioButton_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.15;
                computation_Formula_and_DisplayData();
     
                seniorRadioButton.Checked = false;
                discCardRadioButton.Checked = false;
                noDiscountRadioButton.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
            }
        }

        private void NoDiscountRadioButton_Click(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.0;
                computation_Formula_and_DisplayData();
             
                seniorRadioButton.Checked = false;
                discCardRadioButton.Checked = false;
                employeeRadioButton.Checked = false;
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
            }
        }

        private void AddToSummaryButton_Click(object sender, EventArgs e)
        {
      
            total_quantity += qty;
            total_discount_given += discount_amt;
            total_sales += discounted_amt;

            totalQuantityTxtbox.Text = total_quantity.ToString();
            totalDiscountTxtbox.Text = total_discount_given.ToString("n");
            totalSalesTxtbox.Text = total_sales.ToString("n");
        }

        private void CalcChangeButton_Click(object sender, EventArgs e)
        {
            try
            {
                double cash = Convert.ToDouble(cashRenderedTxtbox.Text);
                double change = cash - total_sales;
                changeTxtbox.Text = change.ToString("n");
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
            }
        }
    }
}
