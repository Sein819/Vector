using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ClearZone : MonoBehaviour
{
    [SerializeField] int nextStage;
    void Awake(){
    }

    void Update(){
    }

    void OnTriggerEnter2D(Collider2D other){
        Player player=other.GetComponent<Player>();
        if(player==null) return;
        GameManager.instance.NextStage(nextStage);
    }
}
