using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace _10Activity1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Comparebtn_Click(object sender, EventArgs e)
        {
            name.Visible = true;
            name.Text = Usertb.Text;
            User user1 = new User(idtb.Text, passtb.Text);
            user1.verifyLogin(idcomtb.Text, passcomtb.Text);
            
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            User user1 = new User(idtb.Text, passtb.Text);
            Administrator administrator = new Administrator(idtb.Text, idtb.Text, passtb.Text);
            MessageBox.Show("Process successful");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Usertb.Visible = true;
            label6.Visible = true;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Usertb.Visible = false;
            label6.Visible = false;
            name.Visible = false;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
