using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnMonsters : MonoBehaviour
{
    [SerializeField] GameObject[] monsters;
    [SerializeField] GameObject[] walls;
    [SerializeField] Vector3[] summonPos;

    bool spawn;
    [HideInInspector] public int enemyAmount;

    void Awake(){
        spawn=false;
        enemyAmount=0;
    }

    void Start(){
        for(int i=0;i<walls.Length;i++) walls[i].SetActive(false);
    }

    void Update(){
        if(!spawn) return;
        if(enemyAmount==0) {
            gameObject.SetActive(false);
            for(int i=0;i<walls.Length;i++) walls[i].SetActive(false);
        }
    }

    void SummonMonsters(){
        for(int i=0;i<walls.Length;i++) walls[i].SetActive(true);
        for(int i=0;i<summonPos.Length;i++) {
            Monster mons= Instantiate(monsters[Random.Range(0,monsters.Length)], summonPos[i], Quaternion.identity).GetComponent<Monster>();
            mons.spawner=this;
            enemyAmount++;
        }
    }

    void OnTriggerEnter2D(Collider2D other){
        if(spawn) return;

        Player player=other.GetComponent<Player>();
        if(player==null) return;
        SummonMonsters();

        spawn=true;
    }
}
