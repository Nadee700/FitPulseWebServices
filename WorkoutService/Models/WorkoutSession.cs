using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WorkoutService.Models
{
    public class WorkoutSession
    {
        public Guid Id { get; set; }
        public double Distance { get; set; }
        public double Duration { get; set; }
        public double CaloryPerMinute { get; set; }
        public int ModeID { get; set; }
        public string Mode { get; set; }
        public DateTime Date { get; set; }
    }
}
