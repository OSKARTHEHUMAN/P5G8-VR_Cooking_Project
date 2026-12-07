using UnityEngine;
using UnityEngine.UI;

public class UIButton : MonoBehaviour
{
    public InstructionManager instructionManager;
    public bool direction;
    Button button;
    void Start()
    {
        button = GetComponent<Button>();
        if (!direction)
        {
            button.interactable = false;
        }
    }

    public void CheckInteractable()
    {
        if (direction && instructionManager.currentInstruction == instructionManager.instructions.Length - 1)
        {
            button.interactable = false;
        }
        else if (!direction && instructionManager.currentInstruction == 0)
        {
            button.interactable = false;
        }
        else
        {
            button.interactable = true;
        }
    }
}
