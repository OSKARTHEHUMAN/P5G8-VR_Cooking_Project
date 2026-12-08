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
    public GameObject[] animationObjects;

    private void Start()
    {
        pageCounterText.text = $"{currentInstruction + 1}/{instructions.Length}";
    }

    public void ChangeInstruction(bool direction)
    {
        if (direction)
        {
            currentInstruction++;
            instructionsText.text = instructions[currentInstruction];
        }
        else
        {
            currentInstruction--;
            instructionsText.text = instructions[currentInstruction];
        }
        pageCounterText.text = $"{currentInstruction + 1}/{instructions.Length}";
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].CheckInteractable();
        }
        switch (currentInstruction) 
        {
            case 1:
                animationObjects[0].SetActive(true);

                break;
            case 3:
                animationObjects[1].SetActive(true);
                break;
            case 5:
                animationObjects[2].SetActive(true);
                break;
            default:
                animationObjects[0].SetActive(false);
                animationObjects[1].SetActive(false);
                animationObjects[2].SetActive(false);
                break;

        }

    }
    
}
