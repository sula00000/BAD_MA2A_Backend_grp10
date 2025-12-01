using System;

namespace BAD_MA2A_Solution_grp10.Models
{
    public class LogEntryDto
    {
        public DateTime Timestamp { get; set; }
        public string Level { get; set; } = "";
        public string Message { get; set; } = "";
        public string? User { get; set; }
        public string? Method { get; set; }
        public string? Path { get; set; }
    }
}
