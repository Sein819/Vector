using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AllAttack : MonoBehaviour
{
    protected SpriteRenderer mySR;
    protected Rigidbody2D myRigid;
    protected Animator animator;
    protected Collider2D myCol;
    [SerializeField] GameObject destroyedParticle;
    [SerializeField] AudioClip destroySound;

    Vector2 lastVelocity;

    [SerializeField] protected float maxDurability;
    [SerializeField] protected float durability;
    [HideInInspector] public bool destroyed;

    [SerializeField] protected float damageMultiplier;

    protected virtual void Awake(){
        mySR=GetComponent<SpriteRenderer>();
        myRigid=GetComponent<Rigidbody2D>();
        animator=GetComponent<Animator>();
        myCol = GetComponent<Collider2D>();
    }

    protected virtual void Start(){
        durability=maxDurability;

        destroyed=false;
    }

    protected virtual void FixedUpdate(){
        lastVelocity = myRigid.linearVelocity;
    }

    public void Damage(float amount){
        durability-=amount;
        if(durability<=0) Die();
    } 

    void Die(){
        if(destroyed) return;

        destroyed=true;
        StartCoroutine(Dying());
    }

    protected virtual IEnumerator Dying(){
        if(destroySound!=null) AudioManager.instance.PlaySFX(destroySound);
        if(destroyedParticle!=null) Instantiate(destroyedParticle,transform.position,Quaternion.identity);
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision){
        if(destroyed) return;

        Entity entity = collision.gameObject.GetComponent<Entity>();
        if(entity!=null){            
            if(lastVelocity.magnitude<10) return;

            float damage = lastVelocity.magnitude * damageMultiplier;

            damage=Mathf.Clamp(damage,0,durability);
            entity.Damage(damage,true);
            Damage(damage);
            // Debug.Log(damage);
        }
    }
}
