using EDGET.Business;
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

namespace EDGET.Presentation.Children
{
    public partial class frmListOfChildren : Form
    {
        public frmListOfChildren()
        {
            InitializeComponent();


            dgvChildren.Dock = DockStyle.Fill;
        }


        private void showChildrenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvChildren.CurrentRow == null)
            {
                MessageBox.Show("Please select a child first.");
                return;
            }

            int ChildID = Convert.ToInt32(dgvChildren.CurrentRow.Cells[0].Value);
            frmShowChildren frm = new frmShowChildren(ChildID);

            frm.ShowDialog();
        }

        private void frmListOfChildren_Load(object sender, EventArgs e)
        {
            DataTable dt = clsChildrenBusiness.GetAllChildren();

            if (dt == null)
            {
                MessageBox.Show("Error loading children.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

                return;
            }

            dgvChildren.DataSource = dt;
          
            dgvChildren.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChildren.AllowUserToAddRows = false;
            dgvChildren.AllowUserToDeleteRows = false;
            dgvChildren.ReadOnly = true;
            dgvChildren.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChildren.MultiSelect = false;
            dgvChildren.RowHeadersVisible = false;
        }

      

        private void dgvChildren_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void addNewChildToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (AddEditChildren frm = new AddEditChildren())
            {
                frm.ShowDialog();
            }
            frmListOfChildren_Load(null, null);
        }

        private void updateChildToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvChildren.RowCount > 0)
            {
                int childID = Convert.ToInt32(dgvChildren.CurrentRow.Cells["ChildID"].Value);

                using (var frm = new AddEditChildren(childID))
                {
                    frm.ShowDialog();
                }

                frmListOfChildren_Load(null, null);
            }
        }

        private void deleteChildToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvChildren.CurrentRow == null)
            {
                MessageBox.Show("Please select a Child first.","No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int childID = Convert.ToInt32(dgvChildren.CurrentRow.Cells["ChildID"].Value);

            if (MessageBox.Show("Are you sure you want to delete this Child?","Confirm Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            if (clsChildrenBusiness.Delete(childID))
            {
                MessageBox.Show("Child deleted successfully.","Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmListOfChildren_Load(null, null);

            }
            else
            {
                MessageBox.Show("Failed to delete Child.","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
