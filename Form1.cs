using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticeForm
{
    public partial class PracticeFrm : Form
    {
        public PracticeFrm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int number;
            string Name = txtName.Text;
            string Surname = txtSurname.Text;
            
            number = int.Parse(txtPhone.Text);
            lblWelcome.Text = "Welcome " + Name + " " + Surname + " your phone number is: " + number;

        }
    }
}
