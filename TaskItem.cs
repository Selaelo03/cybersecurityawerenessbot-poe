using System;

namespace CyberSecurityBotPart2
{
    public class TaskItem
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime ReminderDate { get; set; }

        public bool Completed { get; set; }

        public override string ToString()
        {
            string status = Completed ? "[Completed]" : "[Pending]";

            return $"{status} {Title} - {ReminderDate.ToShortDateString()}";
        }
    }
}