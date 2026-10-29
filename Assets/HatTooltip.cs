using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Shows a little help box the FIRST time you pick up a hat.
// Step 1: you grab a hat     -> "Put the hat on your head!"
// Step 2: hat goes on head   -> "Looking good!" (then it hides forever)
public class HatTooltip : MonoBehaviour
{
    public GameObject tooltip;    // the help box
    public TMP_Text tooltipText;  // the words inside the help box

    bool finished = false;        // becomes true after you wear a hat once

    void Start()
    {
        // Hide the help box when the game starts
        tooltip.SetActive(false);
    }

    // The hats call this when they get picked up
    public void HatPickedUp(SelectEnterEventArgs args)
    {
        // The hooks (and your head) also "pick up" hats. We only want hands!
        if (args.interactorObject is XRSocketInteractor) return;

        // Already done it once? Then don't show it again.
        if (finished) return;

        tooltipText.text = "Put the hat on your head!";
        tooltip.SetActive(true);
    }

    // The head socket calls this when a hat is put on your head
    public void HatOnHead()
    {
        if (finished) return;

        finished = true;
        tooltipText.text = "Looking good!";

        // Wait 2 seconds, then hide the help box
        Invoke("HideTooltip", 2f);
    }

    void HideTooltip()
    {
        tooltip.SetActive(false);
    }
}
