using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

//NPC dialouge
public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialouge dialougeData;

    //dialouge can change depending if they have all the keys or not
    public NPCDialouge initialDialouge;
    public NPCDialouge initialPostDialouge;
    public NPCDialouge friend2Dialouge;
    public NPCDialouge friend3Dialouge;
    public NPCDialouge allKeysDialouge;

    private DialougeController dialougeUI;

    [SerializeField] private UnityEvent dialougeFinish;
    private NPCDialouge activeData;

    private int dialougeIndex;
    private bool isTyping, isDialougeActive;
    public bool IsDialougeActive => isDialougeActive;

    private void Start(){
        dialougeUI = DialougeController.Instance;
    }

    public bool CanInteract(){
        return !isDialougeActive;
    }

    public void Interact(){
        if((PauseController.IsGamePaused && !isDialougeActive)){
            return;
        } if(isDialougeActive){
            NextLine();
        } else {
            StartDialouge();
        }
    }

    public void SetPromptVisible(bool visible) { }


    private NPCDialouge GetCurrentDialouge(){
        if (GameController.cageOpened)
        return allKeysDialouge;                 // after unlocking

        int caged = GameController.caged.Count;     // characters caught so far

        if (caged >= 2) return friend3Dialouge;     // starting friend + 2 caged = 3 in the cage
        if (caged == 1) return friend2Dialouge;     // 2 in the cage

        // 1 friend in the cage
        return GameController.talkedInitial ? initialPostDialouge : initialDialouge;
    }

    void StartDialouge(){
        string speaker = string.IsNullOrEmpty(GameController.startingFriendName) ? activeData.npcName : GameController.startingFriendName;
        Debug.Log(speaker);
        dialougeUI.SetNPCInfo(speaker);

        activeData = GetCurrentDialouge();

        if(activeData == null){
            return;
        }

        isDialougeActive = true;
        dialougeIndex = 0;

        //dialougeUI.SetNPCInfo(activeData.npcName);
        dialougeUI.ShowDialouge(true);

        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    void NextLine(){
        if(isTyping){
            // show full line
            StopAllCoroutines();
            dialougeUI.SetDialougeText(activeData.dialougeLines[dialougeIndex]);
            isTyping = false;
            return;
        } 

        dialougeUI.ClearChoices();

        //is end dialouge lines checked
        if(activeData.endDialougeLines.Length > dialougeIndex && activeData.endDialougeLines[dialougeIndex]){
            EndDialouge();
            return;
        }

        //check if there are choices set
        foreach(DialougeChoice dialougeChoice in activeData.choices){
            if(dialougeChoice.dialougeIndex == dialougeIndex){
                DisplayChoices(dialougeChoice);
                return;
            }
        }

        if(++dialougeIndex < activeData.dialougeLines.Length){
            DisplayCurrentLine();
        } else {
            EndDialouge();
        }
    }

    IEnumerator TypeLine(){
        isTyping = true;
        dialougeUI.SetDialougeText("");
        int i = 0;
        //letter by letter typing
        foreach(char letter in activeData.dialougeLines[dialougeIndex]){
            dialougeUI.SetDialougeText(dialougeUI.dialougeText.text += letter);
            //so the sound effects dont sound like a machine gun
            // if(letter != ' ' && i%2 == 0){
            //     SoundEffectManager.PlayVoice(activeData.voiceSound, activeData.voicePitch);
            // }
            i++;
            yield return new WaitForSeconds(activeData.typingSpeed);
        }

        isTyping = false;

        if(activeData.autoProgressLines.Length > dialougeIndex && activeData.autoProgressLines[dialougeIndex]){
            yield return new WaitForSeconds(activeData.autoProgressDelay);
            NextLine();
        }
    }

    //choice buttons
    void DisplayChoices(DialougeChoice choice){
        for(int i = 0; i < choice.choices.Length; i++){
            int nextIndex = choice.nextDialougeIndexes[i];
            dialougeUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex));
        }
    }

    //option is picked, set the dialouge index to the appropriate response
    void ChooseOption(int nextIndex){
        dialougeIndex = nextIndex;
        dialougeUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine(){
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    //stops dialouge, closes all windows
    public void EndDialouge(){
        bool wasInitial = activeData == initialDialouge;
        bool wasFreed  = activeData == allKeysDialouge;

        StopAllCoroutines();
        isDialougeActive = false;
        dialougeUI.SetDialougeText("");
        dialougeUI.ShowDialouge(false);
        PauseController.SetPause(false);

        if (wasInitial) GameController.talkedInitial = true;
        if (wasFreed) dialougeFinish?.Invoke();
    }
}
