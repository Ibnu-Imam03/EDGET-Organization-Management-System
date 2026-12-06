using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EDGET.Business;
using EDGET.Presentation.Family;

namespace EDGET.Presentation.Children
{
    public partial class frmShowChildren : Form
    {
        clsChildrenBusiness Child;
        public frmShowChildren(int ChildID)
        {
            InitializeComponent();
             Child = clsChildrenBusiness.Find(ChildID);

        }

        private void frmShowChildren_Load(object sender, EventArgs e)
        {
            if (Child != null)
            {
                uC_PersonInfo1.LoadPersonInfo(Child.GetPersonInfo.PersonID);

                txtFamilyID.Text = Child.GetFamilyInfo.FamilyID.ToString();
                txtAge.Text = Child.Age?.ToString() ?? "";
                txtGrade.Text = Child.Grade;
                txtSchoolName.Text = Child.SchoolName;
            }
            else
            {
                MessageBox.Show("Child information not found!","Not Found",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                this.Close();
            }
        }
        private void uC_PersonInfo1_Load(object sender, EventArgs e)
        {

        }

        private void btnViewFamily_Click(object sender, EventArgs e)
        {
            frmShowFamily frm = new frmShowFamily(Child.GetFamilyInfo.FamilyID);
            frm.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
