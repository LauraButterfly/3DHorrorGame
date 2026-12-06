using UnityEngine;
using UnityEngine.SceneManagement;
//melissa code

//keep track of lives and keys
public static class GameController{
    public static int lives = 3;

    public static int getLives(){
        return lives;
    }

    public static void loseLife(){
        lives = lives - 1;
        hasKey1 = false;
        hasKey2 = false;
        hasKey3 = false;
    }

    public static void Restart(){
        lives = 3;
        hasKey1 = false;
        hasKey2 = false;
        hasKey3 = false;
    }

    public static bool hasKey1 {get; private set; } = false;
    public static bool hasKey2 {get; private set; } = false;
    public static bool hasKey3 {get; private set; } = false;
    
    public static void getKey (bool accquired, int keyId){
        switch(keyId){
            case 1: 
                hasKey1 = accquired;
                break;
            case 2:
                hasKey2 = accquired;
                break;
            case 3:
                hasKey3 = accquired;
                break;
        }
    }

    public static bool[] piecesCollected = new bool[3];

}