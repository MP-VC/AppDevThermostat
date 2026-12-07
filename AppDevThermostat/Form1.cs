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
using AppDevThermostat.Data;

namespace AppDevThermostat
{
    public partial class HeliosForm : Form
    {
        public HeliosForm()
        {
            var language = System.Configuration.ConfigurationManager.AppSettings["language"];
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(language);
            InitializeComponent();
            HeliosDatabase.Initialize();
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
