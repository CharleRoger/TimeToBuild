using System;
using TimeToBuild.Utils;

namespace TimeToBuild.Core
{
    public class LaunchScheduler
    {
        public enum Schedule
        {
            None,
            Now,
            Earliest,
            NextMorning
        }

        private Schedule ScheduledLaunch;
        public double LaunchTimeEarliest = -1;

        public void ScheduleLaunch(Schedule schedule)
        {
            UnscheduleLaunch();

            ScheduledLaunch = schedule;
        }

        public void UnscheduleLaunch()
        {
            ScheduledLaunch = Schedule.None;
        }

        public void ResetTime()
        {
            HighLogic.CurrentGame.flightState.universalTime = TimeToBuildManager.Instance.Scenario.EditorStartTime;
            UnscheduleLaunch();
        }

        public void WarpToLaunchIfScheduled()
        {
            if (ScheduledLaunch == Schedule.None) return;

            HighLogic.CurrentGame.flightState.universalTime = GetLaunchTime(ScheduledLaunch);
            UnscheduleLaunch();
        }

        public double GetLaunchTime(Schedule schedule)
        {
            if (schedule == Schedule.Now) return MiscUtils.CurrentTime;
            if (schedule == Schedule.Earliest) return LaunchTimeEarliest;
            if (schedule == Schedule.NextMorning) return Math.Ceiling((LaunchTimeEarliest - TimeToBuildManager.Instance.Profile.MorningTime) / TimeToBuildManager.Instance.Calendar.Day) * TimeToBuildManager.Instance.Calendar.Day + TimeToBuildManager.Instance.Profile.MorningTime;
            return 0;
        }

        public string GetLaunchText(Schedule schedule)
        {
            if (schedule == Schedule.Now) return LocalizerCache.LaunchNow;
            if (schedule == Schedule.Earliest) return LocalizerCache.WarpToEarliestLaunch;
            if (schedule == Schedule.NextMorning) return LocalizerCache.WarpToNextMorning;
            return "";
        }
    }
}