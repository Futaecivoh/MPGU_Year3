namespace Inheritance;

public class Sprinter : Athlete
{
    public int Sprint_distance { get; set; }
    public Sprinter(string athlete_name,
                    int personal_best,
                    int sprint_distance)
                    : base(athlete_name, personal_best)
    {
        Sprint_distance = sprint_distance;
    }
    public new void ImprovePerformance()
    {
        if (Sprint_distance >= 5)
        {
            Personal_best += 4;
        }
        else
        {
            Personal_best += 2;
        }
        }
    //     public override void ImprovePerformance()
    //      {
    //     if (Sprint_distance >= 200)
    //         Personal_best += 5;
    //     else
    //         Personal_best += 3;
    //      }

    public override string ToString()
    {
        return $"Имя Раннера: {Athlete_name}, " +
        $"Персональный рекорд: {Personal_best}, " +
        $"Дальность спринта: {Sprint_distance}";
    }
}