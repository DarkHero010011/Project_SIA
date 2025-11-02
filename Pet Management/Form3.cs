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
    public partial class frmPetsInfo : Form
    {
        private string connectionString = "server=localhost;user id=root;password='';database=dbpetmanagement";

        public frmPetsInfo()
        {
            InitializeComponent();
        }

        private void frmPetsInfo_Load(object sender, EventArgs e)
        {
            using (var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
            {
                connection.Open();
                var command = new MySql.Data.MySqlClient.MySqlCommand("SELECT * FROM tblpetsinformation", connection);
                var adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(command);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }

        }

        private void petImagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmImages PetImages = new frmImages();
            PetImages.Show();
            this.Hide();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmResult resultForm = new frmResult();
            resultForm.Show();
            this.Hide();
        }
    }
}
