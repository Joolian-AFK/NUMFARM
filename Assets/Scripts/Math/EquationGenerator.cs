using UnityEngine;
using System.Data;

public class EquationGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumballGenerator numballGenerator;

    string[] signs = { "+", "-", "*" };
    int equationLength = 0;

    int solution = 0;

    // increase this to make equation require a higher solution
    int solutionRangeMultiplier = 1;

    string[] equationTemplates =
    {
        "N $ N",
        "N $ N $ N",
        "N $ N $ N $ N",
        "N $ N $ N $ N $ N"
    };

    void RefreshEquation()
    {
        // reset solution
        solution = 0;
        string equation;

        while (solution > GetMaxSolution() || solution < GetMinSolution())
        {
            // keep randomizing until we get an equation with the legal solution
            equation = GenerateEquation();
            solution = SolveEquation(equation);
        }
    }

    string GenerateEquation()
    {
        // get a template based on difficulty
        string template = equationTemplates[equationLength];
        string equation = "";

        // build equation by replacing elements randomly in template
        for (int i = 0; i < template.Length; i++)
        {
            char character = template[i];

            // insert numbers
            if (character == 'N')
            {
                equation += numballGenerator.GetRandomNumber().ToString();
            }

            // insert signs
            else if (character == '$')
            {
                equation += signs[Random.Range(0, signs.Length)];
            }

            // insert unrecognized characters
            else
            {
                equation += character;
            }
        }
        
        return equation;
    }

    int SolveEquation(string equation)
    {
        // solve equation
        DataTable table = new();
        var solution = table.Compute(equation, "");
        return System.Convert.ToInt16(solution);
    }

    int GetMaxSolution()
    {
        // now multiply it by 2, this is our maximum solution to prevent it from being too expensive to upgrade
        return (numballGenerator.GetMaxNumber() * 2) * solutionRangeMultiplier;
    }

    int GetMinSolution()
    {
        // this is our minimum solution to ensure player can't upgrade without finding a better generator first
        return (numballGenerator.GetMaxNumber() + 1) * solutionRangeMultiplier;
    }

    void Answer(int answer)
    {
        if (answer == solution)
        {
            numballGenerator.UpgradeSpeed();
            IncreaseDifficulty();
            RefreshEquation();
        }
    }

    void IncreaseDifficulty()
    {
        equationLength++;
        solutionRangeMultiplier += 1;

        // clamp values
        equationLength = Mathf.Clamp(equationLength, 1, equationTemplates.Length - 1);
    }

    void OnTriggerEnter(Collider other)
    {
        Numball numball = other.GetComponent<Numball>();
        if (numball != null)
        {
            Answer(numball.Number);
        }
    }
}
