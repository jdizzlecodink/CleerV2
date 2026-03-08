using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CleerV2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void fileSystemWatcher1_Changed(object sender, FileSystemEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e) // select folder button
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog(); //init select file dialog



            if (dialog.ShowDialog() == DialogResult.OK) //open dialog, and if user selects a folder
            {
                string path = dialog.SelectedPath;  //set path

                if (path == null)
                {
                    MessageBox.Show("Path is empty"); //handle null
                }
                else
                {

                    filePathBox.Text = path;
                    filePathBox.ForeColor = Color.Black; //display path
                }
            }



        }

        private void filePathBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) //scan folder button
        {

            var path = filePathBox.Text; //get path

            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("the path was null"); //handle null
                return;

            }


            var files = Directory.GetFiles(path); //use the Directory library to get all files in the folder



            Dictionary<string, string> hash2file = new Dictionary<string, string>(); //init dictionary


            foreach (string file in files) //iterate through each file
            {

                byte[] filebytes = File.ReadAllBytes(file); //get the byte array of the file



                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(filebytes);
                    string hash = Convert.ToHexString(hashBytes); //compute a hash of the file and convert to string

                    if (hash2file.ContainsKey(hash)) //if the dicionary already contains this hash
                    {
                        string origFile = hash2file[hash]; //get the value (file name) of the original hash



                        ListViewItem item = new ListViewItem(origFile); //init list view item columns
                        item.SubItems.Add(file);
                        item.SubItems.Add("X");

                        lstViewFile.Items.Add(item); //add values

                    }
                    else
                    {
                        hash2file.Add(hash, file);//if the hash isnt already in the dictionary then add it
                    }
                }

            }



        }

        private void lstViewFile_DoubleClick(object sender, EventArgs e)
        {


            DeleteForm delete = new DeleteForm(lstViewFile.SelectedItems[0].SubItems[0].Text.ToString(), lstViewFile.SelectedItems[0].SubItems[1].Text.ToString()); //initialize delete form 



            DialogResult result = delete.ShowDialog(); //show delete form


            delete.Dispose(); //close window after action is taken

            if(result != DialogResult.Cancel)
            {
                lstViewFile.SelectedItems[0].Remove(); //remove the row we selected

            }

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
