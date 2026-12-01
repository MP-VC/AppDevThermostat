using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppDevThermostat
{
    public partial class addButton_Click : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=HeliosDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
        
        public addButton_Click()
        {
            InitializeComponent();
        }

        public addButton_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Rooms VALUES (@Number, @Name, @Floor, @Type)";
        }
    }
}
