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
using AppDevThermostat.Models;
using AppDevThermostat.Repositories;

namespace AppDevThermostat
{
    public partial class HeliosForm : Form
    {
        private RoomRepository roomRepository = new RoomRepository();
        private TemperatureRepository temperatureRepository = new TemperatureRepository();
        private DataGridView RoomsGrid = new DataGridView();
        private int? editingRoomID = null;
        private Button RecordTemperatureButton = new Button();
        private Button SaveDesiredTemperatureButton = new Button();
        public HeliosForm()
        {
            var language = System.Configuration.ConfigurationManager.AppSettings["language"];
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(language);
            InitializeComponent();
            HeliosDatabase.Initialize();
            SetupRoomManagement();
            LoadRooms();
            LoadTemperatureData();
        }
        public void addButton_Click(object sender, EventArgs e)
        {
            if (editingRoomID.HasValue)
            {
                editingRoomID = null;
                ClearRoomFields();
                MessageBox.Show("Editing cancelled.");
                return;
            }

            Room room = ReadRoomInput(null);

            if (room == null)
            {
                return;
            }

            try
            {
                roomRepository.Add(room);

                MessageBox.Show("Room added successfully.");

                ClearRoomFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to add room: " + ex.Message);
            }
        }

        private void editRoomButton_Click(object sender, EventArgs e)
        {
            if (!editingRoomID.HasValue)
            {
                if (RoomsGrid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a room to edit.");
                    return;
                }

                int roomID = Convert.ToInt32(
                    RoomsGrid.SelectedRows[0].Cells["RoomID"].Value
                );

                Room room = roomRepository.GetById(roomID);

                if (room == null)
                {
                    MessageBox.Show("Room not found.");
                    LoadRooms();
                    return;
                }

                editingRoomID = room.RoomID;

                RoomNumTXTBox.Text = room.RoomNumber;
                RoomNameTXTBox.Text = room.RoomName;
                FloorTXTBox.Text = room.Floor.ToString();
                RoomTypeCBox.SelectedItem = room.RoomType;

                MessageBox.Show("Make your changes, then click Edit again to save.");
                return;
            }

            Room updatedRoom = ReadRoomInput(editingRoomID);

            if (updatedRoom == null)
            {
                return;
            }

            try
            {
                roomRepository.Update(updatedRoom);

                MessageBox.Show("Room updated successfully.");

                editingRoomID = null;
                ClearRoomFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update room: " + ex.Message);
            }
        }

        private void deleteRoomButton_Click(object sender, EventArgs e)
        {
            if (RoomsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a room to delete.");
                return;
            }

            int roomID = Convert.ToInt32(
                RoomsGrid.SelectedRows[0].Cells["RoomID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this room?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    roomRepository.Delete(roomID);

                    MessageBox.Show("Room deleted successfully.");

                    editingRoomID = null;
                    ClearRoomFields();
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to delete room: " + ex.Message);
                }
            }
        }

