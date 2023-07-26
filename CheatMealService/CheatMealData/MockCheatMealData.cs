using CheatMealService.CheatMealData;
using CheatMealService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class MockCheatMealData : ICheatMealData
{
    private List<CheatMeal> cheatMeals = new List<CheatMeal>()
    {
        new CheatMeal()
        {
            Id = 1,
            MealName = "cheat Data"
        },
       new CheatMeal()
        {
            Id = 2,
            MealName = "cheat Data"
        }

    };

    public CheatMeal AddCheatMeal(CheatMeal cheatMeal)
    {
        cheatMeal.Id = 2;
        cheatMeals.Add(cheatMeal);
        return cheatMeal;
    }

    public void DeleteCheatMeal(CheatMeal cheatMeal)
    {
        cheatMeals.RemoveAll(x => x.Id == cheatMeal.Id);
    }

    public CheatMeal EditCheatMeal(CheatMeal cheatMeal)
    {
        var existingMeal = cheatMeals.SingleOrDefault(x => x.Id == cheatMeal.Id);
        if (existingMeal != null)
        {
            existingMeal.UId = cheatMeal.UId;
            existingMeal.MealName = cheatMeal.MealName;
            existingMeal.MealType = cheatMeal.MealType;
            existingMeal.MealDescription = cheatMeal.MealDescription;
            existingMeal.MealCalory = cheatMeal.MealCalory;
            existingMeal.DateTime = cheatMeal.DateTime;
            existingMeal.ImageFilePath = cheatMeal.ImageFilePath;
        }
        return existingMeal;
    }

    public List<CheatMeal> GetCheatMeals(string userId)
    {
        return cheatMeals;
    }

    public CheatMeal GetCheatMeal(int id)
    {
        return cheatMeals.SingleOrDefault(x => x.Id == id);
    }
}
