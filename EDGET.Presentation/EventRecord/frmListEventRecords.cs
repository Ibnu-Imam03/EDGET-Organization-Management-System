
using System;
using System.Data;
using System.Windows.Forms;
using EDGET.Business;

namespace EDGET.Presentation.EventRecord
{
    public partial class frmListEventRecords : Form
    {
        DataTable _dtEventRecords;

        public frmListEventRecords()
        {
            InitializeComponent();
        }

        private void frmListEventRecords_Load(object sender, EventArgs e)
        {
            _dtEventRecords = clsEventRecordBusiness.GetAllEventRecords();

            kryptonDataGridView1.DataSource = _dtEventRecords;

            kryptonDataGridView1.AutoSizeColumnsMode =DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (kryptonDataGridView1.CurrentRow == null)
                return;

            int ID = Convert.ToInt32(kryptonDataGridView1.CurrentRow.Cells["EventRecordID"].Value);

            if (MessageBox.Show("Are you sure you want to delete this event?","Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (clsEventRecordBusiness.DeleteEventRecord(ID))
                {
                    MessageBox.Show("Event deleted successfully.");

                    frmListEventRecords_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Delete failed.");
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (kryptonDataGridView1.CurrentRow == null)
                return;

            int ID = Convert.ToInt32(
                kryptonDataGridView1.CurrentRow.Cells["EventRecordID"].Value);

            var Event = clsEventRecordBusiness.GetEventRecordByID(ID);

            if (Event != null)
            {
                MessageBox.Show(
                    "Event Name: " + Event.EventName +
                    "\nEvent Type: " + Event.EventType +
                    "\nEvent Date: " + Event.EventDate +
                    "\nLocation: " + Event.Location +
                    "\nDescription: " + Event.Description);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (kryptonDataGridView1.CurrentRow == null)
                return;

            int ID = Convert.ToInt32(kryptonDataGridView1.CurrentRow.Cells["EventRecordID"].Value);
            frmAddEditEvent frm = new frmAddEditEvent(ID);
            frm.ShowDialog();


            frmListEventRecords_Load(null, null);
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddEditEvent frm = new frmAddEditEvent();
            frm.ShowDialog();

            frmListEventRecords_Load(null, null);
        }

        private void btnSerach_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtFilter.Text.Trim(), out int ID))
            {
                _dtEventRecords.DefaultView.RowFilter ="EventRecordID = " + ID;
            }
            else
            {
                MessageBox.Show("Enter a valid Event Record ID.");
            }
        }

        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilter.Text))
            {
                _dtEventRecords.DefaultView.RowFilter = "";
            }
        }
    }
}
