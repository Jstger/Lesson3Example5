using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Activity5_Payslip
{
    public partial class Activity5_PrintFrm : Form
    {
        public Activity5_PrintFrm()
        {
            InitializeComponent();
        }
        public ListBox DisplayListBox => displayListbox;
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
