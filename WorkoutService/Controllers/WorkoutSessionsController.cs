using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkoutService.Models;
using WorkoutService.WorkoutSessionData;

namespace WorkoutService.Controllers
{
    [ApiController]
    public class WorkoutSessionsController : ControllerBase
    {
        private IWorkoutSession _workoutSessionData;

        public WorkoutSessionsController(IWorkoutSession workoutSessionData)
        {
            _workoutSessionData = workoutSessionData;
        }

        [HttpGet]
        [Route("api/[controller]")]
        public IActionResult GetWorkoutSessions()
        {
            var workoutSessions = _workoutSessionData.GetWorkoutSessions();
            return Ok(workoutSessions);
        }

        [HttpGet]
        [Route("api/[controller]/{id}")]
        public IActionResult GetWorkoutSession(Guid id)
        {
            var workoutSession = _workoutSessionData.GetWorkoutSession(id);

            if (workoutSession != null)
            {
                return Ok(workoutSession);
            }

            return NotFound("Workout Session not found for this id");
        }

        [HttpPost]
        [Route("api/[controller]")]
        public IActionResult AddWorkoutSession([FromBody] WorkoutSession workoutSession)
        {
            if (workoutSession == null)
            {
                return BadRequest("Invalid data. Please provide valid WorkoutSession object.");
            }

            var addedWorkoutSession = _workoutSessionData.AddWorkoutSession(workoutSession);
            return CreatedAtAction(nameof(GetWorkoutSession), new { id = addedWorkoutSession.Id }, addedWorkoutSession);
        }

        [HttpPut]
        [Route("api/[controller]/{id}")]
        public IActionResult EditWorkoutSession(Guid id, [FromBody] WorkoutSession workoutSession)
        {
            if (workoutSession == null)
            {
                return BadRequest("Invalid data. Please provide valid WorkoutSession object.");
            }

            var existingWorkoutSession = _workoutSessionData.GetWorkoutSession(id);
            if (existingWorkoutSession == null)
            {
                return NotFound("Workout Session not found for this id");
            }

            workoutSession.Id = id;
            var editedWorkoutSession = _workoutSessionData.EditWorkoutSession(workoutSession);
            return Ok(editedWorkoutSession);
        }

        [HttpDelete]
        [Route("api/[controller]/{id}")]
        public IActionResult DeleteWorkoutSession(Guid id)
        {
            var existingWorkoutSession = _workoutSessionData.GetWorkoutSession(id);
            if (existingWorkoutSession == null)
            {
                return NotFound("Workout Session not found for this id");
            }

            _workoutSessionData.DeleteWorkoutSession(existingWorkoutSession);
            return Ok("Workout Session deleted successfully");
        }
    }
}
