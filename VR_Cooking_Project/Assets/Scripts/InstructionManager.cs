using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InstructionManager : MonoBehaviour
{
    public string[] instructions;
    public TextMeshProUGUI instructionsText;
    public TextMeshProUGUI pageCounterText;
    public int currentInstruction = 0;
    public UIButton[] buttons;

    private void Start()
    {
        pageCounterText.text = $"{currentInstruction + 1}/{instructions.Length}";
    }

    public void ChangeInstruction(bool direction)
    {
        if (direction)
        {
            instructionsText.text = instructions[currentInstruction++];
        }
        else
        {
            instructionsText.text = instructions[currentInstruction--];
        }
        pageCounterText.text = $"{currentInstruction + 1}/{instructions.Length}";
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].CheckInteractable();
        }
    }
}
