using UnityEngine;

public class GeneratorSequenceUpgrader : NumballGeneratorUpgrader
{
    //[Header("SUB-DEPENDENCIES")]
    //public GeneratorSpeedUpgrader speedUpgrader;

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

    // Numball has to be equal to the next locked number in the sequence
    protected override bool IsSolution(Numball numball)
    {
        return numball.Number == numballGenerator.GetLockedNumber();
    }

    protected override void CorrectNumballEffects(Numball numball)
    {
        // absorb Numball and unlock next number in the generator's sequence
        numball.Absorb(transform, absorbAnimationDuration);
        numballGenerator.UpgradeSequence();
        UpdateTaskText();

        // update equation, otherwise equations could become solvable through this generator after sequence upgrade
        // equationGenerator.RefreshEquation();
        // speedUpgrader.UpdateTaskText();

        // upgrade FX
        IncreaseUpgradeCounter();
        EmitFireworks();
        Flash(correctColor);
    }

    public override void UpdateTaskText()
    {
        string sequenceString = string.Join(", ", numballGenerator.GetSequence()) + ", ?";
        upgradeTask.text = sequenceString;
    }
}
