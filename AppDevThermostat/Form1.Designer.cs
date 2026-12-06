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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HeliosForm));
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
            this.SettingTab = new System.Windows.Forms.TabPage();
            this.LanguageLBL = new System.Windows.Forms.Label();
            this.LanguageCBox = new System.Windows.Forms.ComboBox();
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
            this.SettingTab.SuspendLayout();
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
            this.TabMenu.Controls.Add(this.SettingTab);
            resources.ApplyResources(this.TabMenu, "TabMenu");
            this.TabMenu.Name = "TabMenu";
            this.TabMenu.SelectedIndex = 0;
            // 
            // DashboardTab
            // 
            this.DashboardTab.Controls.Add(this.DashboardGrid);
            resources.ApplyResources(this.DashboardTab, "DashboardTab");
            this.DashboardTab.Name = "DashboardTab";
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
            resources.ApplyResources(this.DashboardGrid, "DashboardGrid");
            this.DashboardGrid.MultiSelect = false;
            this.DashboardGrid.Name = "DashboardGrid";
            this.DashboardGrid.ReadOnly = true;
            this.DashboardGrid.RowHeadersVisible = false;
            this.DashboardGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // RoomNumber
            // 
            resources.ApplyResources(this.RoomNumber, "RoomNumber");
            this.RoomNumber.Name = "RoomNumber";
            this.RoomNumber.ReadOnly = true;
            // 
            // RoomName
            // 
            resources.ApplyResources(this.RoomName, "RoomName");
            this.RoomName.Name = "RoomName";
            this.RoomName.ReadOnly = true;
            // 
            // Current
            // 
            resources.ApplyResources(this.Current, "Current");
            this.Current.Name = "Current";
            this.Current.ReadOnly = true;
            // 
            // Desired
            // 
            resources.ApplyResources(this.Desired, "Desired");
            this.Desired.Name = "Desired";
            this.Desired.ReadOnly = true;
            // 
            // Status
            // 
            resources.ApplyResources(this.Status, "Status");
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
            resources.ApplyResources(this.RoomsTab, "RoomsTab");
            this.RoomsTab.Name = "RoomsTab";
            this.RoomsTab.UseVisualStyleBackColor = true;
            // 
            // DeleteRoomButton
            // 
            resources.ApplyResources(this.DeleteRoomButton, "DeleteRoomButton");
            this.DeleteRoomButton.Name = "DeleteRoomButton";
            this.DeleteRoomButton.UseVisualStyleBackColor = true;
            // 
            // EditRoomButton
            // 
            resources.ApplyResources(this.EditRoomButton, "EditRoomButton");
            this.EditRoomButton.Name = "EditRoomButton";
            this.EditRoomButton.UseVisualStyleBackColor = true;
            // 
            // AddRoomButton
            // 
            resources.ApplyResources(this.AddRoomButton, "AddRoomButton");
            this.AddRoomButton.Name = "AddRoomButton";
            this.AddRoomButton.UseVisualStyleBackColor = true;
            // 
            // DesiredTempLabel
            // 
            resources.ApplyResources(this.DesiredTempLabel, "DesiredTempLabel");
            this.DesiredTempLabel.Name = "DesiredTempLabel";
            // 
            // CurrentTempLabel
            // 
            resources.ApplyResources(this.CurrentTempLabel, "CurrentTempLabel");
            this.CurrentTempLabel.Name = "CurrentTempLabel";
            // 
            // DesiredTempNumUpDown
            // 
            this.DesiredTempNumUpDown.DecimalPlaces = 1;
            resources.ApplyResources(this.DesiredTempNumUpDown, "DesiredTempNumUpDown");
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
            // 
            // CurrentTempNumUpDown
            // 
            this.CurrentTempNumUpDown.DecimalPlaces = 1;
            resources.ApplyResources(this.CurrentTempNumUpDown, "CurrentTempNumUpDown");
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
            // 
            // RoomTypeCBox
            // 
            this.RoomTypeCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RoomTypeCBox.FormattingEnabled = true;
            resources.ApplyResources(this.RoomTypeCBox, "RoomTypeCBox");
            this.RoomTypeCBox.Name = "RoomTypeCBox";
            // 
            // FloorTXTBox
            // 
            resources.ApplyResources(this.FloorTXTBox, "FloorTXTBox");
            this.FloorTXTBox.Name = "FloorTXTBox";
            // 
            // RoomNameTXTBox
            // 
            resources.ApplyResources(this.RoomNameTXTBox, "RoomNameTXTBox");
            this.RoomNameTXTBox.Name = "RoomNameTXTBox";
            // 
            // RoomNumTXTBox
            // 
            resources.ApplyResources(this.RoomNumTXTBox, "RoomNumTXTBox");
            this.RoomNumTXTBox.Name = "RoomNumTXTBox";
            // 
            // RoomTypeLabel
            // 
            resources.ApplyResources(this.RoomTypeLabel, "RoomTypeLabel");
            this.RoomTypeLabel.Name = "RoomTypeLabel";
            // 
            // FloorLabel
            // 
            resources.ApplyResources(this.FloorLabel, "FloorLabel");
            this.FloorLabel.Name = "FloorLabel";
            // 
            // RoomNameLabel
            // 
            resources.ApplyResources(this.RoomNameLabel, "RoomNameLabel");
            this.RoomNameLabel.Name = "RoomNameLabel";
            // 
            // RoomNumLabel
            // 
            resources.ApplyResources(this.RoomNumLabel, "RoomNumLabel");
            this.RoomNumLabel.Name = "RoomNumLabel";
            // 
            // RoomDetailTab
            // 
            this.RoomDetailTab.Controls.Add(this.RDStatusLBL);
            this.RoomDetailTab.Controls.Add(this.RDDesiredTempLBL);
            this.RoomDetailTab.Controls.Add(this.RDCurrentTempLBL);
            this.RoomDetailTab.Controls.Add(this.RDSelectRoomLBL);
            this.RoomDetailTab.Controls.Add(this.SelectRoomCBox);
            resources.ApplyResources(this.RoomDetailTab, "RoomDetailTab");
            this.RoomDetailTab.Name = "RoomDetailTab";
            this.RoomDetailTab.UseVisualStyleBackColor = true;
            // 
            // RDStatusLBL
            // 
            resources.ApplyResources(this.RDStatusLBL, "RDStatusLBL");
            this.RDStatusLBL.Name = "RDStatusLBL";
            // 
            // RDDesiredTempLBL
            // 
            resources.ApplyResources(this.RDDesiredTempLBL, "RDDesiredTempLBL");
            this.RDDesiredTempLBL.Name = "RDDesiredTempLBL";
            // 
            // RDCurrentTempLBL
            // 
            resources.ApplyResources(this.RDCurrentTempLBL, "RDCurrentTempLBL");
            this.RDCurrentTempLBL.Name = "RDCurrentTempLBL";
            // 
            // RDSelectRoomLBL
            // 
            resources.ApplyResources(this.RDSelectRoomLBL, "RDSelectRoomLBL");
            this.RDSelectRoomLBL.Name = "RDSelectRoomLBL";
            // 
            // SelectRoomCBox
            // 
            this.SelectRoomCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SelectRoomCBox.FormattingEnabled = true;
            resources.ApplyResources(this.SelectRoomCBox, "SelectRoomCBox");
            this.SelectRoomCBox.Name = "SelectRoomCBox";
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
            resources.ApplyResources(this.TempetureHistoryTab, "TempetureHistoryTab");
            this.TempetureHistoryTab.Name = "TempetureHistoryTab";
            this.TempetureHistoryTab.UseVisualStyleBackColor = true;
            // 
            // THRefreshBTN
            // 
            resources.ApplyResources(this.THRefreshBTN, "THRefreshBTN");
            this.THRefreshBTN.Name = "THRefreshBTN";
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
            resources.ApplyResources(this.THGrid, "THGrid");
            this.THGrid.MultiSelect = false;
            this.THGrid.Name = "THGrid";
            this.THGrid.ReadOnly = true;
            this.THGrid.RowHeadersVisible = false;
            this.THGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // Date
            // 
            resources.ApplyResources(this.Date, "Date");
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            // 
            // Time
            // 
            resources.ApplyResources(this.Time, "Time");
            this.Time.Name = "Time";
            this.Time.ReadOnly = true;
            // 
            // Temperature
            // 
            resources.ApplyResources(this.Temperature, "Temperature");
            this.Temperature.Name = "Temperature";
            this.Temperature.ReadOnly = true;
            // 
            // THDatePicker
            // 
            this.THDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            resources.ApplyResources(this.THDatePicker, "THDatePicker");
            this.THDatePicker.Name = "THDatePicker";
            // 
            // THToLBL
            // 
            resources.ApplyResources(this.THToLBL, "THToLBL");
            this.THToLBL.Name = "THToLBL";
            // 
            // THStartDatePicker
            // 
            this.THStartDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            resources.ApplyResources(this.THStartDatePicker, "THStartDatePicker");
            this.THStartDatePicker.Name = "THStartDatePicker";
            // 
            // THFromLBL
            // 
            resources.ApplyResources(this.THFromLBL, "THFromLBL");
            this.THFromLBL.Name = "THFromLBL";
            // 
            // THSelectRoomCBox
            // 
            this.THSelectRoomCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.THSelectRoomCBox.FormattingEnabled = true;
            resources.ApplyResources(this.THSelectRoomCBox, "THSelectRoomCBox");
            this.THSelectRoomCBox.Name = "THSelectRoomCBox";
            // 
            // THSelectRoomLBL
            // 
            resources.ApplyResources(this.THSelectRoomLBL, "THSelectRoomLBL");
            this.THSelectRoomLBL.Name = "THSelectRoomLBL";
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
            resources.ApplyResources(this.TemperureControlTab, "TemperureControlTab");
            this.TemperureControlTab.Name = "TemperureControlTab";
            this.TemperureControlTab.UseVisualStyleBackColor = true;
            // 
            // ControlStatusLabel
            // 
            resources.ApplyResources(this.ControlStatusLabel, "ControlStatusLabel");
            this.ControlStatusLabel.Name = "ControlStatusLabel";
            // 
            // TCResetBTN
            // 
            resources.ApplyResources(this.TCResetBTN, "TCResetBTN");
            this.TCResetBTN.Name = "TCResetBTN";
            this.TCResetBTN.UseVisualStyleBackColor = true;
            // 
            // TCUpdateBTN
            // 
            resources.ApplyResources(this.TCUpdateBTN, "TCUpdateBTN");
            this.TCUpdateBTN.Name = "TCUpdateBTN";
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
            resources.ApplyResources(this.TCDesiredTempNumUpDown, "TCDesiredTempNumUpDown");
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
            this.TCDesiredTempNumUpDown.Value = new decimal(new int[] {
            21,
            0,
            0,
            0});
            // 
            // TCDesiredTempLBL
            // 
            resources.ApplyResources(this.TCDesiredTempLBL, "TCDesiredTempLBL");
            this.TCDesiredTempLBL.Name = "TCDesiredTempLBL";
            // 
            // TCCurrentTempPrintLBL
            // 
            resources.ApplyResources(this.TCCurrentTempPrintLBL, "TCCurrentTempPrintLBL");
            this.TCCurrentTempPrintLBL.Name = "TCCurrentTempPrintLBL";
            // 
            // TCCurrentTempLBL
            // 
            resources.ApplyResources(this.TCCurrentTempLBL, "TCCurrentTempLBL");
            this.TCCurrentTempLBL.Name = "TCCurrentTempLBL";
            // 
            // TCSelectRoomCBox
            // 
            this.TCSelectRoomCBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TCSelectRoomCBox.FormattingEnabled = true;
            resources.ApplyResources(this.TCSelectRoomCBox, "TCSelectRoomCBox");
            this.TCSelectRoomCBox.Name = "TCSelectRoomCBox";
            // 
            // TCSelectRoomLBL
            // 
            resources.ApplyResources(this.TCSelectRoomLBL, "TCSelectRoomLBL");
            this.TCSelectRoomLBL.Name = "TCSelectRoomLBL";
            // 
            // AlertsTab
            // 
            this.AlertsTab.Controls.Add(this.ARefreshBTN);
            this.AlertsTab.Controls.Add(this.AlertsGrid);
            resources.ApplyResources(this.AlertsTab, "AlertsTab");
            this.AlertsTab.Name = "AlertsTab";
            this.AlertsTab.UseVisualStyleBackColor = true;
            // 
            // ARefreshBTN
            // 
            resources.ApplyResources(this.ARefreshBTN, "ARefreshBTN");
            this.ARefreshBTN.Name = "ARefreshBTN";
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
            resources.ApplyResources(this.AlertsGrid, "AlertsGrid");
            this.AlertsGrid.MultiSelect = false;
            this.AlertsGrid.Name = "AlertsGrid";
            this.AlertsGrid.ReadOnly = true;
            this.AlertsGrid.RowHeadersVisible = false;
            this.AlertsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // AlertsRoomNumberColumn
            // 
            resources.ApplyResources(this.AlertsRoomNumberColumn, "AlertsRoomNumberColumn");
            this.AlertsRoomNumberColumn.Name = "AlertsRoomNumberColumn";
            this.AlertsRoomNumberColumn.ReadOnly = true;
            // 
            // AlertsRoomNameColumn
            // 
            resources.ApplyResources(this.AlertsRoomNameColumn, "AlertsRoomNameColumn");
            this.AlertsRoomNameColumn.Name = "AlertsRoomNameColumn";
            this.AlertsRoomNameColumn.ReadOnly = true;
            // 
            // AlertsCurrentColumn
            // 
            resources.ApplyResources(this.AlertsCurrentColumn, "AlertsCurrentColumn");
            this.AlertsCurrentColumn.Name = "AlertsCurrentColumn";
            this.AlertsCurrentColumn.ReadOnly = true;
            // 
            // AlertsDesiredColumn
            // 
            resources.ApplyResources(this.AlertsDesiredColumn, "AlertsDesiredColumn");
            this.AlertsDesiredColumn.Name = "AlertsDesiredColumn";
            this.AlertsDesiredColumn.ReadOnly = true;
            // 
            // AlertsStatusColumn
            // 
            resources.ApplyResources(this.AlertsStatusColumn, "AlertsStatusColumn");
            this.AlertsStatusColumn.Name = "AlertsStatusColumn";
            this.AlertsStatusColumn.ReadOnly = true;
            // 
            // SettingTab
            // 
            this.SettingTab.Controls.Add(this.LanguageLBL);
            this.SettingTab.Controls.Add(this.LanguageCBox);
            resources.ApplyResources(this.SettingTab, "SettingTab");
            this.SettingTab.Name = "SettingTab";
            this.SettingTab.UseVisualStyleBackColor = true;
            // 
            // LanguageLBL
            // 
            resources.ApplyResources(this.LanguageLBL, "LanguageLBL");
            this.LanguageLBL.Name = "LanguageLBL";
            // 
            // LanguageCBox
            // 
            this.LanguageCBox.FormattingEnabled = true;
            this.LanguageCBox.Items.AddRange(new object[] {
            resources.GetString("LanguageCBox.Items"),
            resources.GetString("LanguageCBox.Items1"),
            resources.GetString("LanguageCBox.Items2")});
            resources.ApplyResources(this.LanguageCBox, "LanguageCBox");
            this.LanguageCBox.Name = "LanguageCBox";
            this.LanguageCBox.SelectedIndexChanged += new System.EventHandler(this.LanguageCBox_SelectedIndexChanged);
            // 
            // HeliosForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.TabMenu);
            this.Name = "HeliosForm";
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
            this.SettingTab.ResumeLayout(false);
            this.SettingTab.PerformLayout();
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
        private System.Windows.Forms.TabPage SettingTab;
        private System.Windows.Forms.ComboBox LanguageCBox;
        private System.Windows.Forms.Label LanguageLBL;
    }
}