        private Room ReadRoomInput(int? roomID)
        {
            if (string.IsNullOrWhiteSpace(RoomNumTXTBox.Text))
            {
                MessageBox.Show("Please enter a room number.");
                return null;
            }

            if (string.IsNullOrWhiteSpace(RoomNameTXTBox.Text))
            {
                MessageBox.Show("Please enter a room name.");
                return null;
            }

            if (string.IsNullOrWhiteSpace(FloorTXTBox.Text))
            {
                MessageBox.Show("Please enter a floor.");
                return null;
            }

            int floor;

            if (!int.TryParse(FloorTXTBox.Text, out floor))
            {
                MessageBox.Show("Floor must be a valid number.");
                return null;
            }

            if (RoomTypeCBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a room type.");
                return null;
            }

            string roomNumber = RoomNumTXTBox.Text.Trim();

            if (roomRepository.RoomNumberExists(roomNumber, roomID))
            {
                MessageBox.Show("That room number is already being used.");
                return null;
            }

            Room room = new Room();

            if (roomID.HasValue)
            {
                room.RoomID = roomID.Value;
            }

            room.RoomNumber = roomNumber;
            room.RoomName = RoomNameTXTBox.Text.Trim();
            room.Floor = floor;
            room.RoomType = RoomTypeCBox.SelectedItem.ToString();

            return room;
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

        private void SetupRoomManagement()
        {
            if (RoomTypeCBox.Items.Count == 0)
            {
                RoomTypeCBox.Items.AddRange(new object[]
                {
            "Office",
            "Classroom",
            "Storage",
            "Laboratory",
            "Meeting Room",
            "Other"
                });
            }

            RoomsGrid.Location = new Point(10, 225);
            RoomsGrid.Size = new Size(760, 180);
            RoomsGrid.ReadOnly = true;
            RoomsGrid.AllowUserToAddRows = false;
            RoomsGrid.AllowUserToDeleteRows = false;
            RoomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            RoomsGrid.MultiSelect = false;
            RoomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            RoomsGrid.RowHeadersVisible = false;

            RoomsGrid.Columns.Add("RoomID", "Room ID");
            RoomsGrid.Columns.Add("RoomNumber", "Room Number");
            RoomsGrid.Columns.Add("RoomName", "Room Name");
            RoomsGrid.Columns.Add("Floor", "Floor");
            RoomsGrid.Columns.Add("RoomType", "Room Type");

            RoomsGrid.Columns["RoomID"].Visible = false;

            RoomsTab.Controls.Add(RoomsGrid);

            AddRoomButton.Click += addButton_Click;
            EditRoomButton.Click += editRoomButton_Click;
            DeleteRoomButton.Click += deleteRoomButton_Click;

            TCUpdateBTN.Click += TCUpdateBTN_Click;
            TCResetBTN.Click += TCResetBTN_Click;
            THRefreshBTN.Click += THRefreshBTN_Click;
            ARefreshBTN.Click += ARefreshBTN_Click;

            SelectRoomCBox.SelectedIndexChanged += SelectRoomCBox_SelectedIndexChanged;
            TCSelectRoomCBox.SelectedIndexChanged += TCSelectRoomCBox_SelectedIndexChanged;

            CurrentTempNumUpDown.DecimalPlaces = 1;
            DesiredTempNumUpDown.DecimalPlaces = 1;

            RecordTemperatureButton.Text = "Record Temperature";
            RecordTemperatureButton.Location = new Point(579, 105);
            RecordTemperatureButton.Size = new Size(180, 28);
            RoomsTab.Controls.Add(RecordTemperatureButton);

            SaveDesiredTemperatureButton.Text = "Save Desired Temperature";
            SaveDesiredTemperatureButton.Location = new Point(579, 140);
            SaveDesiredTemperatureButton.Size = new Size(180, 28);
            RoomsTab.Controls.Add(SaveDesiredTemperatureButton);

            RecordTemperatureButton.Click += RecordTemperatureButton_Click;
            SaveDesiredTemperatureButton.Click += SaveDesiredTemperatureButton_Click;
        }

        private void LoadRooms()
        {
            List<Room> rooms = roomRepository.GetAll();

            RoomsGrid.Rows.Clear();

            foreach (Room room in rooms)
            {
                RoomsGrid.Rows.Add(
                    room.RoomID,
                    room.RoomNumber,
                    room.RoomName,
                    room.Floor,
                    room.RoomType
                );
            }

            SelectRoomCBox.DataSource = new List<Room>(rooms);
            SelectRoomCBox.DisplayMember = "RoomNumber";
            SelectRoomCBox.ValueMember = "RoomID";

            THSelectRoomCBox.DataSource = new List<Room>(rooms);
            THSelectRoomCBox.DisplayMember = "RoomNumber";
            THSelectRoomCBox.ValueMember = "RoomID";

            TCSelectRoomCBox.DataSource = new List<Room>(rooms);
            TCSelectRoomCBox.DisplayMember = "RoomNumber";
            TCSelectRoomCBox.ValueMember = "RoomID";
        }
        private void ClearRoomFields()
        {
            RoomNumTXTBox.Clear();
            RoomNameTXTBox.Clear();
            FloorTXTBox.Clear();
            RoomTypeCBox.SelectedIndex = -1;
        }

        private void RecordTemperature(int roomID, double temperature)
        {
            try
            {
                temperatureRepository.AddReading(roomID, temperature);

                MessageBox.Show("Temperature reading saved.");

                LoadTemperatureData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save temperature: " + ex.Message);
            }
        }


        private void TCUpdateBTN_Click(object sender, EventArgs e)
        {
            if (TCSelectRoomCBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            int roomID = Convert.ToInt32(TCSelectRoomCBox.SelectedValue);
            double desiredTemperature = Convert.ToDouble(TCDesiredTempNumUpDown.Value);

            try
            {
                temperatureRepository.SetDesiredTemperature(roomID, desiredTemperature);

                ControlStatusLabel.Text = "Desired temperature updated.";

                LoadTemperatureData();
                UpdateRoomDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update temperature: " + ex.Message);
            }
        }

        private void TCResetBTN_Click(object sender, EventArgs e)
        {
            if (TCSelectRoomCBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            int roomID = Convert.ToInt32(TCSelectRoomCBox.SelectedValue);

            double? desiredTemperature = temperatureRepository.GetDesiredTemperature(roomID);

            if (desiredTemperature.HasValue)
            {
                TCDesiredTempNumUpDown.Value = Convert.ToDecimal(desiredTemperature.Value);
                ControlStatusLabel.Text = "Temperature setting restored.";
            }
            else
            {
                MessageBox.Show("No saved temperature setting exists for this room.");
            }
        }

        private void TCSelectRoomCBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TCSelectRoomCBox.SelectedValue == null ||
                TCSelectRoomCBox.SelectedValue is DataRowView)
            {
                return;
            }

            int roomID = Convert.ToInt32(TCSelectRoomCBox.SelectedValue);

            double? currentTemperature = temperatureRepository.GetLatestTemperature(roomID);
            double? desiredTemperature = temperatureRepository.GetDesiredTemperature(roomID);

            if (currentTemperature.HasValue)
            {
                TCCurrentTempPrintLBL.Text = currentTemperature.Value.ToString("0.0") + " °C";
            }
            else
            {
                TCCurrentTempPrintLBL.Text = "No reading available";
            }

            if (desiredTemperature.HasValue)
            {
                TCDesiredTempNumUpDown.Value = Convert.ToDecimal(desiredTemperature.Value);
            }
        }

        private void SelectRoomCBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoomDetails();
        }

