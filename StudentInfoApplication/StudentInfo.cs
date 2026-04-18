using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentNamespace;

namespace StudentNamespace
{
    public class StudentInfo
    {
        private int studentID;
        private string firstName, lastname;
        public int StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }
        public string FirstName
            {
            get { return firstName; }
            set { firstName = value; }
        }
        public string LastName
        {
            get { return lastname; }
            set { lastname = value; }
        }
        public StudentInfo(int studentID, string firstName, string lastName)
        {
            this.studentID = studentID;
            this.firstName = firstName;
            this.lastname = lastName;
        }
        public StudentInfo()
        {
            this.studentID = 0;
            this.firstName = "";
            this.lastname = "";
        }









    }
}
