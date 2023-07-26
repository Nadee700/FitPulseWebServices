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
        public IActionResult GetCheatMeals([FromHeader] string userId)
        {
            var cheatMeals = _cheatMealData.GetCheatMeals(userId);
            return Ok(cheatMeals);
        }

        [HttpGet]
        [Route("api/[controller]/{id}")]
        public IActionResult GetCheatMeal(int id)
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
            if (cheatMeal == null)
            {
                return BadRequest("CheatMeal data is missing. Please provide the required information.");
            }

            // You can add more specific validations for the properties of CheatMeal if needed.
            if (string.IsNullOrEmpty(cheatMeal.MealName))
            {
                return BadRequest("The Name field is required.");
            }

            // If other properties have specific requirements, add their validations here.

            try
            {
                var addedCheatMeal = _cheatMealData.AddCheatMeal(cheatMeal);
                return CreatedAtAction(nameof(GetCheatMeal), new { id = addedCheatMeal.Id }, addedCheatMeal);
            }
            catch (Exception ex)
            {
                // Log the exception for further investigation (optional but recommended)
                // logger.LogError(ex, "An error occurred while processing the request.");

                // Return a 500 Internal Server Error with the specific error code and reason
                return StatusCode(500, $"Error: {ex.HResult}, Reason: {ex.Message}");
            }
        }


        [HttpPut]
        [Route("api/[controller]/{id}")]
        public IActionResult EditCheatMeal(int id, [FromBody] CheatMeal cheatMeal)
        {
            var existingCheatMeal = _cheatMealData.GetCheatMeal(id);
            if (existingCheatMeal == null)
            {
                return NotFound("Cheat Meal not found for this id");
            }

            var editedCheatMeal = _cheatMealData.EditCheatMeal(cheatMeal);
            return Ok(editedCheatMeal);
        }

        [HttpDelete]
        [Route("api/[controller]/{id}")]
        public IActionResult DeleteCheatMeal(int id)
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
