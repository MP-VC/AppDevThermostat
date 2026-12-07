using System;
using System.Collections.Generic;
using System.Data.SQLite;
using AppDevThermostat.Data;
using AppDevThermostat.Models;

namespace AppDevThermostat.Repositories
{
    public class RoomRepository
    {
        public List<Room> GetAll()
        {
            List<Room> rooms = new List<Room>();

            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT RoomID, RoomNumber, RoomName, Floor, RoomType
                    FROM Rooms
                    WHERE IsActive = 1
                    ORDER BY Floor, RoomNumber";

                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Room room = new Room();

                        room.RoomID = Convert.ToInt32(reader["RoomID"]);
                        room.RoomNumber = reader["RoomNumber"].ToString();
                        room.RoomName = reader["RoomName"].ToString();
                        room.Floor = Convert.ToInt32(reader["Floor"]);
                        room.RoomType = reader["RoomType"].ToString();

                        rooms.Add(room);
                    }
                }
            }

            return rooms;
        }

        public Room GetById(int roomID)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT RoomID, RoomNumber, RoomName, Floor, RoomType
                    FROM Rooms
                    WHERE RoomID = @RoomID AND IsActive = 1";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Room room = new Room();

                            room.RoomID = Convert.ToInt32(reader["RoomID"]);
                            room.RoomNumber = reader["RoomNumber"].ToString();
                            room.RoomName = reader["RoomName"].ToString();
                            room.Floor = Convert.ToInt32(reader["Floor"]);
                            room.RoomType = reader["RoomType"].ToString();

                            return room;
                        }
                    }
                }
            }

            return null;
        }

        public int Add(Room room)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    INSERT INTO Rooms (RoomNumber, RoomName, Floor, RoomType)
                    VALUES (@RoomNumber, @RoomName, @Floor, @RoomType)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                    command.Parameters.AddWithValue("@RoomName", room.RoomName);
                    command.Parameters.AddWithValue("@Floor", room.Floor);
                    command.Parameters.AddWithValue("@RoomType",
                        (object)room.RoomType ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }

                using (var command = new SQLiteCommand(
                    "SELECT last_insert_rowid()", connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public void Update(Room room)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    UPDATE Rooms
                    SET RoomNumber = @RoomNumber,
                        RoomName = @RoomName,
                        Floor = @Floor,
                        RoomType = @RoomType
                    WHERE RoomID = @RoomID AND IsActive = 1";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", room.RoomID);
                    command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber);
                    command.Parameters.AddWithValue("@RoomName", room.RoomName);
                    command.Parameters.AddWithValue("@Floor", room.Floor);
                    command.Parameters.AddWithValue("@RoomType",
                        (object)room.RoomType ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void Delete(int roomID)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    UPDATE Rooms
                    SET IsActive = 0
                    WHERE RoomID = @RoomID";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomID", roomID);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool RoomNumberExists(string roomNumber, int? excludeRoomID = null)
        {
            using (var connection = HeliosDatabase.GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Rooms
                    WHERE RoomNumber COLLATE NOCASE = @RoomNumber";

                if (excludeRoomID.HasValue)
                {
                    sql += " AND RoomID != @RoomID";
                }

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@RoomNumber", roomNumber);

                    if (excludeRoomID.HasValue)
                    {
                        command.Parameters.AddWithValue("@RoomID", excludeRoomID.Value);
                    }

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }
    }
}
