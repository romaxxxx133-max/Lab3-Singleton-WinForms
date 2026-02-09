using System;
using SingletonLib;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTestForm1_Click(object sender, EventArgs e)
        {
            Logger.Instance.Log("Form1: click");

            var res = DbManager.Instance.Query("SELECT * FROM Users (Form1)");
            var path = DocumentSaver.Instance.Save("form1.txt", res);

            lblInfo.Text =
                "Saved: " + path +
                " | Logger hash: " + Logger.Instance.GetHashCode();
        }

        private void btnOpenForm2_Click(object sender, EventArgs e)
        {
            Logger.Instance.Log("Form1: open Form2");
            new Form2().Show();
        }
    }
}
