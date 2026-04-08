using System.ComponentModel.DataAnnotations;

namespace StudentPredictionApp.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public double StudyHours { get; set; }
        public double Attendance { get; set; }
        public double PreviousScore { get; set; }
        public double SleepHours { get; set; }

        public double PredictedScore { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}

