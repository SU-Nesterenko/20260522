using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Job
{
    public partial class Form1 : Form
    {
        private int role;
        public Form1()
        {
            InitializeComponent();

            if(Authentication.UserIsAdmin())
            {
                usersToolStripMenuItem.Visible = true;
                employeesToolStripMenuItem.Visible = true;
                employersToolStripMenuItem.Visible = true;
                advertisersToolStripMenuItem.Visible = true;
                vacanciesToolStripMenuItem.Visible = true;
                cvsToolStripMenuItem.Visible = true;
                advertisementsToolStripMenuItem.Visible = true;

                menu_enumerations.Visible = true;
            }

            if (Authentication.UserIsEmployer())
            {
                vacanciesToolStripMenuItem.Visible = true;
                cvsToolStripMenuItem.Visible = true;
            }

            if (Authentication.UserIsEmployee())
            {
                vacanciesToolStripMenuItem.Visible = true;
                cvsToolStripMenuItem.Visible = true;
            }

            if (Authentication.UserIsAdvertiser())
            {
                advertisementsToolStripMenuItem.Visible = true;
            }
        }

        public void setRole(int Role)
        {
            this.role = Role;
        }

        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListUnit list = new ListUnit();
            list.MdiParent = this;
            list.Show();
        }

        private void городаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnumerationUnit eu = new EnumerationUnit();
            eu.MdiParent = this;
            eu.Show();
        }

        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WorkersListUnit eu = new WorkersListUnit();
            eu.MdiParent = this;
            eu.Show();
        }

        private void работодателиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployerFormUnit efu = new EmployerFormUnit();
            efu.MdiParent = this;
            efu.Show();
        }

        private void рекламодателиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AdvertisersListUnit alu = new AdvertisersListUnit();
            alu.MdiParent = this;
            alu.Show();
        }
    }
}
