using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkoutService.Models;

namespace WorkoutService.WorkoutSessionData
{
   public interface IWorkoutSession
    {
        List<WorkoutSession> GetWorkoutSessions(string userId);

        WorkoutSession GetWorkoutSession(int id);

        WorkoutSession AddWorkoutSession(WorkoutSession workoutSession);

        void DeleteWorkoutSession(WorkoutSession workoutSession);

        WorkoutSession EditWorkoutSession(WorkoutSession workoutSession);
    }
}
