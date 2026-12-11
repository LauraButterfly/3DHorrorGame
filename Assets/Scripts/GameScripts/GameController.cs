using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;
//melissa code

//keep track of lives and keys
public static class GameController{
    public static int lives = 3;
    public static bool[] piecesCollected = new bool[3];
    public static List<int> caged = new List<int>();
    public static int currentCharacter = -1;
    //character already locked in the cage when a new game starts (not playable), -1 = not picked yet
    public static int startingCaged = -1;
    public static int keyCount = 0;

    //keys already used on a cage lock
    public static int keysUsed = 0;

    public static bool HasUnusedKey() => keyCount > keysUsed;

    //uses up one key, returns false if the player has none left
    public static bool UseKey(){
        if (!HasUnusedKey()) return false;
        keysUsed++;
        return true;
    }

    public static int getLives(){
        return lives;
    }

    public static void loseLife(){
        lives = lives - 1;
        hasKey1 = false;
        hasKey2 = false;
        hasKey3 = false;
        keyCount = 0;
        keysUsed = 0;
        Array.Clear(piecesCollected, 0, piecesCollected.Length);

        if (currentCharacter >= 0 && !caged.Contains(currentCharacter)){
            caged.Add(currentCharacter);
        }
        currentCharacter = -1;
    }

    public static void Restart(){
        lives = 3;
        hasKey1 = false;
        hasKey2 = false;
        hasKey3 = false;
        keyCount = 0;
        keysUsed = 0;
        caged.Clear();
        Array.Clear(piecesCollected, 0, piecesCollected.Length);
        currentCharacter = -1;
        startingCaged = -1;
    }

    public static bool hasKey1 {get; private set; } = false;
    public static bool hasKey2 {get; private set; } = false;
    public static bool hasKey3 {get; private set; } = false;
    
    public static void getKey (bool accquired, int keyId){
        switch(keyId){
            case 1: 
                hasKey1 = accquired;
                keyCount++;
                break;
            case 2:
                hasKey2 = accquired;
                keyCount++;
                break;
            case 3:
                hasKey3 = accquired;
                keyCount++;
                break;
        }
    }

    public static int GetKeyCount(){
        return keyCount;
    }

}