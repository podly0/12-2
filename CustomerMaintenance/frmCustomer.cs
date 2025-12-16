namespace CustomerMaintenance
{
    public partial class frmCustomer : Form
    {
        // frmCustomer constructor
        public frmCustomer()
        {
            InitializeComponent();
        }

        private List<Customer> customers = new();
        private void frmCustomer_Load(object sender, EventArgs e)
        {
            customers = CustomerDB.GetCustomers();
            FillCustomerBox();
        }

        private void FillCustomerBox()
        {
            lstCustomers.Items.Clear();
            foreach (Customer c in customers)
            {
                lstCustomers.Items.Add(c.GetDisplayText("\t"));
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddCustomer newCustomer = new();
            Customer customer = newCustomer.GetNewCustomer();
            if (!string.IsNullOrEmpty(customer.FirstName))
            {
                if (customers.Contains(customer))
                {
                    MessageBox.Show(
                        $"{customer.FirstName} {customer.LastName} is already in the list.",
                        "Unable to add");
                }
                else
                {
                    customers.Add(customer);
                    CustomerDB.SaveCustomers(customers);
                    FillCustomerBox();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int i = lstCustomers.SelectedIndex;
            if (i != -1)
            {
               Customer customer = customers[i];
                string message = "are you sure you want to delete " + customer.FirstName + "?";
                DialogResult button = MessageBox.Show(message, "confirm delete", MessageBoxButtons.YesNo);
                if (button == DialogResult.Yes)
                {
                    customers.Remove(customer);
                    CustomerDB.SaveCustomers(customers); 
                    FillCustomerBox();
                }
            }
        }
    }
}