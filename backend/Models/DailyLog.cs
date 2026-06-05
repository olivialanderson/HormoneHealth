namespace backend.Models;

public class DailyLog
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int EnergyLevel { get; set; }
    public int MoodLevel { get; set; }
    public double SleepHours { get; set; }
    public int AcneScore { get; set; }
    public int HairGrowthScore { get; set; }
    public double? Weight { get; set; }
    public int ExerciseDuration { get; set; }
    public string? BloodSugarSymptoms { get; set; }
    public string? MedicationsTaken { get; set; }
    public string? Notes { get; set; }
}