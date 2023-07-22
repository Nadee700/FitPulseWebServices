using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheatMealService.Models
{
    public class CheatMeal
    {
        public Guid Id { get; set; }

        public string UId { get; set; }

        public string MealName { get; set; }

        public string MealType { get; set; }

        public string MealDescription { get; set; }

        public double MealCalory { get; set; }

        public DateTime DateTime { get; set; }

        public string ImageFilePath { get; set; }
    }
}
