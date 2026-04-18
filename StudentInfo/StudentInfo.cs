using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfo
{
    internal class StudentInfo
    {
        private string studentID;
        private string firstName;
        private string lastName;

        // Default constructor
        public StudentInfo()
        {
            this.studentID = "";
            this.firstName = "";
            this.lastName = "";
        }

        // Overloaded constructor
        public StudentInfo(string studentID, string firstName, string lastName)
        {
            this.studentID = studentID;
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public string StudentID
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
            get { return lastName; }
            set { lastName = value; }
        }
    }
}
    

