using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplicationS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            double eng = Convert.ToDouble(engtxt.Text);
            double math = Convert.ToDouble(mathtxt.Text);
            double sci = Convert.ToDouble(scitxt.Text);
            double fil = Convert.ToDouble(filtxt.Text);
            double his = Convert.ToDouble(histxt.Text);

            double average = (eng + math + sci + fil + his) / 5;

            lblStatus.Text = (average >= 75.00) ? "The student passed" : "The student failed";
            lblStatus.Visible = true;

            lblResult.Text = "The result average of " + txtName.Text + "\nis" + average.ToString("F2") + ".";
            lblResult.Visible = true;

            try
            {

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all grades");
            }

        }
    }
}
