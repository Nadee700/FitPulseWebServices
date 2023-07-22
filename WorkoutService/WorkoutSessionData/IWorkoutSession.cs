using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkoutService.Models;

namespace WorkoutService.WorkoutSessionData
{
   public interface IWorkoutSession
    {
        List<WorkoutSession> GetWorkoutSessions();

        WorkoutSession GetWorkoutSession(Guid id);

        WorkoutSession AddWorkoutSession(WorkoutSession workoutSession);

        void DeleteWorkoutSession(WorkoutSession workoutSession);

        WorkoutSession EditWorkoutSession(WorkoutSession workoutSession);
    }
}
