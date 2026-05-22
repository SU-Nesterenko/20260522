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
    public partial class FormAuth : Form
    {
        public FormAuth()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {            
            if(Authentication.LogIn(tb_login.Text, tb_password.Text))
            {
                MessageBox.Show("Пользователь найден");

                //Скрытие окна аутентификации
                this.Visible = false;

                Form1 f = new Form1();
                f.ShowDialog();

                //Очистка окна аутентификации от ранее введённых логина и пароля
                tb_login.Text = "";
                tb_password.Text = "";

                //Отображение окна аутентификации
                this.Visible = true;

                //this.Close();
                //f.setRole(table.Rows[0].Field("RoleID").toString());
            }
            else
            {
                MessageBox.Show("Пользователь не найден");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Text = Authentication.HashPassword("12345");
        }
    }
}
