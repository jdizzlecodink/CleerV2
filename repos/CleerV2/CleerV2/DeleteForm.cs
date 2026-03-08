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
            duplicateFileLabel.Text = filePath2; //initialize file paths 



        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void origFilebutton_Click(object sender, EventArgs e) //display both file options and give user the option to delete
        {
            var file = origFile.Text; //get value

            try
            {
                File.Delete(file); //delete the file

    
                this.DialogResult = DialogResult.OK; //need to let the Form know the user didnt close the window

                this.Close(); //close this form window 
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.InnerException.Message.ToString()); //show error message if unable to delete file

            }
        }

        private void dupFileButton_Click(object sender, EventArgs e)
        {
            var file = duplicateFileLabel.Text;
            try
            {
                File.Delete(file);

                this.DialogResult = DialogResult.OK;

                this.Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.InnerException.Message.ToString());
            
            }

        }
    }
}
