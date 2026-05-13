using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OpenDoor : MonoBehaviour
{
    [SerializeField] GameObject[] walls;
    
    bool isOpen;

    void Awake(){
        isOpen=false;
    }

    void Start(){
        for(int i=0;i<walls.Length;i++) walls[i].SetActive(true);
    }

    void Update(){
    }

    void OnTriggerEnter2D(Collider2D other){
        if(isOpen) return;

        Player player=other.GetComponent<Player>();
        if(player==null) return;

        for(int i=0;i<walls.Length;i++) walls[i].SetActive(false);
        isOpen=true;
        gameObject.SetActive(false);
    }
}
