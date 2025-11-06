using System;
using System.Collections.Generic;

namespace BlazorDesktopApp.Models
{
    public class PublishSchedule
    {
        public int Id { get; set; }

        public bool IsActive { get; set; }
        public string ScheduleType { get; set; } // "Daily", "Weekly", "Custom"
        public DateTime ScheduledTime { get; set; } // The time of day to run
        // Used for weekly and custom (multi-day)
        public DayOfWeek? ScheduledDay { get; set; } // For "Weekly"
        public List<DayOfWeek> CustomDays { get; set; } = new(); // For "Custom"
        public DateTime? LastRun { get; set; }
    }
}
