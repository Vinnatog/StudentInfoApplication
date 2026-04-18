using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentNamespace;

namespace StudentInfoApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int studentID = int.Parse(stuidTB.Text);
            string firstName = FnameTB.Text;
            string lastName = LnameTB.Text;
            StudentInfo student = new StudentInfo(studentID, firstName, lastName);

            if (!string.IsNullOrEmpty(stuidTB.Text) && !string.IsNullOrEmpty(FnameTB.Text) && !string.IsNullOrEmpty(LnameTB.Text))
            {
                StuIDLB.Items.Add(student.StudentID);
                FnameLB.Items.Add(student.FirstName);
                LnameLB.Items.Add(student.LastName);

            }


            else if (string.IsNullOrEmpty(stuidTB.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                stuidTB.Focus();
                stuidTB.Clear();

            }
            else if (string.IsNullOrEmpty(FnameTB.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                FnameTB.Focus();
                FnameTB.Clear();
            }
            else if (string.IsNullOrEmpty(LnameTB.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                LnameTB.Focus();
                LnameTB.Clear();
              
            }
        }
    }
}
                
                    




            
        
