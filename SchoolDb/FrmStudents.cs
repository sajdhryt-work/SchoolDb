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
    public partial class FrmStudents : Form
    {
        public FrmStudents()
        {
            InitializeComponent();
        }

        private void FrmStudents_Load(object sender, EventArgs e)
        {
            FillDgv();
        }

        private void FillDgv()
        {
            var db = new SchoolDbContext();
            dataGridView1.DataSource = db.Students
                .Where(x => x.IsDeleted == false)
                .Where(x => x.FirstName.Contains(txtSearch.Text))
                .ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new FrmStudent().ShowDialog();
            FillDgv();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if(e.ColumnIndex == dataGridView1.Columns[ColDelete.Name].Index)
            {
                var id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;

                var db = new SchoolDbContext();

                var student = db.Students.Where(x => x.Id == id).Single();
                student.IsDeleted = true;
                student.DeletedTime = DateTime.Now;
                db.SaveChanges();

                FillDgv();
            }
            if (e.ColumnIndex == dataGridView1.Columns[ColEdit.Name].Index)
            {
                var id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;

                new FrmStudent(id).ShowDialog();
                FillDgv();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillDgv();
        }
    }
}
