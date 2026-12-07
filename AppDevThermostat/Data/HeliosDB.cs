using System;
using System.Data.SQLite;
using System.IO;

namespace AppDevThermostat.Data
{
    public static class HeliosDatabase
    {
        private static readonly string DatabasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HeliosDB.sqlite");
        private static readonly string ConnectionString = "Data Source=" + DatabasePath + ";Version=3;";
        public static SQLiteConnection GetConnection() { return new SQLiteConnection(ConnectionString); }
        public static void Initialize()
        {
            if (!File.Exists(DatabasePath)) SQLiteConnection.CreateFile(DatabasePath);
            using (var connection = GetConnection())
            {
                connection.Open();
                string sql = @"
                CREATE TABLE IF NOT EXISTS Rooms (
                    RoomID INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoomNumber TEXT NOT NULL UNIQUE,
                    RoomName TEXT NOT NULL,
                    Floor INTEGER NOT NULL,
                    RoomType TEXT,
                    IsActive INTEGER DEFAULT 1
                );
                CREATE TABLE IF NOT EXISTS ThermostatSettings (
                    SettingID INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoomID INTEGER NOT NULL UNIQUE,
                    DesiredTemperature REAL NOT NULL,
                    UpdatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY(RoomID) REFERENCES Rooms(RoomID)
                );
                CREATE TABLE IF NOT EXISTS TemperatureReadings (
                    ReadingID INTEGER PRIMARY KEY AUTOINCREMENT,
                    RoomID INTEGER NOT NULL,
                    Temperature REAL NOT NULL,
                    RecordedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY(RoomID) REFERENCES Rooms(RoomID)
                );";
                Execute(connection, sql);
            }
        }
        private static void Execute(SQLiteConnection connection, string sql, params SQLiteParameter[] parameters)
        {
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                command.ExecuteNonQuery();
            }
        }
    }
}