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
    public partial class FrmAddOrEdit : Form
    {
        public int ContactID = 0;
        Contact_DBEntities db;
        public FrmAddOrEdit()
        {
            InitializeComponent();
            db = new Contact_DBEntities();
        }


        private void FrmAddOrEdit_Load(object sender, EventArgs e)
        {
            if (ContactID==0)
            {
                this.Text = "افزودن مخاطب جدید";
                btnSubmit.Text = "افزودن";
            }
            else
            {
                var Edit=db.My_Contacts.Find(ContactID);
                txtName.Text = Edit.Name;
                txtFamily.Text = Edit.Family;
                txtMobile.Text = Edit.Mobile;
                txtEmail.Text = Edit.Email;
                txtAddress.Text = Edit.Address;
                string FullName=Edit.Name+" "+Edit.Family;
                this.Text =$"ویرایش {FullName}";
                btnSubmit.Text = "ویرایش";
            }
        }
        bool ValidateInput()
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("لطفا نام را وارد کنید!","خطا!",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return false;
            }
            if (txtFamily.Text == "")
            {
                MessageBox.Show("لطفا نام خانوادگی را وارد کنید!", "خطا!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtMobile.Text == "")
            {
                MessageBox.Show("لطفا شماره موبایل را وارد کنید!", "خطا!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                if (ContactID == 0)
                {
                    My_Contacts add = new My_Contacts();
                    add.Name = txtName.Text;
                    add.Family = txtFamily.Text;
                    add.Mobile = txtMobile.Text;
                    add.Email = txtEmail.Text;
                    add.Address = txtAddress.Text;
                    db.My_Contacts.Add(add);
                    db.SaveChanges();
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    My_Contacts Edit = db.My_Contacts.Find(ContactID);
                    Edit.Name = txtName.Text;
                    Edit.Family = txtFamily.Text;
                    Edit.Mobile = txtMobile.Text;
                    Edit.Email = txtEmail.Text;
                    Edit.Address = txtAddress.Text;
                    db.SaveChanges();
                    DialogResult = DialogResult.OK;
                }
            }
        }
    }
}
