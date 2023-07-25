using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace FitPulse_Authentication_Service.Authentication
{
    public class LoginModel
    {
        [Required (ErrorMessage = "User Name is required")]
        public string UserName { get; set; }

        [Required (ErrorMessage = "password is required")]
        public string Password { get; set; }
    }
}
