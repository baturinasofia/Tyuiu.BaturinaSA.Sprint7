using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.BaturinaSA.Sprint7.V8.Lib;

namespace Tyuiu.BaturinaSA.Sprint7.V8
{
    public partial class FormInput : Form
    {

        public FormInput()
        {
            InitializeComponent();
        }
        public Driver Driver { get; private set; }

        private void buttonSave_BSA_Click(object sender, EventArgs e)
        {
            {
                Driver.TabNumber = textBoxTabNumber_BSA.Text;
                Driver.LastName = textBoxLastName_BSA.Text;
                Driver.FirstName = textBoxFirstName_BSA.Text;
                Driver.MiddleName = textBoxMiddleName_BSA.Text;
                Driver.BirthDate = dateTimePickerBirthDate_BSA.Value;
                Driver.Experience = int.Parse(textBoxExperience_BSA.Text);
                Driver.Salary = decimal.Parse(textBoxSalary_BSA.Text);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void buttonCancel_BSA_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void textBoxTabNumber_BSA_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
