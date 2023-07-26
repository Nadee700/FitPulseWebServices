using CheatMealService.DBContext;
using CheatMealService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheatMealService.CheatMealData
{
    public class DBCheatMealData : ICheatMealData
    {
        private DatabaseContext _cheatMealContext;
        public DBCheatMealData(DatabaseContext cheatMealContext)
        {
            _cheatMealContext = cheatMealContext;
        }
        public CheatMeal AddCheatMeal(CheatMeal cheatMeal)
        {
            _cheatMealContext.CheatMeals.Add(cheatMeal);
            _cheatMealContext.SaveChanges();
            return cheatMeal;
        }

        public void DeleteCheatMeal(CheatMeal cheatMeal)
        {
            var existingCheatMeal = _cheatMealContext.CheatMeals.SingleOrDefault(x => x.Id == cheatMeal.Id);
            if (existingCheatMeal != null)
            {
                _cheatMealContext.CheatMeals.Remove(existingCheatMeal);
                _cheatMealContext.SaveChanges();
            }
        }

        public CheatMeal EditCheatMeal(CheatMeal cheatMeal)
        {
            var existingCheatMeal = _cheatMealContext.CheatMeals.SingleOrDefault(x => x.Id == cheatMeal.Id);
            if (existingCheatMeal != null)
            {
                existingCheatMeal.UId = cheatMeal.UId;
                existingCheatMeal.MealName = cheatMeal.MealName;
                existingCheatMeal.MealType = cheatMeal.MealType;
                existingCheatMeal.MealDescription = cheatMeal.MealDescription;
                existingCheatMeal.MealCalory = cheatMeal.MealCalory;
                existingCheatMeal.DateTime = cheatMeal.DateTime;
                existingCheatMeal.ImageFilePath = cheatMeal.ImageFilePath;

                _cheatMealContext.SaveChanges();
            }
            return existingCheatMeal;
        }

        public CheatMeal GetCheatMeal(int id)
        {
            return _cheatMealContext.CheatMeals.SingleOrDefault(x => x.Id == id);
        }

        public List<CheatMeal> GetCheatMeals(string userId)
        {
            return _cheatMealContext.CheatMeals.Where(cheatmeal => cheatmeal.UId == userId).ToList();
        }
    }
}
