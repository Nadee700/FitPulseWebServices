using CheatMealService.CheatMealData;
using CheatMealService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CheatMealService.Controllers
{
    [ApiController]
    public class CheatMealsController : ControllerBase
    {
        private ICheatMealData _cheatMealData;

        public CheatMealsController(ICheatMealData cheatMealData)
        {
            _cheatMealData = cheatMealData;
        }

        [HttpGet]
        [Route("api/[controller]")]
        public IActionResult GetCheatMeals()
        {
            var cheatMeals = _cheatMealData.GetCheatMeals();
            return Ok(cheatMeals);
        }

        [HttpGet]
        [Route("api/[controller]/{id}")]
        public IActionResult GetCheatMeal(Guid id)
        {
            var cheatMeal = _cheatMealData.GetCheatMeal(id);

            if (cheatMeal != null)
            {
                return Ok(cheatMeal);
            }

            return NotFound("Cheat Meal not found for this id");
        }

        [HttpPost]
        [Route("api/[controller]")]
        public IActionResult AddCheatMeal([FromBody] CheatMeal cheatMeal)
        {
            var addedCheatMeal = _cheatMealData.AddCheatMeal(cheatMeal);
            return CreatedAtAction(nameof(GetCheatMeal), new { id = addedCheatMeal.Id }, addedCheatMeal);
        }

        [HttpPut]
        [Route("api/[controller]/{id}")]
        public IActionResult EditCheatMeal(Guid id, [FromBody] CheatMeal cheatMeal)
        {
            var existingCheatMeal = _cheatMealData.GetCheatMeal(id);
            if (existingCheatMeal == null)
            {
                return NotFound("Cheat Meal not found for this id");
            }

            cheatMeal.Id = id;
            var editedCheatMeal = _cheatMealData.EditCheatMeal(cheatMeal);
            return Ok(editedCheatMeal);
        }

        [HttpDelete]
        [Route("api/[controller]/{id}")]
        public IActionResult DeleteCheatMeal(Guid id)
        {
            var existingCheatMeal = _cheatMealData.GetCheatMeal(id);
            if (existingCheatMeal == null)
            {
                return NotFound("Cheat Meal not found for this id");
            }

            _cheatMealData.DeleteCheatMeal(existingCheatMeal);
            return Ok("Cheat Meal deleted successfully");
        }
    }
}
