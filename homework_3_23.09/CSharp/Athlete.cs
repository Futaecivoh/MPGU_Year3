namespace Inheritance;

public class Athlete
{
    public string Athlete_name { get; set; }
    public int Personal_best { get; set; }
    public Athlete(string athlete_name, int personal_best)
    {
        Athlete_name = athlete_name;
        Personal_best = personal_best;
    }
    
    public void ImprovePerformance()
    {
        Personal_best += 1;
    }
    
    public override string ToString()
    {
        return $"Имя Атлета: {Athlete_name}, " +
        $" Персональный рекорд: {Personal_best}";
    }
}