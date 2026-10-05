using System.Collections;
using TMPro;
using UnityEngine;

public class NumballGeneratorSpeedUpgrader : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumballGenerator numballGenerator;
    public EquationGenerator equationGenerator;
    public TextMeshPro upgradeCounter;
    public TextMeshPro flashText;
    public ParticleSystem fireworks;

    [Header("ATTRIBUTES")]
    public float absorbAnimationDuration = 1;
    public float flashDuration = 0.5f;
    public Color flashColor = Color.red;
    public int numFireworks = 20;
    public Color fireworksColor = Color.green;
    Color returnColor;
    Coroutine flashRoutine;

    int numberOfUpgrades = 0;

    void Start()
    {
        // get initial text color to return to after flashing
        returnColor = flashText.color;
    }

    void OnTriggerEnter(Collider other)
    {
        // get Numball
        Numball numball = other.GetComponent<Numball>();
        if (numball == null) return;

        // Numball has to be equal to the equation's solution
        if (equationGenerator.IsSolution(numball.Number))
        {
            // absorb Numball and unlock next number in the generator's sequence
            numball.Absorb(transform, absorbAnimationDuration);
            numballGenerator.UpgradeSpeed();

            // make next equation more difficult and refresh
            equationGenerator.IncreaseDifficulty();

            // increase upgrade counter
            numberOfUpgrades += 1;
            upgradeCounter.text = "";
            for (int i = 0; i < numberOfUpgrades; i++)
            {
                upgradeCounter.text += "+";
            }

            // fireworks!! Set color and emit
            var fireworksMain = fireworks.main;
            fireworksMain.startColor = fireworksColor;
            fireworks.Emit(numFireworks);
        }

        // NUMBALL IS WRONG!!!
        else
        {
            // flash and absorb Numball
            numball.Absorb(transform, absorbAnimationDuration);
            Flash();
        }
    }

    void Flash()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(flashText, flashColor, returnColor));
    }

    IEnumerator FlashRoutine(TextMeshPro textMesh, Color flashColor, Color returnColor)
    {
        Color initColor = textMesh.color;
        float time = 0f;

        // flash first
        while (time < flashDuration / 2)
        {
            time += Time.deltaTime;
            textMesh.color = Color.Lerp(initColor, flashColor, time / flashDuration / 2);
            yield return null;
        }

        // return back to default color
        while (time < flashDuration)
        {
            time += Time.deltaTime;
            textMesh.color = Color.Lerp(flashColor, returnColor, time / flashDuration);
            yield return null;
        }

        // end routine
        textMesh.color = returnColor;
        flashRoutine = null;
    }
}
