using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pet_Management
{
    public partial class frmResult : Form
    {
        public frmResult()
        {
            InitializeComponent();
            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;

            listView1.View = View.Details;
            listView1.Columns.Add("Pet Name", 100);
            listView1.Columns.Add("Age", 50);
            listView1.Columns.Add("Species", 100);
            listView1.Columns.Add("Breed", 100);
            listView1.Columns.Add("Gender", 70);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin LoginForm = new frmLogin();
            LoginForm.Show();
            this.Hide();
        }

        private void petsInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPetsInfo resultForm = new frmPetsInfo();
            resultForm.Show();
            this.Hide();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            string petName = txtPetName.Text.Trim();
            string age = txtAge.Text.Trim();
            string species = txtSpecies.Text.Trim();
            string breed = txtBreed.Text.Trim();
            string gender = "";

            
            if (radioMale.Checked)
            {
                gender = "Male";
            }
            else if (radioFemale.Checked)
            {
                gender = "Female";
            }

            
            if (string.IsNullOrEmpty(petName) ||
                string.IsNullOrEmpty(age) ||
                string.IsNullOrEmpty(species) ||
                string.IsNullOrEmpty(breed) ||
                string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please fill in all fields before adding!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            
            listBoxResult.Items.Add("Pet Name: " + petName);
            listBoxResult.Items.Add("Age: " + age);
            listBoxResult.Items.Add("Species: " + species);
            listBoxResult.Items.Add("Breed: " + breed);
            listBoxResult.Items.Add("Gender: " + gender);
            listBoxResult.Items.Add("");

            
            txtPetName.Clear();
            txtAge.Clear();
            txtSpecies.Clear();
            txtBreed.Clear();
            radioMale.Checked = false;
            radioFemale.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            listBoxResult.Items.Clear();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            
            listView1.Items.Clear();

            
            for (int i = 0; i < listBoxResult.Items.Count; i += 6) 
            {
                if (i + 4 < listBoxResult.Items.Count)
                {
                    string petName = listBoxResult.Items[i].ToString().Replace("Pet Name: ", "");
                    string age = listBoxResult.Items[i + 1].ToString().Replace("Age: ", "");
                    string species = listBoxResult.Items[i + 2].ToString().Replace("Species: ", "");
                    string breed = listBoxResult.Items[i + 3].ToString().Replace("Breed: ", "");
                    string gender = listBoxResult.Items[i + 4].ToString().Replace("Gender: ", "");

                    
                    string[] row = { petName, age, species, breed, gender };
                    listView1.Items.Add(new ListViewItem(row));
                }
            }

            
            if (listView1.Items.Count == 0)
            {
                MessageBox.Show("No pet data found. Please add pets first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listBoxResult_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmResult_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
