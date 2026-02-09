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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnTestForm2_Click(object sender, EventArgs e)
        {
            Logger.Instance.Log("Form2: click");

            var res = DbManager.Instance.Query("SELECT * FROM Orders (Form2)");
            var path = DocumentSaver.Instance.Save("form2.txt", res);

            lblInfo2.Text =
                "Saved: " + path +
                " | Logger hash: " + Logger.Instance.GetHashCode();
        }
    }
}
