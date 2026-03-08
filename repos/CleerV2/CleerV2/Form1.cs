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
            FolderBrowserDialog dialog = new FolderBrowserDialog();



            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string path = dialog.SelectedPath;

                if (path == null)
                {
                    MessageBox.Show("hey man this shit is empty");
                }
                else
                {
                    //var msgBox = MessageBox.Show("path: " + path);

                    filePathBox.Text = path;
                    filePathBox.ForeColor = Color.Black;
                }
            }



        }

        private void filePathBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) //scan folder button
        {

            var path = filePathBox.Text;

            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("the path was null");
                return;

            }


            var files = Directory.GetFiles(path);


            Dictionary<string, string> hash2file = new Dictionary<string, string>();


            foreach (string file in files)
            {

                byte[] filebytes = File.ReadAllBytes(file);



                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(filebytes);
                    string hash = Convert.ToHexString(hashBytes);

                    if (hash2file.ContainsKey(hash))
                    {
                        string origFile = hash2file[hash];

                        //TextBox textBox = new TextBox();
                        //textBox.Text = "Duplicate File: " + file;
                        //textBox.Name = file + "txt";
                        //textBox.Width = 400;

                        Button button = new Button();
                        button.Text = " delete this file ";
                        button.Name = file + "btn";
                        button.Width = 400;


                        //ls.Controls.Add(textBox);
                        //gpBoxDupFiles.Controls.Add(button);

                        ListViewItem item = new ListViewItem(origFile);

                        item.SubItems.Add(file);
                        item.SubItems.Add("X");

                        lstViewFile.Items.Add(item);

                        // MessageBox.Show("found dup" + file);
                    }
                    else
                    {
                        hash2file.Add(hash, file);
                    }
                }

            }



        }

        private void lstViewFile_DoubleClick(object sender, EventArgs e)
        {


            DeleteForm  delete = new DeleteForm(lstViewFile.SelectedItems[0].SubItems[0].Text.ToString(), lstViewFile.SelectedItems[0].SubItems[1].Text.ToString());

            

            DialogResult result = delete.ShowDialog();


            delete.Dispose();


            lstViewFile.SelectedItems[0].Remove();

        }
    }
}
