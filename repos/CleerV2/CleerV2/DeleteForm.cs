using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CleerV2
{
    public partial class DeleteForm : Form
    {

        public DeleteForm(string filePath1, string filePath2)
        {
            InitializeComponent();


            origFile.Text = filePath1;
            duplicateFileLabel.Text = filePath2;



        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void origFilebutton_Click(object sender, EventArgs e)
        {
            var file = origFile.Text;

            try
            {
                File.Delete(file);

    

                this.Close(); 
                return ;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.InnerException.Message.ToString());

            }
        }

        private void dupFileButton_Click(object sender, EventArgs e)
        {
            var file = duplicateFileLabel.Text;
            try
            {
                File.Delete(file);

                this.Close();
                return ;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.InnerException.Message.ToString());
            
            }

        }
    }
}
