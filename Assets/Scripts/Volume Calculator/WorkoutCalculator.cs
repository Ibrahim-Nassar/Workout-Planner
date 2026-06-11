using UnityEngine;

public static class WorkoutCalculator
{
    public static string CalculateWorkoutResult(int sleep, int energy, int meal, int soreness)
    {
        float readiness = (sleep + energy + meal) / 3.0f;

        if (soreness >= 8)
            return "High soreness. Do 2 light sets of 12 reps.";

        int sets;
        int reps;

        if (readiness >= 7)
        {
            sets = 4;
            reps = 6;
        }
        else if (readiness >= 5)
        {
            sets = 3;
            reps = 10;
        }
        else if (readiness >= 3)
        {
            sets = 2;
            reps = 10;
        }
        else
        {
            sets = 2;
            reps = 12;
        }

        if (soreness >= 6)
        {
            reps += 2;
            if (reps > 12) reps = 12;
        }

        return "Readiness: " + readiness.ToString("F1") + "\nSets: " + sets + "\nReps: " + reps;
    }
}
