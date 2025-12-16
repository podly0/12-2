using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CustomerMaintenance
{


    public partial class frmAddCustomer : Form
    {


        public frmAddCustomer()
        {
            InitializeComponent();
        }

        public Customer customer;

        public Customer GetNewCustomer()
        {
            this.ShowDialog();
            return customer;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

            if (IsValidData())
            {
                customer = new ()
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Email = txtEmail.Text
                };
                this.Close();
            }

        }

        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += Validator.IsPresent(txtEmail.Text, nameof(Customer.FirstName));
            errorMessage += Validator.IsPresent(txtEmail.Text, nameof(Customer.LastName));
            errorMessage += Validator.IsPresent(txtEmail.Text, nameof(Customer.Email));
            errorMessage += Validator.IsValidEmail(txtEmail.Text, "Email");

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }

            return success;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
