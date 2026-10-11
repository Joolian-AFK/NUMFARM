using System.Collections;
using TMPro;
using UnityEngine;

public class NumballGeneratorUpgrader : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumballGenerator numballGenerator;
    public EquationGenerator equationGenerator;
    [Space(5)]
    public TextMeshPro upgradeTitle;
    public TextMeshPro upgradeTask;
    public Transform flashingTextParent;
    [Space(5)]
    public ParticleSystem fireworks;

    [Header("ANIMATION")]
    public float absorbAnimationDuration = 0.5f;    // how long Numball takes to get absorbed
    [Space(5)]
    public int numberOfFireworks = 20;
    public Color upgradeColor = Color.white;        // color defining the upgrade itself, edit this for different upgrades
    public Color wrongColor = Color.red;            // flashing color when Numball is wrong
    public Color correctColor = Color.green;        // correct color when Numball is right
    public Color defaultColor = Color.white;        // for stuff that is supposed to look default
    [Space(5)]
    public float flashDuration = 0.125f;            // how long text takes to flash
    public float unflashDuration = 0.75f;           // how long text takes to return to normal color

    // flashing control
    Coroutine flashRoutine;
    TextMeshPro[] flashingText;

    // displaying upgrade string
    string titleBase;

    // track amount of upgrades
    protected int upgradeLevel = 1;

    string debugErrorMessage = "Called in the parent class. Make sure to override this method in a child class";

    protected virtual void Start()
    {
        // grab flashing text
        flashingText = flashingTextParent.GetComponentsInChildren<TextMeshPro>();

        // set colors of text to match upgrade-specific color
        upgradeTitle.color = upgradeColor;

        // needed to display upgrade levels correctly
        titleBase = upgradeTitle.text;

        // set correct title with added level
        upgradeTitle.text += " " + RomanNumerals.NumberToNumeral(upgradeLevel);

        // now display task correctly
        UpdateTaskText();
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        Debug.LogError(debugErrorMessage);
    }

    protected void WrongNumballEffects(Numball numball)
    {
        // absorb Numball and flash red
        numball.Absorb(transform, absorbAnimationDuration);
        Flash(wrongColor);
    }

    protected virtual bool IsSolution(Numball numball)
    {
        Debug.LogError(debugErrorMessage);
        return false;
    }

    protected virtual void CorrectNumballEffects(Numball numball)
    {
        Debug.LogError(debugErrorMessage);
    }

    protected void IncreaseUpgradeCounter()
    {
        // increase upgrade counter
        upgradeLevel += 1;

        upgradeTitle.text = titleBase + " " + RomanNumerals.NumberToNumeral(upgradeLevel);
    }

    protected void EmitFireworks()
    {
        // fireworks! Set color and emit
        var fireworksMain = fireworks.main;
        fireworksMain.startColor = upgradeColor;
        fireworks.Emit(numberOfFireworks);
    }

    // flash text
    protected void Flash(Color color)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine(flashingText, color, defaultColor));
    }

    IEnumerator FlashRoutine(TextMeshPro[] flashingMeshes, Color flashColor, Color returnColor)
    {
        Color initColor = flashingMeshes[0].color;
        float time = 0f;

        // flash first
        while (time < flashDuration)
        {
            time += Time.deltaTime;
            foreach(TextMeshPro textMesh in flashingMeshes)
            {
                textMesh.color = Color.Lerp(initColor, flashColor, time / flashDuration);
            }
            yield return null;
        }

        time = 0f;

        // return back to default color
        while (time < unflashDuration)
        {
            time += Time.deltaTime;
            foreach (TextMeshPro textMesh in flashingMeshes)
            {
                textMesh.color = Color.Lerp(flashColor, returnColor, time / unflashDuration);
            }
            yield return null;
        }

        // end routine
        foreach (TextMeshPro textMesh in flashingMeshes)
        {
            textMesh.color = returnColor;
        }
        flashRoutine = null;
    }

    public virtual void UpdateTaskText()
    {
        Debug.LogError(debugErrorMessage);
    }
}