        private void UpdateRoomDetails()
        {
            if (SelectRoomCBox.SelectedValue == null ||
                SelectRoomCBox.SelectedValue is DataRowView)
            {
                return;
            }

            int roomID = Convert.ToInt32(SelectRoomCBox.SelectedValue);

            double? currentTemperature = temperatureRepository.GetLatestTemperature(roomID);
            double? desiredTemperature = temperatureRepository.GetDesiredTemperature(roomID);

            RDCurrentTempLBL.Text = currentTemperature.HasValue
                ? "Current temperature: " + currentTemperature.Value.ToString("0.0") + " °C"
                : "Current temperature: No reading";

            RDDesiredTempLBL.Text = desiredTemperature.HasValue
                ? "Desired temperature: " + desiredTemperature.Value.ToString("0.0") + " °C"
                : "Desired temperature: Not configured";

            if (currentTemperature.HasValue && desiredTemperature.HasValue)
            {
                RDStatusLBL.Text = Math.Abs(currentTemperature.Value - desiredTemperature.Value) <= 1
                    ? "Status: Normal"
                    : "Status: Temperature difference detected";
            }
            else
            {
                RDStatusLBL.Text = "Status: Insufficient temperature data";
            }
        }

        private void LoadTemperatureData()
        {
            DashboardGrid.Rows.Clear();
            AlertsGrid.Rows.Clear();

            List<Room> rooms = roomRepository.GetAll();

            foreach (Room room in rooms)
            {
                double? current = temperatureRepository.GetLatestTemperature(room.RoomID);
                double? desired = temperatureRepository.GetDesiredTemperature(room.RoomID);

                string currentText = current.HasValue
                    ? current.Value.ToString("0.0") + " °C"
                    : "N/A";

                string desiredText = desired.HasValue
                    ? desired.Value.ToString("0.0") + " °C"
                    : "N/A";

                string status = "No data";

                if (current.HasValue && desired.HasValue)
                {
                    status = Math.Abs(current.Value - desired.Value) <= 1
                        ? "Normal"
                        : "Attention";
                }

                DashboardGrid.Rows.Add(
                    room.RoomNumber,
                    room.RoomName,
                    currentText,
                    desiredText,
                    status
                );

                if (current.HasValue && desired.HasValue &&
                    Math.Abs(current.Value - desired.Value) > 1)
                {
                    AlertsGrid.Rows.Add(
                        room.RoomNumber,
                        room.RoomName,
                        currentText,
                        desiredText,
                        status
                    );
                }
            }
        }

        private void ARefreshBTN_Click(object sender, EventArgs e)
        {
            LoadTemperatureData();
        }

        private void THRefreshBTN_Click(object sender, EventArgs e)
        {
            if (THSelectRoomCBox.SelectedValue == null ||
                THSelectRoomCBox.SelectedValue is DataRowView)
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            int roomID = Convert.ToInt32(THSelectRoomCBox.SelectedValue);

            DateTime startDate = THStartDatePicker.Value.Date;
            DateTime endDate = THDatePicker.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("The start date cannot be after the end date.");
                return;
            }

            try
            {
                DataTable history = temperatureRepository.GetTemperatureHistory(
                    roomID,
                    startDate,
                    endDate
                );

                THGrid.Rows.Clear();

                foreach (DataRow row in history.Rows)
                {
                    THGrid.Rows.Add(
                        row["ReadingDate"],
                        row["ReadingTime"],
                        row["Temperature"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load temperature history: " + ex.Message);
            }
        }

        private void RecordTemperatureButton_Click(object sender, EventArgs e)
        {
            if (RoomsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            int roomID = Convert.ToInt32(RoomsGrid.SelectedRows[0].Cells["RoomID"].Value);

            try
            {
                RecordTemperature(roomID, (double)CurrentTempNumUpDown.Value);

                if (SelectRoomCBox.SelectedValue != null &&
                    !(SelectRoomCBox.SelectedValue is DataRowView) &&
                    Convert.ToInt32(SelectRoomCBox.SelectedValue) == roomID)
                {
                    UpdateRoomDetails();
                }

                MessageBox.Show("Temperature recorded successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to record temperature: " + ex.Message);
            }
        }

        private void SaveDesiredTemperatureButton_Click(object sender, EventArgs e)
        {
            if (RoomsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a room.");
                return;
            }

            int roomID = Convert.ToInt32(
                RoomsGrid.SelectedRows[0].Cells["RoomID"].Value
            );

            try
            {
                temperatureRepository.SetDesiredTemperature(
                    roomID,
                    (double)DesiredTempNumUpDown.Value
                );

                LoadTemperatureData();
                MessageBox.Show("Desired temperature saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save desired temperature: " + ex.Message);
            }
        }
    }
}
