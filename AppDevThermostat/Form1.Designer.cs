namespace AppDevThermostat
{
    partial class HeliosForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TabMenu = new System.Windows.Forms.TabControl();
            this.DashboardTab = new System.Windows.Forms.TabPage();
            this.DashboardGrid = new System.Windows.Forms.DataGridView();
            this.RoomNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Current = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Desired = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomsTab = new System.Windows.Forms.TabPage();
            this.DeleteRoomButton = new System.Windows.Forms.Button();
            this.EditRoomButton = new System.Windows.Forms.Button();
            this.AddRoomButton = new System.Windows.Forms.Button();
            this.DesiredTempLabel = new System.Windows.Forms.Label();
            this.CurrentTempLabel = new System.Windows.Forms.Label();
            this.DesiredTempNumUpDown = new System.Windows.Forms.NumericUpDown();
            this.CurrentTempNumUpDown = new System.Windows.Forms.NumericUpDown();
            this.RoomTypeCBox = new System.Windows.Forms.ComboBox();
            this.FloorTXTBox = new System.Windows.Forms.TextBox();
            this.RoomNameTXTBox = new System.Windows.Forms.TextBox();
            this.RoomNumTXTBox = new System.Windows.Forms.TextBox();
            this.RoomTypeLabel = new System.Windows.Forms.Label();
            this.FloorLabel = new System.Windows.Forms.Label();
            this.RoomNameLabel = new System.Windows.Forms.Label();
            this.RoomNumLabel = new System.Windows.Forms.Label();
            this.RoomDetailTab = new System.Windows.Forms.TabPage();
            this.RDStatusLBL = new System.Windows.Forms.Label();
            this.RDDesiredTempLBL = new System.Windows.Forms.Label();
            this.RDCurrentTempLBL = new System.Windows.Forms.Label();
            this.RDSelectRoomLBL = new System.Windows.Forms.Label();
            this.SelectRoomCBox = new System.Windows.Forms.ComboBox();
            this.TempetureHistoryTab = new System.Windows.Forms.TabPage();
            this.THRefreshBTN = new System.Windows.Forms.Button();
            this.THGrid = new System.Windows.Forms.DataGridView();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Temperature = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.THDatePicker = new System.Windows.Forms.DateTimePicker();
            this.THToLBL = new System.Windows.Forms.Label();
            this.THStartDatePicker = new System.Windows.Forms.DateTimePicker();
            this.THFromLBL = new System.Windows.Forms.Label();
            this.THSelectRoomCBox = new System.Windows.Forms.ComboBox();
            this.THSelectRoomLBL = new System.Windows.Forms.Label();
            this.TemperureControlTab = new System.Windows.Forms.TabPage();
            this.ControlStatusLabel = new System.Windows.Forms.Label();
            this.TCResetBTN = new System.Windows.Forms.Button();
            this.TCUpdateBTN = new System.Windows.Forms.Button();
            this.TCDesiredTempNumUpDown = new System.Windows.Forms.NumericUpDown();
            this.TCDesiredTempLBL = new System.Windows.Forms.Label();
            this.TCCurrentTempPrintLBL = new System.Windows.Forms.Label();
            this.TCCurrentTempLBL = new System.Windows.Forms.Label();
            this.TCSelectRoomCBox = new System.Windows.Forms.ComboBox();
            this.TCSelectRoomLBL = new System.Windows.Forms.Label();
            this.AlertsTab = new System.Windows.Forms.TabPage();
            this.ARefreshBTN = new System.Windows.Forms.Button();
            this.AlertsGrid = new System.Windows.Forms.DataGridView();
            this.AlertsRoomNumberColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AlertsRoomNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AlertsCurrentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AlertsDesiredColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AlertsStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TabMenu.SuspendLayout();
            this.DashboardTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DashboardGrid)).BeginInit();
            this.RoomsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DesiredTempNumUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CurrentTempNumUpDown)).BeginInit();
            this.RoomDetailTab.SuspendLayout();
            this.TempetureHistoryTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.THGrid)).BeginInit();
            this.TemperureControlTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TCDesiredTempNumUpDown)).BeginInit();
            this.AlertsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AlertsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // TabMenu
            // 
            this.TabMenu.Controls.Add(this.DashboardTab);
            this.TabMenu.Controls.Add(this.RoomsTab);
            this.TabMenu.Controls.Add(this.RoomDetailTab);
            this.TabMenu.Controls.Add(this.TempetureHistoryTab);
            this.TabMenu.Controls.Add(this.TemperureControlTab);
            this.TabMenu.Controls.Add(this.AlertsTab);
            this.TabMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabMenu.Location = new System.Drawing.Point(0, 0);
            this.TabMenu.Name = "TabMenu";
            this.TabMenu.SelectedIndex = 0;
            this.TabMenu.Size = new System.Drawing.Size(800, 450);
            this.TabMenu.TabIndex = 0;
            // 
            // DashboardTab
            // 
            this.DashboardTab.Controls.Add(this.DashboardGrid);
            this.DashboardTab.Location = new System.Drawing.Point(4, 22);
            this.DashboardTab.Name = "DashboardTab";
            this.DashboardTab.Padding = new System.Windows.Forms.Padding(10);
            this.DashboardTab.Size = new System.Drawing.Size(792, 424);
            this.DashboardTab.TabIndex = 0;
            this.DashboardTab.Text = "Dashboard";
            this.DashboardTab.UseVisualStyleBackColor = true;
            // 
            // DashboardGrid
            // 
            this.DashboardGrid.AllowUserToAddRows = false;
            this.DashboardGrid.AllowUserToDeleteRows = false;
            this.DashboardGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DashboardGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DashboardGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RoomNumber,
            this.RoomName,
            this.Current,
            this.Desired,
            this.Status});
            this.DashboardGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DashboardGrid.Location = new System.Drawing.Point(10, 10);
            this.DashboardGrid.MultiSelect = false;
            this.DashboardGrid.Name = "DashboardGrid";
            this.DashboardGrid.ReadOnly = true;
            this.DashboardGrid.RowHeadersVisible = false;
            this.DashboardGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DashboardGrid.Size = new System.Drawing.Size(772, 404);
            this.DashboardGrid.TabIndex = 0;
            // 
            // RoomNumber
            // 
            this.RoomNumber.HeaderText = "Room Number";
            this.RoomNumber.Name = "RoomNumber";
            this.RoomNumber.ReadOnly = true;
            // 
            // RoomName
            // 
            this.RoomName.HeaderText = "Room Name";
            this.RoomName.Name = "RoomName";
            this.RoomName.ReadOnly = true;
            // 
            // Current
            // 
            this.Current.HeaderText = "Current Temperature";
            this.Current.Name = "Current";
            this.Current.ReadOnly = true;
            // 
            // Desired
            // 
            this.Desired.HeaderText = "Desired Temperature";
            this.Desired.Name = "Desired";
            this.Desired.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // RoomsTab
            // 
            this.RoomsTab.Controls.Add(this.DeleteRoomButton);
            this.RoomsTab.Controls.Add(this.EditRoomButton);
            this.RoomsTab.Controls.Add(this.AddRoomButton);
            this.RoomsTab.Controls.Add(this.DesiredTempLabel);
            this.RoomsTab.Controls.Add(this.CurrentTempLabel);
            this.RoomsTab.Controls.Add(this.DesiredTempNumUpDown);
            this.RoomsTab.Controls.Add(this.CurrentTempNumUpDown);
            this.RoomsTab.Controls.Add(this.RoomTypeCBox);
            this.RoomsTab.Controls.Add(this.FloorTXTBox);
            this.RoomsTab.Controls.Add(this.RoomNameTXTBox);
            this.RoomsTab.Controls.Add(this.RoomNumTXTBox);
            this.RoomsTab.Controls.Add(this.RoomTypeLabel);
            this.RoomsTab.Controls.Add(this.FloorLabel);
            this.RoomsTab.Controls.Add(this.RoomNameLabel);
            this.RoomsTab.Controls.Add(this.RoomNumLabel);
            this.RoomsTab.Location = new System.Drawing.Point(4, 22);
            this.RoomsTab.Name = "RoomsTab";
            this.RoomsTab.Padding = new System.Windows.Forms.Padding(3);
            this.RoomsTab.Size = new System.Drawing.Size(792, 424);
            this.RoomsTab.TabIndex = 1;
            this.RoomsTab.Text = "Rooms";
            this.RoomsTab.UseVisualStyleBackColor = true;
            // 
            // DeleteRoomButton
            // 
            this.DeleteRoomButton.Location = new System.Drawing.Point(257, 189);
            this.DeleteRoomButton.Name = "DeleteRoomButton";
            this.DeleteRoomButton.Size = new System.Drawing.Size(95, 26);
            this.DeleteRoomButton.TabIndex = 14;
            this.DeleteRoomButton.Text = "Delete Room";
            this.DeleteRoomButton.UseVisualStyleBackColor = true;
            // 
            // EditRoomButton
            // 
            this.EditRoomButton.Location = new System.Drawing.Point(151, 189);
            this.EditRoomButton.Name = "EditRoomButton";
            this.EditRoomButton.Size = new System.Drawing.Size(95, 26);
            this.EditRoomButton.TabIndex = 13;
            this.EditRoomButton.Text = "Edit Room";
            this.EditRoomButton.UseVisualStyleBackColor = true;
            // 
            // AddRoomButton
            // 
            this.AddRoomButton.Location = new System.Drawing.Point(45, 189);
            this.AddRoomButton.Name = "AddRoomButton";
            this.AddRoomButton.Size = new System.Drawing.Size(95, 26);
            this.AddRoomButton.TabIndex = 12;
            this.AddRoomButton.Text = "Add Room";
            this.AddRoomButton.UseVisualStyleBackColor = true;
            // 
            // DesiredTempLabel
            // 
            this.DesiredTempLabel.AutoSize = true;
            this.DesiredTempLabel.Location = new System.Drawing.Point(446, 69);
            this.DesiredTempLabel.Name = "DesiredTempLabel";
            this.DesiredTempLabel.Size = new System.Drawing.Size(109, 13);
            this.DesiredTempLabel.TabIndex = 11;
            this.DesiredTempLabel.Text = "Desired Temperature:";
            // 
            // CurrentTempLabel
            // 
            this.CurrentTempLabel.AutoSize = true;
            this.CurrentTempLabel.Location = new System.Drawing.Point(446, 39);
            this.CurrentTempLabel.Name = "CurrentTempLabel";
            this.CurrentTempLabel.Size = new System.Drawing.Size(107, 13);
            this.CurrentTempLabel.TabIndex = 10;
            this.CurrentTempLabel.Text = "Current Temperature:";
            // 
            // DesiredTempNumUpDown
            // 
            this.DesiredTempNumUpDown.DecimalPlaces = 1;
            this.DesiredTempNumUpDown.Location = new System.Drawing.Point(559, 66);
            this.DesiredTempNumUpDown.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.DesiredTempNumUpDown.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.DesiredTempNumUpDown.Name = "DesiredTempNumUpDown";
            this.DesiredTempNumUpDown.Size = new System.Drawing.Size(120, 20);
            this.DesiredTempNumUpDown.TabIndex = 9;
            // 
            // CurrentTempNumUpDown
            // 
            this.CurrentTempNumUpDown.DecimalPlaces = 1;
            this.CurrentTempNumUpDown.Location = new System.Drawing.Point(559, 36);
            this.CurrentTempNumUpDown.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.CurrentTempNumUpDown.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.CurrentTempNumUpDown.Name = "CurrentTempNumUpDown";
            this.CurrentTempNumUpDown.Size = new System.Drawing.Size(120, 20);
            this.CurrentTempNumUpDown.TabIndex = 8;
            // 
            // RoomTypeCBox
            // 
            this.RoomTypeCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RoomTypeCBox.FormattingEnabled = true;
            this.RoomTypeCBox.Location = new System.Drawing.Point(132, 133);
            this.RoomTypeCBox.Name = "RoomTypeCBox";
            this.RoomTypeCBox.Size = new System.Drawing.Size(150, 21);
            this.RoomTypeCBox.TabIndex = 7;
            // 
            // FloorTXTBox
            // 
            this.FloorTXTBox.Location = new System.Drawing.Point(132, 99);
            this.FloorTXTBox.Name = "FloorTXTBox";
            this.FloorTXTBox.Size = new System.Drawing.Size(150, 20);
            this.FloorTXTBox.TabIndex = 6;
            // 
            // RoomNameTXTBox
            // 
            this.RoomNameTXTBox.Location = new System.Drawing.Point(132, 65);
            this.RoomNameTXTBox.Name = "RoomNameTXTBox";
            this.RoomNameTXTBox.Size = new System.Drawing.Size(150, 20);
            this.RoomNameTXTBox.TabIndex = 5;
            // 
            // RoomNumTXTBox
            // 
            this.RoomNumTXTBox.Location = new System.Drawing.Point(132, 35);
            this.RoomNumTXTBox.Name = "RoomNumTXTBox";
            this.RoomNumTXTBox.Size = new System.Drawing.Size(150, 20);
            this.RoomNumTXTBox.TabIndex = 4;
            // 
            // RoomTypeLabel
            // 
            this.RoomTypeLabel.AutoSize = true;
            this.RoomTypeLabel.Location = new System.Drawing.Point(42, 136);
            this.RoomTypeLabel.Name = "RoomTypeLabel";
            this.RoomTypeLabel.Size = new System.Drawing.Size(65, 13);
            this.RoomTypeLabel.TabIndex = 3;
            this.RoomTypeLabel.Text = "Room Type:";
            // 
            // FloorLabel
            // 
            this.FloorLabel.AutoSize = true;
            this.FloorLabel.Location = new System.Drawing.Point(42, 102);
            this.FloorLabel.Name = "FloorLabel";
            this.FloorLabel.Size = new System.Drawing.Size(33, 13);
            this.FloorLabel.TabIndex = 2;
            this.FloorLabel.Text = "Floor:";
            // 
            // RoomNameLabel
            // 
            this.RoomNameLabel.AutoSize = true;
            this.RoomNameLabel.Location = new System.Drawing.Point(42, 68);
            this.RoomNameLabel.Name = "RoomNameLabel";
            this.RoomNameLabel.Size = new System.Drawing.Size(69, 13);
            this.RoomNameLabel.TabIndex = 1;
            this.RoomNameLabel.Text = "Room Name:";
            // 
            // RoomNumLabel
            // 
            this.RoomNumLabel.AutoSize = true;
            this.RoomNumLabel.Location = new System.Drawing.Point(42, 38);
            this.RoomNumLabel.Name = "RoomNumLabel";
            this.RoomNumLabel.Size = new System.Drawing.Size(78, 13);
            this.RoomNumLabel.TabIndex = 0;
            this.RoomNumLabel.Text = "Room Number:";
            // 
            // RoomDetailTab
            // 
            this.RoomDetailTab.Controls.Add(this.RDStatusLBL);
            this.RoomDetailTab.Controls.Add(this.RDDesiredTempLBL);
            this.RoomDetailTab.Controls.Add(this.RDCurrentTempLBL);
            this.RoomDetailTab.Controls.Add(this.RDSelectRoomLBL);
            this.RoomDetailTab.Controls.Add(this.SelectRoomCBox);
            this.RoomDetailTab.Location = new System.Drawing.Point(4, 22);
            this.RoomDetailTab.Name = "RoomDetailTab";
            this.RoomDetailTab.Padding = new System.Windows.Forms.Padding(3);
            this.RoomDetailTab.Size = new System.Drawing.Size(792, 424);
            this.RoomDetailTab.TabIndex = 2;
            this.RoomDetailTab.Text = "Room Detail";
            this.RoomDetailTab.UseVisualStyleBackColor = true;
            // 
            // RDStatusLBL
            // 
            this.RDStatusLBL.AutoSize = true;
            this.RDStatusLBL.Location = new System.Drawing.Point(40, 154);
            this.RDStatusLBL.Name = "RDStatusLBL";
            this.RDStatusLBL.Size = new System.Drawing.Size(40, 13);
            this.RDStatusLBL.TabIndex = 4;
            this.RDStatusLBL.Text = "Status:";
            // 
            // RDDesiredTempLBL
            // 
            this.RDDesiredTempLBL.AutoSize = true;
            this.RDDesiredTempLBL.Location = new System.Drawing.Point(40, 109);
            this.RDDesiredTempLBL.Name = "RDDesiredTempLBL";
            this.RDDesiredTempLBL.Size = new System.Drawing.Size(109, 13);
            this.RDDesiredTempLBL.TabIndex = 3;
            this.RDDesiredTempLBL.Text = "Desired Temperature:";
            // 
            // RDCurrentTempLBL
            // 
            this.RDCurrentTempLBL.AutoSize = true;
            this.RDCurrentTempLBL.Location = new System.Drawing.Point(40, 75);
            this.RDCurrentTempLBL.Name = "RDCurrentTempLBL";
            this.RDCurrentTempLBL.Size = new System.Drawing.Size(107, 13);
            this.RDCurrentTempLBL.TabIndex = 2;
            this.RDCurrentTempLBL.Text = "Current Temperature:";
            // 
            // RDSelectRoomLBL
            // 
            this.RDSelectRoomLBL.AutoSize = true;
            this.RDSelectRoomLBL.Location = new System.Drawing.Point(40, 30);
            this.RDSelectRoomLBL.Name = "RDSelectRoomLBL";
            this.RDSelectRoomLBL.Size = new System.Drawing.Size(71, 13);
            this.RDSelectRoomLBL.TabIndex = 1;
            this.RDSelectRoomLBL.Text = "Select Room:";
            // 
            // SelectRoomCBox
            // 
            this.SelectRoomCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SelectRoomCBox.FormattingEnabled = true;
            this.SelectRoomCBox.Location = new System.Drawing.Point(151, 23);
            this.SelectRoomCBox.Name = "SelectRoomCBox";
            this.SelectRoomCBox.Size = new System.Drawing.Size(180, 21);
            this.SelectRoomCBox.TabIndex = 0;
            // 
            // TempetureHistoryTab
            // 
            this.TempetureHistoryTab.Controls.Add(this.THRefreshBTN);
            this.TempetureHistoryTab.Controls.Add(this.THGrid);
            this.TempetureHistoryTab.Controls.Add(this.THDatePicker);
            this.TempetureHistoryTab.Controls.Add(this.THToLBL);
            this.TempetureHistoryTab.Controls.Add(this.THStartDatePicker);
            this.TempetureHistoryTab.Controls.Add(this.THFromLBL);
            this.TempetureHistoryTab.Controls.Add(this.THSelectRoomCBox);
            this.TempetureHistoryTab.Controls.Add(this.THSelectRoomLBL);
            this.TempetureHistoryTab.Location = new System.Drawing.Point(4, 22);
            this.TempetureHistoryTab.Name = "TempetureHistoryTab";
            this.TempetureHistoryTab.Padding = new System.Windows.Forms.Padding(3);
            this.TempetureHistoryTab.Size = new System.Drawing.Size(792, 424);
            this.TempetureHistoryTab.TabIndex = 3;
            this.TempetureHistoryTab.Text = "Temperature History";
            this.TempetureHistoryTab.UseVisualStyleBackColor = true;
            // 
            // THRefreshBTN
            // 
            this.THRefreshBTN.Location = new System.Drawing.Point(25, 360);
            this.THRefreshBTN.Name = "THRefreshBTN";
            this.THRefreshBTN.Size = new System.Drawing.Size(110, 28);
            this.THRefreshBTN.TabIndex = 7;
            this.THRefreshBTN.Text = "Refresh";
            this.THRefreshBTN.UseVisualStyleBackColor = true;
            // 
            // THGrid
            // 
            this.THGrid.AllowUserToAddRows = false;
            this.THGrid.AllowUserToDeleteRows = false;
            this.THGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.THGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.THGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Date,
            this.Time,
            this.Temperature});
            this.THGrid.Location = new System.Drawing.Point(25, 105);
            this.THGrid.MultiSelect = false;
            this.THGrid.Name = "THGrid";
            this.THGrid.ReadOnly = true;
            this.THGrid.RowHeadersVisible = false;
            this.THGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.THGrid.Size = new System.Drawing.Size(735, 245);
            this.THGrid.TabIndex = 6;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            // 
            // Time
            // 
            this.Time.HeaderText = "Time";
            this.Time.Name = "Time";
            this.Time.ReadOnly = true;
            // 
            // Temperature
            // 
            this.Temperature.HeaderText = "Temperature (°C)";
            this.Temperature.Name = "Temperature";
            this.Temperature.ReadOnly = true;
            // 
            // THDatePicker
            // 
            this.THDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.THDatePicker.Location = new System.Drawing.Point(355, 61);
            this.THDatePicker.Name = "THDatePicker";
            this.THDatePicker.Size = new System.Drawing.Size(150, 20);
            this.THDatePicker.TabIndex = 5;
            // 
            // THToLBL
            // 
            this.THToLBL.AutoSize = true;
            this.THToLBL.Location = new System.Drawing.Point(320, 65);
            this.THToLBL.Name = "THToLBL";
            this.THToLBL.Size = new System.Drawing.Size(23, 13);
            this.THToLBL.TabIndex = 4;
            this.THToLBL.Text = "To:";
            // 
            // THStartDatePicker
            // 
            this.THStartDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.THStartDatePicker.Location = new System.Drawing.Point(130, 61);
            this.THStartDatePicker.Name = "THStartDatePicker";
            this.THStartDatePicker.Size = new System.Drawing.Size(150, 20);
            this.THStartDatePicker.TabIndex = 3;
            // 
            // THFromLBL
            // 
            this.THFromLBL.AutoSize = true;
            this.THFromLBL.Location = new System.Drawing.Point(25, 65);
            this.THFromLBL.Name = "THFromLBL";
            this.THFromLBL.Size = new System.Drawing.Size(33, 13);
            this.THFromLBL.TabIndex = 2;
            this.THFromLBL.Text = "From:";
            // 
            // THSelectRoomCBox
            // 
            this.THSelectRoomCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.THSelectRoomCBox.FormattingEnabled = true;
            this.THSelectRoomCBox.Location = new System.Drawing.Point(130, 21);
            this.THSelectRoomCBox.Name = "THSelectRoomCBox";
            this.THSelectRoomCBox.Size = new System.Drawing.Size(180, 21);
            this.THSelectRoomCBox.TabIndex = 1;
            // 
            // THSelectRoomLBL
            // 
            this.THSelectRoomLBL.AutoSize = true;
            this.THSelectRoomLBL.Location = new System.Drawing.Point(25, 25);
            this.THSelectRoomLBL.Name = "THSelectRoomLBL";
            this.THSelectRoomLBL.Size = new System.Drawing.Size(71, 13);
            this.THSelectRoomLBL.TabIndex = 0;
            this.THSelectRoomLBL.Text = "Select Room:";
            // 
            // TemperureControlTab
            // 
            this.TemperureControlTab.Controls.Add(this.ControlStatusLabel);
            this.TemperureControlTab.Controls.Add(this.TCResetBTN);
            this.TemperureControlTab.Controls.Add(this.TCUpdateBTN);
            this.TemperureControlTab.Controls.Add(this.TCDesiredTempNumUpDown);
            this.TemperureControlTab.Controls.Add(this.TCDesiredTempLBL);
            this.TemperureControlTab.Controls.Add(this.TCCurrentTempPrintLBL);
            this.TemperureControlTab.Controls.Add(this.TCCurrentTempLBL);
            this.TemperureControlTab.Controls.Add(this.TCSelectRoomCBox);
            this.TemperureControlTab.Controls.Add(this.TCSelectRoomLBL);
            this.TemperureControlTab.Location = new System.Drawing.Point(4, 22);
            this.TemperureControlTab.Name = "TemperureControlTab";
            this.TemperureControlTab.Padding = new System.Windows.Forms.Padding(3);
            this.TemperureControlTab.Size = new System.Drawing.Size(792, 424);
            this.TemperureControlTab.TabIndex = 4;
            this.TemperureControlTab.Text = "Temperature Control";
            this.TemperureControlTab.UseVisualStyleBackColor = true;
            // 
            // ControlStatusLabel
            // 
            this.ControlStatusLabel.AutoSize = true;
            this.ControlStatusLabel.Location = new System.Drawing.Point(25, 250);
            this.ControlStatusLabel.Name = "ControlStatusLabel";
            this.ControlStatusLabel.Size = new System.Drawing.Size(0, 13);
            this.ControlStatusLabel.TabIndex = 8;
            // 
            // TCResetBTN
            // 
            this.TCResetBTN.Location = new System.Drawing.Point(200, 195);
            this.TCResetBTN.Name = "TCResetBTN";
            this.TCResetBTN.Size = new System.Drawing.Size(100, 30);
            this.TCResetBTN.TabIndex = 7;
            this.TCResetBTN.Text = "Reset";
            this.TCResetBTN.UseVisualStyleBackColor = true;
            // 
            // TCUpdateBTN
            // 
            this.TCUpdateBTN.Location = new System.Drawing.Point(25, 195);
            this.TCUpdateBTN.Name = "TCUpdateBTN";
            this.TCUpdateBTN.Size = new System.Drawing.Size(160, 30);
            this.TCUpdateBTN.TabIndex = 6;
            this.TCUpdateBTN.Text = "Update Temperature";
            this.TCUpdateBTN.UseVisualStyleBackColor = true;
            // 
            // TCDesiredTempNumUpDown
            // 
            this.TCDesiredTempNumUpDown.DecimalPlaces = 1;
            this.TCDesiredTempNumUpDown.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.TCDesiredTempNumUpDown.Location = new System.Drawing.Point(230, 136);
            this.TCDesiredTempNumUpDown.Maximum = new decimal(new int[] {
            35,
            0,
            0,
            0});
            this.TCDesiredTempNumUpDown.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.TCDesiredTempNumUpDown.Name = "TCDesiredTempNumUpDown";
            this.TCDesiredTempNumUpDown.Size = new System.Drawing.Size(100, 20);
            this.TCDesiredTempNumUpDown.TabIndex = 5;
            this.TCDesiredTempNumUpDown.Value = new decimal(new int[] {
            21,
            0,
            0,
            0});
            // 
            // TCDesiredTempLBL
            // 
            this.TCDesiredTempLBL.AutoSize = true;
            this.TCDesiredTempLBL.Location = new System.Drawing.Point(25, 140);
            this.TCDesiredTempLBL.Name = "TCDesiredTempLBL";
            this.TCDesiredTempLBL.Size = new System.Drawing.Size(109, 13);
            this.TCDesiredTempLBL.TabIndex = 4;
            this.TCDesiredTempLBL.Text = "Desired Temperature:";
            // 
            // TCCurrentTempPrintLBL
            // 
            this.TCCurrentTempPrintLBL.AutoSize = true;
            this.TCCurrentTempPrintLBL.Location = new System.Drawing.Point(230, 95);
            this.TCCurrentTempPrintLBL.Name = "TCCurrentTempPrintLBL";
            this.TCCurrentTempPrintLBL.Size = new System.Drawing.Size(27, 13);
            this.TCCurrentTempPrintLBL.TabIndex = 3;
            this.TCCurrentTempPrintLBL.Text = "-- °C";
            // 
            // TCCurrentTempLBL
            // 
            this.TCCurrentTempLBL.AutoSize = true;
            this.TCCurrentTempLBL.Location = new System.Drawing.Point(25, 95);
            this.TCCurrentTempLBL.Name = "TCCurrentTempLBL";
            this.TCCurrentTempLBL.Size = new System.Drawing.Size(107, 13);
            this.TCCurrentTempLBL.TabIndex = 2;
            this.TCCurrentTempLBL.Text = "Current Temperature:";
            // 
            // TCSelectRoomCBox
            // 
            this.TCSelectRoomCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TCSelectRoomCBox.FormattingEnabled = true;
            this.TCSelectRoomCBox.Location = new System.Drawing.Point(180, 31);
            this.TCSelectRoomCBox.Name = "TCSelectRoomCBox";
            this.TCSelectRoomCBox.Size = new System.Drawing.Size(200, 21);
            this.TCSelectRoomCBox.TabIndex = 1;
            // 
            // TCSelectRoomLBL
            // 
            this.TCSelectRoomLBL.AutoSize = true;
            this.TCSelectRoomLBL.Location = new System.Drawing.Point(25, 35);
            this.TCSelectRoomLBL.Name = "TCSelectRoomLBL";
            this.TCSelectRoomLBL.Size = new System.Drawing.Size(71, 13);
            this.TCSelectRoomLBL.TabIndex = 0;
            this.TCSelectRoomLBL.Text = "Select Room:";
            // 
            // AlertsTab
            // 
            this.AlertsTab.Controls.Add(this.ARefreshBTN);
            this.AlertsTab.Controls.Add(this.AlertsGrid);
            this.AlertsTab.Location = new System.Drawing.Point(4, 22);
            this.AlertsTab.Name = "AlertsTab";
            this.AlertsTab.Padding = new System.Windows.Forms.Padding(10);
            this.AlertsTab.Size = new System.Drawing.Size(792, 424);
            this.AlertsTab.TabIndex = 5;
            this.AlertsTab.Text = "Alerts";
            this.AlertsTab.UseVisualStyleBackColor = true;
            // 
            // ARefreshBTN
            // 
            this.ARefreshBTN.Location = new System.Drawing.Point(13, 325);
            this.ARefreshBTN.Name = "ARefreshBTN";
            this.ARefreshBTN.Size = new System.Drawing.Size(130, 28);
            this.ARefreshBTN.TabIndex = 1;
            this.ARefreshBTN.Text = "Refresh Alerts";
            this.ARefreshBTN.UseVisualStyleBackColor = true;
            // 
            // AlertsGrid
            // 
            this.AlertsGrid.AllowUserToAddRows = false;
            this.AlertsGrid.AllowUserToDeleteRows = false;
            this.AlertsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.AlertsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AlertsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AlertsRoomNumberColumn,
            this.AlertsRoomNameColumn,
            this.AlertsCurrentColumn,
            this.AlertsDesiredColumn,
            this.AlertsStatusColumn});
            this.AlertsGrid.Location = new System.Drawing.Point(13, 13);
            this.AlertsGrid.MultiSelect = false;
            this.AlertsGrid.Name = "AlertsGrid";
            this.AlertsGrid.ReadOnly = true;
            this.AlertsGrid.RowHeadersVisible = false;
            this.AlertsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.AlertsGrid.Size = new System.Drawing.Size(766, 300);
            this.AlertsGrid.TabIndex = 0;
            // 
            // AlertsRoomNumberColumn
            // 
            this.AlertsRoomNumberColumn.HeaderText = "Room Number";
            this.AlertsRoomNumberColumn.Name = "AlertsRoomNumberColumn";
            this.AlertsRoomNumberColumn.ReadOnly = true;
            // 
            // AlertsRoomNameColumn
            // 
            this.AlertsRoomNameColumn.HeaderText = "Room Name";
            this.AlertsRoomNameColumn.Name = "AlertsRoomNameColumn";
            this.AlertsRoomNameColumn.ReadOnly = true;
            // 
            // AlertsCurrentColumn
            // 
            this.AlertsCurrentColumn.HeaderText = "Current Temperature";
            this.AlertsCurrentColumn.Name = "AlertsCurrentColumn";
            this.AlertsCurrentColumn.ReadOnly = true;
            // 
            // AlertsDesiredColumn
            // 
            this.AlertsDesiredColumn.HeaderText = "Desired Temperature";
            this.AlertsDesiredColumn.Name = "AlertsDesiredColumn";
            this.AlertsDesiredColumn.ReadOnly = true;
            // 
            // AlertsStatusColumn
            // 
            this.AlertsStatusColumn.HeaderText = "Status";
            this.AlertsStatusColumn.Name = "AlertsStatusColumn";
            this.AlertsStatusColumn.ReadOnly = true;
            // 
            // HeliosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TabMenu);
            this.MinimumSize = new System.Drawing.Size(650, 400);
            this.Name = "HeliosForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HELIOS";
            this.TabMenu.ResumeLayout(false);
            this.DashboardTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DashboardGrid)).EndInit();
            this.RoomsTab.ResumeLayout(false);
            this.RoomsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DesiredTempNumUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CurrentTempNumUpDown)).EndInit();
            this.RoomDetailTab.ResumeLayout(false);
            this.RoomDetailTab.PerformLayout();
            this.TempetureHistoryTab.ResumeLayout(false);
            this.TempetureHistoryTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.THGrid)).EndInit();
            this.TemperureControlTab.ResumeLayout(false);
            this.TemperureControlTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TCDesiredTempNumUpDown)).EndInit();
            this.AlertsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.AlertsGrid)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl TabMenu;
        private System.Windows.Forms.TabPage DashboardTab;
        private System.Windows.Forms.TabPage RoomsTab;
        private System.Windows.Forms.TabPage RoomDetailTab;
        private System.Windows.Forms.TabPage TempetureHistoryTab;
        private System.Windows.Forms.TabPage TemperureControlTab;
        private System.Windows.Forms.TabPage AlertsTab;
        private System.Windows.Forms.DataGridView DashboardGrid;
        private System.Windows.Forms.Label RoomTypeLabel;
        private System.Windows.Forms.Label FloorLabel;
        private System.Windows.Forms.Label RoomNameLabel;
        private System.Windows.Forms.Label RoomNumLabel;
        private System.Windows.Forms.Label DesiredTempLabel;
        private System.Windows.Forms.Label CurrentTempLabel;
        private System.Windows.Forms.NumericUpDown DesiredTempNumUpDown;
        private System.Windows.Forms.NumericUpDown CurrentTempNumUpDown;
        private System.Windows.Forms.ComboBox RoomTypeCBox;
        private System.Windows.Forms.TextBox FloorTXTBox;
        private System.Windows.Forms.TextBox RoomNameTXTBox;
        private System.Windows.Forms.TextBox RoomNumTXTBox;
        private System.Windows.Forms.Button DeleteRoomButton;
        private System.Windows.Forms.Button EditRoomButton;
        private System.Windows.Forms.Button AddRoomButton;
        private System.Windows.Forms.Label RDDesiredTempLBL;
        private System.Windows.Forms.Label RDCurrentTempLBL;
        private System.Windows.Forms.Label RDSelectRoomLBL;
        private System.Windows.Forms.ComboBox SelectRoomCBox;
        private System.Windows.Forms.Label RDStatusLBL;
        private System.Windows.Forms.Label THSelectRoomLBL;
        private System.Windows.Forms.ComboBox THSelectRoomCBox;
        private System.Windows.Forms.Label THFromLBL;
        private System.Windows.Forms.DateTimePicker THStartDatePicker;
        private System.Windows.Forms.Label THToLBL;
        private System.Windows.Forms.DateTimePicker THDatePicker;
        private System.Windows.Forms.DataGridView THGrid;
        private System.Windows.Forms.Button THRefreshBTN;
        private System.Windows.Forms.Label TCSelectRoomLBL;
        private System.Windows.Forms.ComboBox TCSelectRoomCBox;
        private System.Windows.Forms.Label TCCurrentTempLBL;
        private System.Windows.Forms.Label TCCurrentTempPrintLBL;
        private System.Windows.Forms.Label TCDesiredTempLBL;
        private System.Windows.Forms.NumericUpDown TCDesiredTempNumUpDown;
        private System.Windows.Forms.Button TCUpdateBTN;
        private System.Windows.Forms.Button TCResetBTN;
        private System.Windows.Forms.Label ControlStatusLabel;
        private System.Windows.Forms.DataGridView AlertsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlertsRoomNumberColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlertsRoomNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlertsCurrentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlertsDesiredColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlertsStatusColumn;
        private System.Windows.Forms.Button ARefreshBTN;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Current;
        private System.Windows.Forms.DataGridViewTextBoxColumn Desired;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Temperature;
    }
}