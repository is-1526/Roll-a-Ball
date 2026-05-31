using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerChange : MonoBehaviour
{
    GameObject[] characters;
    GameObject currentChar;
    Animator anim;
    public float moveSpeed;

    int _currentCharNum = 0;
    void Start()
    {
        characters = GameObject.FindGameObjectsWithTag ("Player");

        ChangeCharacter (_currentCharNum); 
    }

    void ChangeCharacter(int _currentCharNum)
    {
        foreach (GameObject gObj in characters)        
        {
            gObj.SetActive (false);
        }
        currentChar = characters[_currentCharNum];         
        currentChar.SetActive (true);
    }
    void Update()
    {
        if (Input.GetKeyDown("q"))
        {
            if (_currentCharNum == characters.Length - 1)
            {
                _currentCharNum = 0;
            }
            else
            {
                _currentCharNum++;
            }
            ChangeCharacter (_currentCharNum);
        }
    }
}