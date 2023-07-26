using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkoutService.DBContext;
using WorkoutService.Models;

namespace WorkoutService.WorkoutSessionData
{
    public class DBWorkoutSessionData : IWorkoutSession
    {
        private DatabaseContext _workoutDBContext;

        public DBWorkoutSessionData(DatabaseContext workoutDBContext)
        {
            _workoutDBContext = workoutDBContext;
        }

        public WorkoutSession AddWorkoutSession(WorkoutSession workoutSession)
        {
            _workoutDBContext.WorkoutSessions.Add(workoutSession);
            _workoutDBContext.SaveChanges();
            return workoutSession;
        }

        public void DeleteWorkoutSession(WorkoutSession workoutSession)
        {
            _workoutDBContext.WorkoutSessions.Remove(workoutSession);
            _workoutDBContext.SaveChanges();
        }

        public WorkoutSession EditWorkoutSession(WorkoutSession workoutSession)
        {
            var existingWorkoutSession = _workoutDBContext.WorkoutSessions.Find(workoutSession.Id);
            if (existingWorkoutSession != null)
            {
                existingWorkoutSession.Distance = workoutSession.Distance;
                existingWorkoutSession.Duration = workoutSession.Duration;
                existingWorkoutSession.CaloryPerMinute = workoutSession.CaloryPerMinute;
                existingWorkoutSession.ModeID = workoutSession.ModeID;
                existingWorkoutSession.Mode = workoutSession.Mode;
                existingWorkoutSession.Date = workoutSession.Date;

                _workoutDBContext.SaveChanges();
            }
            return existingWorkoutSession;
        }

        public WorkoutSession GetWorkoutSession(int id)
        {
            return _workoutDBContext.WorkoutSessions.Find(id);
        }

        public List<WorkoutSession> GetWorkoutSessions(string userId)
        {
            return _workoutDBContext.WorkoutSessions.Where(workout => workout.UId == userId).ToList();
        }
    }
}
