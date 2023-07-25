using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitPulse_Authentication_Service.Authentication
{
    public class ApplicationUser:IdentityUser
    {
        public int UId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public string Gender { get; set; }
        public double DailyCalorieBurnGoal { get; set; }
        public double DailyWorkoutGoal { get; set; }
        public double DailyDistanceGoal { get; set; }
    }
}
