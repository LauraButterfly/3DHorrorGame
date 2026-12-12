using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] TMP_Text keyText;
    [SerializeField] TMP_Text puzzleText;
    [SerializeField] GameObject keyPanel;
    [SerializeField] GameObject puzzlePanel;

    [SerializeField] private ObjectPuzzle Puzzle;
    
    void Start()
    {
        puzzlePanel.SetActive(false);
        keyPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(GameController.talkedInitial){ 
            keyPanel.SetActive(true); 
        }

        keyText.text = $"{GameController.GetKeyCount()}/3";

        if(Puzzle.GetPuzzleCount() >= 1 && !Puzzle.SolvedStatus()){
            puzzlePanel.SetActive(true);
            puzzleText.text = $"{Puzzle.GetPuzzleCount()}/3";
        } else {
            puzzlePanel.SetActive(false);
        }
    }
}
