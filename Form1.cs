using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Palmenco_IT202WM_Lesson2_Example4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Price_Item_Value priceItemValue = new Price_Item_Value();
        Variables variables = new Variables();


        private void GetPriceItemValue()
        {
            itemnameTxtbox.Text = (priceItemValue.GetItemName());
            priceTxtbox.Text = (priceItemValue.GetPrice());
        }

        private void displayTxtbox(string itemname, string price)
        {
            itemnameTxtbox.Text = itemname;
            priceTxtbox.Text = price;
        }

        private void quantityTxtbox()
        {
            qtyTxtbox.Clear();
            qtyTxtbox.Focus();
        }

        int qty;
        double price;
        double discount_amt = 0;
        double discounted_amt;

        private void quantity_price_Convert()
        {
            qty = Convert.ToInt32(qtyTxtbox.Text);
            price = Convert.ToDouble(priceTxtbox.Text);
        }

        private void computation_Formula_and_Display()
        {
            double total = qty * price;

            discounted_amt = total - discount_amt;

            variables.amount_paid = discounted_amt;
            variables.quantity = qty;
            variables.discount_amt = discount_amt;
            variables.discounted_amt = discounted_amt;

            discounttxtbox.Text = discount_amt.ToString("N2");
            discountedtxtbox.Text = discounted_amt.ToString("N2");
        }

        public void price_item_TextValue(string itemname, string price)
        {
            itemnameTxtbox.Text = itemname;
            priceTxtbox.Text = price;

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void item_name_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void quantity_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Combo Meal A", "89.50");
            quantityTxtbox();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Combo Meal A", "101.50");
            quantityTxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal C", "111.50");
            quantityTxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal D", "120.50");
            quantityTxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 1", "90.50");
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 2", "101.50");
            quantityTxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 3", "123.50");
            quantityTxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal 4", "188.00");
            quantityTxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Combo A", "680.50");
            quantityTxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Budget A", "199.50");
            quantityTxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Solo A", "99.00");
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Double A", "190.50");
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Couple A", "121.50");
            quantityTxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Friend A", "599.50");
            quantityTxtbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Combo D", "91.50");
            quantityTxtbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Couple A", "81.50");
            quantityTxtbox();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Solo A", "71.50");
            quantityTxtbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Double A", "211.50");
            quantityTxtbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Friend A", "576.00");
            quantityTxtbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            displayTxtbox("Meal Combo D", "220.50");
            quantityTxtbox();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.30; 
                computation_Formula_and_Display();
            }
            catch
            {
                MessageBox.Show("Input is Invalid");
                quantityTxtbox();
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.10;
                computation_Formula_and_Display();
            }
            catch
            {
                MessageBox.Show("Input is Invalid");
                quantityTxtbox();
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.30; 
                computation_Formula_and_Display();
            }
            catch
            {
                MessageBox.Show("Input is Invalid");
                quantityTxtbox();
            }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * 0.15; 
                computation_Formula_and_Display();
            }
            catch
            {
                MessageBox.Show("Input is Invalid");
                quantityTxtbox();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 1", "500.99");
            displayListbox.Items.Add(checkBox1.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 2", "550.99");
            displayListbox.Items.Add(checkBox2.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 3", "600.99");
            displayListbox.Items.Add(checkBox3.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 4", "700.50");
            displayListbox.Items.Add(checkBox4.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 5", "500.00");
            displayListbox.Items.Add(checkBox5.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 6", "750.50");
            displayListbox.Items.Add(checkBox6.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 7", "700.00");
            displayListbox.Items.Add(checkBox7.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 8", "850.00");
            displayListbox.Items.Add(checkBox8.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 9", "450.50");
            displayListbox.Items.Add(checkBox9.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 10", "650.50");
            displayListbox.Items.Add(checkBox10.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 11", "575.00");
            displayListbox.Items.Add(checkBox11.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 12", "575.00");
            displayListbox.Items.Add(checkBox12.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 13", "575.00");
            displayListbox.Items.Add(checkBox13.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 14", "575.00");
            displayListbox.Items.Add(checkBox14.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox15_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 15", "575.00");
            displayListbox.Items.Add(checkBox15.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox16_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 16", "575.00");
            displayListbox.Items.Add(checkBox16.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox17_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 17", "575.00");
            displayListbox.Items.Add(checkBox17.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox18_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 18", "575.00");
            displayListbox.Items.Add(checkBox18.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox19_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 19", "575.00");
            displayListbox.Items.Add(checkBox19.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void checkBox20_CheckedChanged(object sender, EventArgs e)
        {
            price_item_TextValue("Meal 20", "575.00");
            displayListbox.Items.Add(checkBox20.Text + " " + priceTxtbox.Text);
            quantityTxtbox();
        }

        private void calculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(cashgivenTxtbox.Text, out double cashProvided))
                {
                    MessageBox.Show("Please enter a valid amount of cash.");
                    return;
                }

                variables.cash_given = cashProvided;
                variables.change = variables.cash_given - variables.amount_paid;
                variables.qty_total += variables.quantity;
                variables.discount_totalgiven += variables.discount_amt;
                variables.discounted_total += variables.discounted_amt;

                changeTxtbox.Text = variables.change.ToString("C");
                amountpaidTxtbox.Text = variables.amount_paid.ToString("C");
                qtyTxtbox.Text = variables.qty_total.ToString();
                discounttxtbox.Text = variables.discount_totalgiven.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


