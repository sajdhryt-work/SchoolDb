using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolDb
{
    public partial class FrmStudent : Form
    {
        int _studentId;
        public FrmStudent(int studentId = 0)
        {
            InitializeComponent();
            _studentId = studentId;
        }

        private void FrmStudent_Load(object sender, EventArgs e)
        {
            if (_studentId > 0)
            {
                var db = new SchoolDbContext();
                var student = db.Students.Where(x => x.Id == _studentId).Single();

                txtFirstName.Text = student.FirstName;
                txtLastName.Text = student.LastName;
                txtNationalCode.Text = student.NationalCode;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var db = new SchoolDbContext();
            Student student;
            if (_studentId > 0)
            {
                student = db.Students.Where(x => x.Id == _studentId).Single();
            }
            else
            {
                student = new Student();
            }

            student.FirstName = txtFirstName.Text;
            student.LastName = txtLastName.Text;
            student.NationalCode = txtNationalCode.Text;
            if (_studentId <= 0)
                db.Students.Add(student);
            db.SaveChanges();
            
           
        }

        
    }
}
