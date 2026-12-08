
using System;
using System.Windows.Forms;
using EDGET.Business;

namespace EDGET.Presentation.EventRecord
{
    public partial class frmAddEditEvent : Form
    {
        clsEventRecordBusiness _EventRecord = new clsEventRecordBusiness();

        // Add New
        public frmAddEditEvent()
        {
            InitializeComponent();
        }

        // Update
        public frmAddEditEvent(int EventRecordID)
        {
            InitializeComponent();

            _EventRecord = clsEventRecordBusiness.GetEventRecordByID(EventRecordID);
        }

        private void frmAddEditEvent_Load(object sender, EventArgs e)
        {
            txtEventrecord.ReadOnly = true;

            cbExcutiveID.Items.Add("4");
            cbExcutiveID.Items.Add("5");
            cbExcutiveID.Items.Add("6");
            cbExcutiveID.Items.Add("7");

            cbType.Items.Add("Meeting");
            cbType.Items.Add("Ziyara");
            cbType.Items.Add("Education");
            cbType.Items.Add("Training");
            cbType.Items.Add("Workshop");
            cbType.Items.Add("Fundraising");

            if (_EventRecord.Mode == clsEventRecordBusiness.enMode.Update)
            {
                txtEventrecord.Text = _EventRecord.EventRecordID.ToString();

                cbExcutiveID.Text = _EventRecord.LedByExecutiveID.ToString();
                txtName.Text = _EventRecord.EventName;
                cbType.Text = _EventRecord.EventType;
                dtpDate.Value = _EventRecord.EventDate;
                txtLocation.Text = _EventRecord.Location;
                txtDescription.Text = _EventRecord.Description;
                cbIsActive.Checked = _EventRecord.Status;
            }
            else
            {
                cbIsActive.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbExcutiveID.SelectedIndex == -1 || cbType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please fill in the required fields.");
                return;
            }

            _EventRecord.LedByExecutiveID = Convert.ToInt32(cbExcutiveID.Text);
            _EventRecord.EventName = txtName.Text;
            _EventRecord.EventType = cbType.Text;
            _EventRecord.EventDate = dtpDate.Value;
            _EventRecord.Location = txtLocation.Text;
            _EventRecord.Description = txtDescription.Text;
            _EventRecord.Status = cbIsActive.Checked;

            if (_EventRecord.Save())
            {
                MessageBox.Show("Event Record saved successfully.");
            }
            else
            {
                MessageBox.Show("Error saving Event Record.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbIsActive_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
