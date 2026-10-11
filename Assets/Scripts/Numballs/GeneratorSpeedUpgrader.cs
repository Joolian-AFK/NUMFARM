using UnityEngine;

public class GeneratorSpeedUpgrader : NumballGeneratorUpgrader
{
    protected override void OnTriggerEnter(Collider other)
    {
        // get Numball
        Numball numball = other.GetComponent<Numball>();
        if (numball == null) return;

        if (IsSolution(numball))
            CorrectNumballEffects(numball);

        else
            WrongNumballEffects(numball);
    }

    // Numball has to be equal to the solution of the equation
    protected override bool IsSolution(Numball numball)
    {
        return equationGenerator.IsSolution(numball.Number);
    }

    protected override void CorrectNumballEffects(Numball numball)
    {
        // absorb Numball and unlock next number in the generator's sequence
        numball.Absorb(transform, absorbAnimationDuration);
        numballGenerator.UpgradeSpeed();

        // make next equation more difficult and refresh text
        equationGenerator.IncreaseEquationDifficulty();
        UpdateTaskText();

        // upgrade FX
        IncreaseUpgradeCounter();
        EmitFireworks();
        Flash(correctColor);
    }

    public override void UpdateTaskText()
    {
        upgradeTask.text = equationGenerator.GetEquationString() + " = ?";
    }
}
