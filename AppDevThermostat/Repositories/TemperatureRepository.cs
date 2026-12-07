
using AppDevThermostat.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace AppDevThermostat.Repositories
{
    public class TemperatureRepository
    {
        public void AddReading(int roomID, double temperature)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT INTO TemperatureReadings (RoomID, Temperature)
                    VALUES (@RoomID, @Temperature)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);
                    command.Parameters.AddWithValue("@Temperature", temperature);
                    command.ExecuteNonQuery();
                }
            }
        }

        public double? GetLatestTemperature(int roomID)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT Temperature
                    FROM TemperatureReadings
                    WHERE RoomID = @RoomID
                    ORDER BY RecordedAt DESC, ReadingID DESC
                    LIMIT 1";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }

                    return Convert.ToDouble(result);
                }
            }
        }

        public void SetDesiredTemperature(int roomID, double temperature)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT INTO ThermostatSettings (RoomID, DesiredTemperature)
                    VALUES (@RoomID, @Temperature)
                    ON CONFLICT(RoomID)
                    DO UPDATE SET
                        DesiredTemperature = excluded.DesiredTemperature,
                        UpdatedAt = CURRENT_TIMESTAMP";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);
                    command.Parameters.AddWithValue("@Temperature", temperature);
                    command.ExecuteNonQuery();
                }
            }
        }

        public double? GetDesiredTemperature(int roomID)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT DesiredTemperature
                    FROM ThermostatSettings
                    WHERE RoomID = @RoomID";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return null;
                    }

                    return Convert.ToDouble(result);
                }
            }
        }

        public List<double> GetTemperatureHistory(int roomID)
        {
            List<double> temperatures = new List<double>();

            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT Temperature
                    FROM TemperatureReadings
                    WHERE RoomID = @RoomID
                    ORDER BY RecordedAt ASC, ReadingID ASC";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            temperatures.Add(Convert.ToDouble(reader["Temperature"]));
                        }
                    }
                }
            }

            return temperatures;
        }

        public DataTable GetTemperatureHistory(int roomID, DateTime startDate, DateTime endDate)
        {
            DataTable history = new DataTable();

            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                date(RecordedAt) AS ReadingDate,
                time(RecordedAt) AS ReadingTime,
                Temperature
            FROM TemperatureReadings
            WHERE RoomID = @RoomID
            AND datetime(RecordedAt) >= datetime(@StartDate)
            AND datetime(RecordedAt) < datetime(@EndDate)
            ORDER BY RecordedAt ASC";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);
                    command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@EndDate", endDate.AddDays(1).ToString("yyyy-MM-dd"));

                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        adapter.Fill(history);
                    }
                }
            }

            return history;
        }
    }
}