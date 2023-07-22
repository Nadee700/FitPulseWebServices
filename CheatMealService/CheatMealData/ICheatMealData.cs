using CheatMealService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheatMealService.CheatMealData
{
    public interface ICheatMealData
    {
        List<CheatMeal> GetCheatMeals();

        CheatMeal GetCheatMeal(Guid id);

        CheatMeal AddCheatMeal(CheatMeal cheatMeal);

        void DeleteCheatMeal(CheatMeal cheatMeal);

        CheatMeal EditCheatMeal(CheatMeal cheatMeal);
    }
}
