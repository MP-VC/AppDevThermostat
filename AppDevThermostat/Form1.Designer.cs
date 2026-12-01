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
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.TabMenu = new System.Windows.Forms.TabControl();
            this.DashboardTab = new System.Windows.Forms.TabPage();
            this.RoomsTab = new System.Windows.Forms.TabPage();
            this.RoomDetailTab = new System.Windows.Forms.TabPage();
            this.TempetureHistoryTab = new System.Windows.Forms.TabPage();
            this.TemperureControlTab = new System.Windows.Forms.TabPage();
            this.AlertsTab = new System.Windows.Forms.TabPage();
            this.RoomTempMonitor = new System.Windows.Forms.TableLayoutPanel();
            this.RoomNumLabel = new System.Windows.Forms.Label();
            this.RoomNameLabel = new System.Windows.Forms.Label();
            this.FloorLabel = new System.Windows.Forms.Label();
            this.RoomTypeLabel = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.DesiredTempLabel = new System.Windows.Forms.Label();
            this.CurrentTempLabel = new System.Windows.Forms.Label();
            this.AddRoomButton = new System.Windows.Forms.Button();
            this.EditRoomButton = new System.Windows.Forms.Button();
            this.DeleteRoomButton = new System.Windows.Forms.Button();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TabMenu.SuspendLayout();
            this.DashboardTab.SuspendLayout();
            this.RoomsTab.SuspendLayout();
            this.RoomDetailTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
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
            this.TabMenu.Location = new System.Drawing.Point(1, 2);
            this.TabMenu.Name = "TabMenu";
            this.TabMenu.SelectedIndex = 0;
            this.TabMenu.Size = new System.Drawing.Size(799, 448);
            this.TabMenu.TabIndex = 0;
            // 
            // DashboardTab
            // 
            this.DashboardTab.Controls.Add(this.RoomTempMonitor);
            this.DashboardTab.Location = new System.Drawing.Point(4, 22);
            this.DashboardTab.Name = "DashboardTab";
            this.DashboardTab.Padding = new System.Windows.Forms.Padding(3);
            this.DashboardTab.Size = new System.Drawing.Size(791, 422);
            this.DashboardTab.TabIndex = 0;
            this.DashboardTab.Text = "Dashboard";
            this.DashboardTab.UseVisualStyleBackColor = true;
            // 
            // RoomsTab
            // 
            this.RoomsTab.Controls.Add(this.DeleteRoomButton);
            this.RoomsTab.Controls.Add(this.EditRoomButton);
            this.RoomsTab.Controls.Add(this.AddRoomButton);
            this.RoomsTab.Controls.Add(this.DesiredTempLabel);
            this.RoomsTab.Controls.Add(this.CurrentTempLabel);
            this.RoomsTab.Controls.Add(this.numericUpDown2);
            this.RoomsTab.Controls.Add(this.numericUpDown1);
            this.RoomsTab.Controls.Add(this.comboBox1);
            this.RoomsTab.Controls.Add(this.textBox3);
            this.RoomsTab.Controls.Add(this.textBox2);
            this.RoomsTab.Controls.Add(this.textBox1);
            this.RoomsTab.Controls.Add(this.RoomTypeLabel);
            this.RoomsTab.Controls.Add(this.FloorLabel);
            this.RoomsTab.Controls.Add(this.RoomNameLabel);
            this.RoomsTab.Controls.Add(this.RoomNumLabel);
            this.RoomsTab.Location = new System.Drawing.Point(4, 22);
            this.RoomsTab.Name = "RoomsTab";
            this.RoomsTab.Padding = new System.Windows.Forms.Padding(3);
            this.RoomsTab.Size = new System.Drawing.Size(791, 422);
            this.RoomsTab.TabIndex = 1;
            this.RoomsTab.Text = "Rooms";
            this.RoomsTab.UseVisualStyleBackColor = true;
            // 
            // RoomDetailTab
            // 
            this.RoomDetailTab.Controls.Add(this.label4);
            this.RoomDetailTab.Controls.Add(this.label3);
            this.RoomDetailTab.Controls.Add(this.label2);
            this.RoomDetailTab.Controls.Add(this.label1);
            this.RoomDetailTab.Controls.Add(this.comboBox2);
            this.RoomDetailTab.Location = new System.Drawing.Point(4, 22);
            this.RoomDetailTab.Name = "RoomDetailTab";
            this.RoomDetailTab.Padding = new System.Windows.Forms.Padding(3);
            this.RoomDetailTab.Size = new System.Drawing.Size(791, 422);
            this.RoomDetailTab.TabIndex = 2;
            this.RoomDetailTab.Text = "Room Detail";
            this.RoomDetailTab.UseVisualStyleBackColor = true;
            // 
            // TempetureHistoryTab
            // 
            this.TempetureHistoryTab.Location = new System.Drawing.Point(4, 22);
            this.TempetureHistoryTab.Name = "TempetureHistoryTab";
            this.TempetureHistoryTab.Padding = new System.Windows.Forms.Padding(3);
            this.TempetureHistoryTab.Size = new System.Drawing.Size(791, 422);
            this.TempetureHistoryTab.TabIndex = 3;
            this.TempetureHistoryTab.Text = "Tempeture History";
            this.TempetureHistoryTab.UseVisualStyleBackColor = true;
            // 
            // TemperureControlTab
            // 
            this.TemperureControlTab.Location = new System.Drawing.Point(4, 22);
            this.TemperureControlTab.Name = "TemperureControlTab";
            this.TemperureControlTab.Padding = new System.Windows.Forms.Padding(3);
            this.TemperureControlTab.Size = new System.Drawing.Size(791, 422);
            this.TemperureControlTab.TabIndex = 4;
            this.TemperureControlTab.Text = "Temperure Control";
            this.TemperureControlTab.UseVisualStyleBackColor = true;
            // 
            // AlertsTab
            // 
            this.AlertsTab.Location = new System.Drawing.Point(4, 22);
            this.AlertsTab.Name = "AlertsTab";
            this.AlertsTab.Padding = new System.Windows.Forms.Padding(3);
            this.AlertsTab.Size = new System.Drawing.Size(791, 422);
            this.AlertsTab.TabIndex = 5;
            this.AlertsTab.Text = "Alerts";
            this.AlertsTab.UseVisualStyleBackColor = true;
            // 
            // RoomTempMonitor
            // 
            this.RoomTempMonitor.ColumnCount = 6;
            this.RoomTempMonitor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.RoomTempMonitor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.RoomTempMonitor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.RoomTempMonitor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.RoomTempMonitor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.RoomTempMonitor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.RoomTempMonitor.Location = new System.Drawing.Point(0, 114);
            this.RoomTempMonitor.Name = "RoomTempMonitor";
            this.RoomTempMonitor.RowCount = 1;
            this.RoomTempMonitor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.RoomTempMonitor.Size = new System.Drawing.Size(791, 48);
            this.RoomTempMonitor.TabIndex = 0;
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
            // RoomNameLabel
            // 
            this.RoomNameLabel.AutoSize = true;
            this.RoomNameLabel.Location = new System.Drawing.Point(42, 68);
            this.RoomNameLabel.Name = "RoomNameLabel";
            this.RoomNameLabel.Size = new System.Drawing.Size(69, 13);
            this.RoomNameLabel.TabIndex = 1;
            this.RoomNameLabel.Text = "Room Name:";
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
            // RoomTypeLabel
            // 
            this.RoomTypeLabel.AutoSize = true;
            this.RoomTypeLabel.Location = new System.Drawing.Point(45, 136);
            this.RoomTypeLabel.Name = "RoomTypeLabel";
            this.RoomTypeLabel.Size = new System.Drawing.Size(62, 13);
            this.RoomTypeLabel.TabIndex = 3;
            this.RoomTypeLabel.Text = "Room Type";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(132, 38);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(132, 68);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(132, 102);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 6;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(132, 136);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 7;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(559, 36);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown1.TabIndex = 8;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(559, 66);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown2.TabIndex = 9;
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
            // AddRoomButton
            // 
            this.AddRoomButton.Location = new System.Drawing.Point(45, 189);
            this.AddRoomButton.Name = "AddRoomButton";
            this.AddRoomButton.Size = new System.Drawing.Size(75, 23);
            this.AddRoomButton.TabIndex = 12;
            this.AddRoomButton.Text = "Add Room";
            this.AddRoomButton.UseVisualStyleBackColor = true;
            // 
            // EditRoomButton
            // 
            this.EditRoomButton.Location = new System.Drawing.Point(132, 188);
            this.EditRoomButton.Name = "EditRoomButton";
            this.EditRoomButton.Size = new System.Drawing.Size(75, 23);
            this.EditRoomButton.TabIndex = 13;
            this.EditRoomButton.Text = "Edit Room";
            this.EditRoomButton.UseVisualStyleBackColor = true;
            // 
            // DeleteRoomButton
            // 
            this.DeleteRoomButton.Location = new System.Drawing.Point(223, 189);
            this.DeleteRoomButton.Name = "DeleteRoomButton";
            this.DeleteRoomButton.Size = new System.Drawing.Size(75, 23);
            this.DeleteRoomButton.TabIndex = 14;
            this.DeleteRoomButton.Text = "Delete Room";
            this.DeleteRoomButton.UseVisualStyleBackColor = true;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(151, 23);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 21);
            this.comboBox2.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "label4";
            // 
            // HeliosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.TabMenu);
            this.Name = "HeliosForm";
            this.Text = "Helios";
            this.TabMenu.ResumeLayout(false);
            this.DashboardTab.ResumeLayout(false);
            this.RoomsTab.ResumeLayout(false);
            this.RoomsTab.PerformLayout();
            this.RoomDetailTab.ResumeLayout(false);
            this.RoomDetailTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl TabMenu;
        private System.Windows.Forms.TabPage DashboardTab;
        private System.Windows.Forms.TabPage RoomsTab;
        private System.Windows.Forms.TabPage RoomDetailTab;
        private System.Windows.Forms.TabPage TempetureHistoryTab;
        private System.Windows.Forms.TabPage TemperureControlTab;
        private System.Windows.Forms.TabPage AlertsTab;
        private System.Windows.Forms.TableLayoutPanel RoomTempMonitor;
        private System.Windows.Forms.Label RoomTypeLabel;
        private System.Windows.Forms.Label FloorLabel;
        private System.Windows.Forms.Label RoomNameLabel;
        private System.Windows.Forms.Label RoomNumLabel;
        private System.Windows.Forms.Label DesiredTempLabel;
        private System.Windows.Forms.Label CurrentTempLabel;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button DeleteRoomButton;
        private System.Windows.Forms.Button EditRoomButton;
        private System.Windows.Forms.Button AddRoomButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label4;
    }
}

