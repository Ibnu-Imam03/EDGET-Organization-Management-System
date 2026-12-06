
using EDGET.Business;
using EDGET.Presentation.Family;
using System;
using System.Windows.Forms;

namespace EDGET.Presentation.Children
{
    public partial class AddEditChildren : Form
    {
        private ClsPersonBusiness _Person;
        private ClsFamilyBusiness _Family;
        private clsChildrenBusiness _Child;
        public enum enMode{AddNew = 0,Update = 1}

        private enMode _Mode;
        public AddEditChildren()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            _Child = new clsChildrenBusiness();
        }

        public AddEditChildren(int childID)
        {
            InitializeComponent();
            _Child = clsChildrenBusiness.Find(childID);
            _Mode = enMode.Update;
        }

        private void AddEditChildren_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                LoadChildInfo();
            }
        }
        private void LoadChildInfo()
        {
            if (_Child == null)
            {
                MessageBox.Show("Child not found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                Close();
                return;
            }

            // Load Person and Family
            _Person = ClsPersonBusiness.GetPersonByID(_Child.PersonID);
            _Family = ClsFamilyBusiness.GetFamilyByID(_Child.FamilyID);

            // Load Child information
            txtPersonID.Text = _Child.PersonID.ToString();
            txtFamilyID.Text = _Child.FamilyID.ToString();
            txtAge.Text = _Child.Age?.ToString() ?? "";
            txtGrade.Text = _Child.Grade;
            txtSchoolName.Text = _Child.SchoolName;
        }
        private void btnFindPerson_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPersonID.Text.Trim(), out int personID))
            {
                MessageBox.Show("Please enter a valid Person ID.","Invalid Input", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            _Person = ClsPersonBusiness.GetPersonByID(personID);

            if (_Person == null)
            {
                MessageBox.Show("Person not found.","Not Found", MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show($"Person Found!\n\n" +$"Person ID: {_Person.PersonID}\n" +$"Full Name: {_Person.FullName}","Person Information",
                MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        private void AddNewPerson_OnPersonSaved(int PersonID)
        {
            txtPersonID.Text = PersonID.ToString();

        }
        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            FrmAddEditPerson frm = new FrmAddEditPerson();
            frm.OnPersonSaved += AddNewPerson_OnPersonSaved;
            frm.ShowDialog();
        }

        private void btnFinFamily_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtFamilyID.Text.Trim(), out int familyID))
            {
                MessageBox.Show("Please enter a valid Family ID.","Invalid Input", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            _Family = ClsFamilyBusiness.GetFamilyByID(familyID);

            if (_Family == null)
            {
                MessageBox.Show("Family not found.","Not Found", MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show($"Family Found!\n\nFamily ID: {_Family.FamilyID}","Family Information",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
        private void OnFamilyCreated(int familyID)
        {
            txtFamilyID.Text = familyID.ToString();
            _Family = ClsFamilyBusiness.GetFamilyByID(familyID);
        }

        private void btnAddNewFamily_Click(object sender, EventArgs e)
        {
            using (var frm = new frmAddEditFamily())
            {
                frm.FamilyCreated += OnFamilyCreated;
                frm.ShowDialog();
            }
        }


        private void Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate Person
            if (_Person == null)
            {
                MessageBox.Show("Please find a valid Person first.");
                txtPersonID.Focus();
                return;
            }

            // Validate Family
            if (_Family == null)
            {
                MessageBox.Show("Please find a valid Family first.");
                txtFamilyID.Focus();
                return;
            }

            // Validate Age
            int? age = null;

            if (!string.IsNullOrWhiteSpace(txtAge.Text))
            {
                if (!int.TryParse(txtAge.Text.Trim(), out int parsedAge) || parsedAge < 0)
                {
                    MessageBox.Show("Please enter a valid Age.");
                    txtAge.Focus();
                    return;
                }

                age = parsedAge;
            }

            // Validate Grade
            if (string.IsNullOrWhiteSpace(txtGrade.Text))
            {
                MessageBox.Show("Please enter Grade.");
                txtGrade.Focus();
                return;
            }

            // Validate School Name
            if (string.IsNullOrWhiteSpace(txtSchoolName.Text))
            {
                MessageBox.Show("Please enter School Name.");
                txtSchoolName.Focus();
                return;
            }

            // Assign values
            _Child.PersonID = _Person.PersonID;
            _Child.FamilyID = _Family.FamilyID;
            _Child.Age = age;
            _Child.Grade = txtGrade.Text.Trim();
            _Child.SchoolName = txtSchoolName.Text.Trim();

            // Save according to mode

            if (_Child.Save()){

               MessageBox.Show(_Mode == enMode.AddNew? "Child added successfully.": "Child updated successfully.","Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Close();
            }
            else
            {
                MessageBox.Show("Operation failed.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
