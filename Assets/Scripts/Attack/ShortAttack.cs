using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ShortAttack : MonoBehaviour
{
    [SerializeField] float destroyTime;
    [SerializeField] float damage;
    [SerializeField] bool canDamageMonster=false;

    int hitEnemyCount;

    void Awake(){
        hitEnemyCount=0;

        Destroy(gameObject,destroyTime);
    }

    void OnTriggerEnter2D(Collider2D other){
        if (hitEnemyCount > 0&&!canDamageMonster) return;

        Entity entity=other.GetComponent<Entity>();
        Player player=other.GetComponent<Player>();
        Monster monster=other.GetComponent<Monster>();

        if(player==null&&(monster==null||monster!=null&&!canDamageMonster)) return;

        entity.Damage(damage,true);
        Destroy(gameObject);
        hitEnemyCount++;
    }
}
