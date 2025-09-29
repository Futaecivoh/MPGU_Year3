namespace Inheritance;

public class Jumper : Athlete
{
    public int Jump_category { get; set; }
    public Jumper(string athlete_name,
                    int personal_best,
                    int jump_category)
                    : base(athlete_name, personal_best)
    {
        Jump_category = jump_category;
    }

    public new void ImprovePerformance()
    {
        if (Jump_category >= 5)
        {
            Personal_best += 4;
        }
        else
        {
            Personal_best += 2;
        }
        }
    /*
    public override void ImprovePerformance()
    {
    if (Jump_category >= 5)
        Personal_best += 4;
    else
        Personal_best += 2;
    }
    */
    public override string ToString()
    {
        return $"Имя Раннера: {Athlete_name}, " +
        $"Персональный рекорд: {Personal_best}, " +
        $"Категория прыжка: {Jump_category}";
    }
}