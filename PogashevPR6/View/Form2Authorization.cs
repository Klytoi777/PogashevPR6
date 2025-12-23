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
    public partial class Form2Authorization : Form
    {
        public Form2Authorization()
        {
            InitializeComponent();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            ModelER model = new ModelER();
            if (model.UsersHash.ToList().Any(x => x.Login == LoginTextBox.Text && x.Password == SHA256Builder.ConvertToHash(passwordtextbox.Text)))
            {
                MessageBox.Show("Пользователь найден");
                return;
            }
            else
            {
                MessageBox.Show("Пользователь не найден");
            }
        }
    }
}
