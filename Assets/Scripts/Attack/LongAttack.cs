using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LongAttack : MonoBehaviour
{
    [SerializeField] float destroyTime;
    [SerializeField] float damage;
    [SerializeField] float vel;

    [HideInInspector] public Transform target;
    Rigidbody2D myRigid;

    int hitEnemyCount;

    void Awake(){
        myRigid=GetComponent<Rigidbody2D>();

        hitEnemyCount=0;

        Destroy(gameObject,destroyTime);
    }

    public void Init(bool flip, Transform target){
        this.target=target;

        myRigid.AddForce(target==null?new Vector2(flip?-vel:vel,0):(target.position - transform.position).normalized*vel, ForceMode2D.Impulse);
    }

    void OnTriggerEnter2D(Collider2D other){
        if (hitEnemyCount > 0) return;
        
        if(other.gameObject.layer == LayerMask.NameToLayer("Floor")) Destroy(gameObject);

        Obstacle obs=other.GetComponent<Obstacle>();
        Player player=other.GetComponent<Player>();

        if(obs==null&&player==null) return;

        if(player!=null) player.Damage(damage,true);
        if(obs!=null) obs.Damage(damage);

        Destroy(gameObject);
        hitEnemyCount++;
    }
}
