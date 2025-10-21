using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contact_EF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void BindGrid()
        {
            using (Contact_DBEntities db = new Contact_DBEntities())
            {
                dgContact.DataSource = db.My_Contacts.ToList();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmAddOrEdit frm= new FrmAddOrEdit();
            if(frm.ShowDialog() == DialogResult.OK)
            {
                BindGrid();
                MessageBox.Show("مخاطب مورد نظر با موفقیت اضافه شد","تایید",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            string Name = dgContact.CurrentRow.Cells[1].Value.ToString();
            string Family=dgContact.CurrentRow.Cells[2].Value.ToString();
            string FullName=Name+" "+Family;
            if (MessageBox.Show($"آیا از حذف {FullName} اطمینان دارید؟", "هشدار", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                int ContactID = Convert.ToInt32(dgContact.CurrentRow.Cells[0].Value.ToString());
                using (Contact_DBEntities db = new Contact_DBEntities())
                {
                    var Remove = db.My_Contacts.Find(ContactID);
                    db.My_Contacts.Remove(Remove);
                    db.SaveChanges();
                    BindGrid();
                    MessageBox.Show("مخاطب مورد نظر با موفقیت حذف شد", "تایید", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (Contact_DBEntities db=new Contact_DBEntities())
            {
                dgContact.DataSource =db.My_Contacts.Where(x=>x.Name.Contains(txtSearch.Text)||x.Family.Contains(txtSearch.Text)).ToList();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            FrmAddOrEdit frm=new FrmAddOrEdit();
            int ContactID = Convert.ToInt32(dgContact.CurrentRow.Cells[0].Value.ToString());
            frm.ContactID=ContactID;
            if (frm.ShowDialog()==DialogResult.OK)
            {
                BindGrid();
                MessageBox.Show("مخاطب مورد نظر با موفقیت حذف شد", "تایید", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            string time = DateTime.Now.ToString();
            MessageBox.Show(time, "تاریخ");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string timer = DateTime.Now.Date() + DateTime.Now.Timer();
            MessageBox.Show(timer, "تاریخ");
        }
    }
}
