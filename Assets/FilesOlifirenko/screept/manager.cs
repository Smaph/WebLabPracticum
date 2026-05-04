using UnityEngine;

public class SceneController : MonoBehaviour
{
    public DragAndDrop pipetteDragScript;
    public MonoBehaviour[] colorScripts; // Все скрипты "color" на металле
    private int dropCount = 0;
    private bool unlocked = false;

    // Этот метод будет вызываться из Pincet.cs при каждом отпускании
    public void RegisterMetalDrop()
    {
        dropCount++;

        if (dropCount >= 3 && !unlocked)
        {
            unlocked = true;
            EnableActions();
        }
    }

    private void EnableActions()
    {
        if (pipetteDragScript != null)
            pipetteDragScript.enabled = true;

        foreach (var script in colorScripts)
        {
            if (script != null)
                script.enabled = true;
        }

        Debug.Log("Pipette and color scripts are now enabled.");
    }

    private void Start()
    {
        // блокируем все до 3-х отпусканий
        pipetteDragScript.enabled = false;

        foreach (var script in colorScripts)
        {
            if (script != null)
                script.enabled = false;
        }
    }
}