using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaOrderProject
{
    public partial class PizzaOrderForm : Form
    {
        public PizzaOrderForm()
        {
            InitializeComponent();
        }
      void  UpdateOrderSummary()
        {
            UpdateSize();
            UpdateCrust();
            UpdateToppings();   
            UpdateWhereToEat();
            UpdateTotalPrice();

        }
        void RestForm()
        {
            // rest Groups.
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbCrust.Enabled = true;
            gbWhereToEat.Enabled = true;

            // rest Size.
            rbSizeMedium.Checked = true;

            // rest Crust Type.
            rbThinCrust.Checked = true;

            // rest Toppings.
            chkExtraChesse.Checked = false;
            chkMushrooms.Checked = false;
            chkTomatos.Checked = false;
            chkOnion.Checked = false;
            chkOlives.Checked = false;
            chkGreenPapers.Checked = false;

            // rest Where To Eat.
            rbEatIn.Checked = true;

            // rest Order Pizza Button.
            btOrderPizza.Enabled = true;

        }
        float GetSizePrice()
        {
            if (rbSizeSmall.Checked)
            {
                return Convert.ToSingle(rbSizeSmall.Tag);
            }
            else if (rbSizeMedium.Checked)
            {
                return Convert.ToSingle(rbSizeMedium.Tag);

            }
            else
            {
                return Convert.ToSingle(rbSizeLarge.Tag);

            }
        }
        float GetToppingsPrice()
        {
            float ToppingsTotalPrice = 0;

            if (chkExtraChesse.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkExtraChesse.Tag);
            }
            if (chkMushrooms.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkMushrooms.Tag);
            }
            if (chkTomatos.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkTomatos.Tag);
            }
            if (chkOnion.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkOnion.Tag);
            }
            if (chkOlives.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkOlives.Tag);
            }
            if (chkGreenPapers.Checked)
            {
                ToppingsTotalPrice += Convert.ToSingle(chkGreenPapers.Tag);
            }
            return ToppingsTotalPrice;
        }
        float GetCrustPrice()
        {
            if (rbThinCrust.Checked)
            {
                return Convert.ToSingle(rbThinCrust.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThickCrust.Tag);
            }
        }
        float CalculateTotalPrice()
        {
            return GetSizePrice() + GetToppingsPrice() + GetCrustPrice();
        }
        void UpdateTotalPrice()
        {
            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSizeSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbSizeMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if (rbSizeLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThinCrust.Checked)
            {
                lblCrustType.Text = "Thin Crust.";
                return;
            }
            if (rbThickCrust.Checked)
            {
                lblCrustType.Text = "Thick Crust.";
                return;
            }
        }
        void UpdateWhereToEat()
        {
            if (rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In.";
                return;
            }
            else
            {
                lblWhereToEat.Text = "Take Out.";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string stToppings = "";

            if(chkExtraChesse.Checked)
            {
                stToppings = "Extra Chesse";
            }
            if (chkMushrooms.Checked)
            {
                stToppings += ", Mushrooms";
            }
            if (chkTomatos.Checked)
            {
                stToppings += ", Tomatos";
            }
            if (chkOnion.Checked)
            {
                stToppings += ", Onion";
            }
            if (chkOlives.Checked)
            {
                stToppings += ", Olives";
            }
            if (chkGreenPapers.Checked)
            {
                stToppings += ", GreenPapers";
            }

            if (stToppings.StartsWith(","))
            {
                stToppings = stToppings.Substring(1, stToppings.Length - 1).Trim();
            }
            
            if(stToppings == "")
            {
                stToppings = "No Toppings";
            }

            lblToppings.Text = stToppings;
        }

        private void rdSizeSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rdSizeMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize(); 
        }

        private void rdSizeLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        
        private void rdCrustThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rdCrustThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkExraChesse_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void chkGreenPapers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rdTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void btOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btOrderPizza.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbCrust.Enabled = false;
                gbWhereToEat.Enabled = false;   

            }
            else

                MessageBox.Show("Update your order", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void btRestForm_Click(object sender, EventArgs e)
        {
            RestForm();
        }

        private void PizzaOrderForm_Load(object sender, EventArgs e)
        {
            
            UpdateOrderSummary();
        }
    }
}
