using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FitPulse_Authentication_Service.Authentication
{
    public class RegisterModel
    {
        [Required (ErrorMessage ="User Name is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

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
