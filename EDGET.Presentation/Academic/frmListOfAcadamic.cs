
using System;
using System.Data;
using System.Windows.Forms;
using EDGET.Business;

namespace EDGET.Presentation.Academic
{
    public partial class frmListOfAcadamic : Form
    {
        private DataTable _dtAcademics;

        public frmListOfAcadamic()
        {
            InitializeComponent();
        }

        private void _RefreshAcademicsList()
        {
            _dtAcademics = clsTeachingRecordBusiness.GetAllTeachingRecords();

            dgvAcadamic.DataSource = _dtAcademics;

            dgvAcadamic.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void frmListOfAcadamic_Load(object sender, EventArgs e)
        {
            _RefreshAcademicsList();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSerach_Click(object sender, EventArgs e)
        {
            _dtAcademics.DefaultView.RowFilter =
         $"Subject LIKE '%{txtFilter.Text.Trim()}%' OR Topic LIKE '%{txtFilter.Text.Trim()}%'";
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {


            _RefreshAcademicsList();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAcadamic.CurrentRow == null)
                return;

            int AcademicID = Convert.ToInt32(dgvAcadamic.CurrentRow.Cells[0].Value);



            _RefreshAcademicsList();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvAcadamic.CurrentRow == null)
                return;

            int AcademicID = Convert.ToInt32(dgvAcadamic.CurrentRow.Cells[0].Value);


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAcadamic.CurrentRow == null)
                return;

            int AcademicID = Convert.ToInt32(dgvAcadamic.CurrentRow.Cells["AcademicID"].Value);

            if (MessageBox.Show(
                "Are you sure you want to delete this Academic?","Confirm Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsEventRecordBusiness.DeleteEventRecord(AcademicID))
                {
                    MessageBox.Show("Deleted Successfully");

                    _RefreshAcademicsList();
                }
                else
                {
                    MessageBox.Show("Delete Failed");
                }
            }
        }

        private void dgvAcadamic_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
