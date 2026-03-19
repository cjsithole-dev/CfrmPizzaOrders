using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CfrmPizzaOrders
{
    public partial class CfrmPizzaOrders : Form
    {
        // ---- class level variables ----
        string toppings = "";
        string size = "";
        string additionalOptions = "None";
        string pizzaOrder = "";

        public CfrmPizzaOrders()
        {
            InitializeComponent();

            // add items to combo box
            cmbAdditionalOptions.Items.Add("None");
            cmbAdditionalOptions.Items.Add("Extra Cheese");
            cmbAdditionalOptions.Items.Add("Garlic Dip");
            cmbAdditionalOptions.Items.Add("Soft Drink");
            cmbAdditionalOptions.SelectedIndex = 0;  // default

            // ensure additionalOptions has the initial selected value
            UpdateAdditionalOptions();
        }

        private void PizzaSizeCheckedChanged(object sender, EventArgs e)
        {
            if (radSmall.Checked)
                size = radSmall.Text;
            else if (radMedium.Checked)
                size = radMedium.Text;
            else if (radLarge.Checked)
                size = radLarge.Text;
        }

        // ---- toppings event handler ----
        private void ToppingsCheckedChanged(object sender, EventArgs e)
        {
            toppings = ""; // reset each time to avoid duplicates

            if (chkChicken.Checked)
                toppings += chkChicken.Text + ", ";
            if (chkVegMix.Checked)
                toppings += chkVegMix.Text + ", ";
            if (chkMeatEaters.Checked)
                toppings += chkMeatEaters.Text + ", ";
            if (chkPineapple.Checked)
                toppings += chkPineapple.Text + ", ";
            if (chkOnions.Checked)
                toppings += chkOnions.Text + ", ";

            // remove last comma if not empty
            if (toppings.EndsWith(", "))
                toppings = toppings.Substring(0, toppings.Length - 2);
        }

        // central update used by any combo event
        private void UpdateAdditionalOptions()
        {
            additionalOptions = cmbAdditionalOptions.SelectedItem?.ToString() ?? "None";
        }

        // ---- combo box handlers ----
        // Keep SelectedValueChanged (if Designer wired this) and also provide SelectedIndexChanged.
        private void cmbAdditionalOptions_SelectedValueChanged(object sender, EventArgs e)
        {
            UpdateAdditionalOptions();
        }

        private void cmbAdditionalOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAdditionalOptions();
        }

        // ---- add to order button ----
        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(size) || string.IsNullOrEmpty(toppings))
            {
                MessageBox.Show("Please select a size and at least one topping!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string order = size + " Pizza with " + toppings;

                if (!string.IsNullOrEmpty(additionalOptions) && additionalOptions != "None")
                    order += " + " + additionalOptions;

                lstbxOrderSummary.Items.Add(order);
                lstbxOrderSummary.Items.Add("------------------");
            }
        }

        // ---- place order button ----
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || lstbxOrderSummary.Items.Count == 0)
            {
                MessageBox.Show("Enter customer name and add at least one order!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                pizzaOrder = "";
                foreach (object item in lstbxOrderSummary.Items)
                {
                    pizzaOrder += item.ToString() + "\n";
                }

                MessageBox.Show("Thank you " + txtName.Text +
                    "! \nYour Order:\n" + pizzaOrder,
                    "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}