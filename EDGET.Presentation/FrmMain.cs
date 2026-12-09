
using EDGET.Business;
using EDGET.Presentation.Academic;
using EDGET.Presentation.Children;
using EDGET.Presentation.EventRecord;
using EDGET.Presentation.Family;
using EDGET.Presentation.Members;
using System;
using System.Windows.Forms;

namespace EDGET.Presentation
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
           

        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void LoadFormInPanel(Form frm)
        {
            pnlContent.Controls.Clear();

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(frm);
            frm.Show();
        }
       

        private void btnPeople_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = false;

            //FrmListOfPeople frm = new FrmListOfPeople();
            //frm.Show();
            LoadFormInPanel(new FrmListOfPeople());

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = !pnlSidebar.Visible;

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            pnlSidebar.Visible = true;
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = false;
            LoadFormInPanel(new FrmMembersList());
        }

        private void btnFamily_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = false;
            LoadFormInPanel(new FrmListFamilies());

            //FrmListFamilies frm = new FrmListFamilies();

            //frm.Show();
        }

        private void btnChildren_Click(object sender, EventArgs e)
        {
            
            pnlSidebar.Visible = false;
            LoadFormInPanel(new frmListOfChildren());
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = false;
            LoadFormInPanel(new frmListEventRecords());
        }

        private void btnAcademic_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = false;
            LoadFormInPanel(new frmListOfAcadamic());
        }

        private void btnZiyara_Click(object sender, EventArgs e)
        {

        }
    }
}
