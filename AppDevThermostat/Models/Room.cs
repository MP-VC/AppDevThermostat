namespace AppDevThermostat.Models
{
    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomName { get; set; }
        public int Floor { get; set; }
        public string RoomType { get; set; }
    }
}