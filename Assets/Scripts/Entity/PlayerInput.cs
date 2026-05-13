using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerInput : MonoBehaviour
{
    [HideInInspector] public float inputMove;
    [HideInInspector] public bool inputJump;
    [HideInInspector] public bool inputSkill;

    void Start(){
        
    }

    void Update(){
        inputMove=Input.GetAxisRaw("Horizontal");
        inputJump=Input.GetKeyDown(KeyCode.W);
        inputSkill=Input.GetKeyDown(KeyCode.LeftShift);
    }
}
