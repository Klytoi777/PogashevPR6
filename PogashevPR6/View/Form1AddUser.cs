using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PRS6Shumeyko.Model;

namespace PRS6Shumeyko.View
{
    public partial class Form1AddUser : Form
    {
        public Form1AddUser()
        {
            InitializeComponent();
        }

        ModelER ModelER = new ModelER();
        private void Form1AddUser_Load(object sender, EventArgs e)
        {
               
        }
        public void loadForm()
        {
            dataGridView1.DataSource = ModelER.UsersHash.ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (LoginTextBox.Text == ""  ||
               PasswordTextBox.Text == " " ||
               FirstNaemTextBox.Text == " ")
            {
                MessageBox.Show("Заполние все поля");
                return;
            }


            UsersHash usersHash = new UsersHash();
            usersHash.Login = LoginTextBox.Text;
            usersHash.Password = SHA256Builder.ConvertToHash(PasswordTextBox.Text);
            usersHash.FirstName = FirstNaemTextBox.Text;
            try
            {
                ModelER.UsersHash.Add(usersHash);
                ModelER.SaveChanges();
            }
            catch (Exception ex)
            { MessageBox.Show($"Ошибка: {ex}"); return; }
            finally
            { loadForm(); }


            LoginTextBox.Text     = "";
            PasswordTextBox.Text  = "";
            FirstNaemTextBox.Text = "";
            MessageBox.Show("Данные добавлены");


        }

       
        

        private void buttonAuthorization_Click(object sender, EventArgs e)
        {
            Form2Authorization form2 = new Form2Authorization();
            form2.ShowDialog();
        }
    }
}
