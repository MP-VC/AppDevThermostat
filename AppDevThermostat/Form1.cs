using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;

namespace AppDevThermostat
{
    public partial class HeliosForm : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=HeliosDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public HeliosForm()
        {
            var language = System.Configuration.ConfigurationManager.AppSettings["language"];
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(language);
            InitializeComponent();
        }

        public void addButton_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Rooms VALUES (@Number, @Name, @Floor, @Type)";
        }

        private void LanguageCBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var changeLanguage = new ChangeLanguage();
            switch (LanguageCBox.SelectedIndex)
            {
                case 0:
                    changeLanguage.UpdateConfig("language", "en");
                    break;
                case 1:
                    changeLanguage.UpdateConfig("language", "fr");
                    break;
                case 2:
                    changeLanguage.UpdateConfig("language", "es");
                    break;
            }
            Application.Restart();
        }
    }
}
