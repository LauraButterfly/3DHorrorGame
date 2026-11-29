using UnityEngine;
using UnityEngine.SceneManagement;
//melissa code

//keep track of lives and keys
public static class GameController{
    public static int lives = 3;
    public static void loseLife(){
        lives = lives - 1;
    }

    public static bool hasKey1 {get; private set; } = false;
    public static void getKey1 (bool accquired){
        hasKey1 = accquired;
    }

    public static bool hasKey2 {get; private set; } = false;
    public static void getKey2 (bool accquired){
        hasKey1 = accquired;
    }

    public static bool hasKey3 {get; private set; } = false;
    public static void getKey3 (bool accquired){
        hasKey1 = accquired;
    }

}