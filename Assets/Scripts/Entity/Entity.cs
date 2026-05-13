using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected SpriteRenderer mySR;
    protected Rigidbody2D myRigid;
    protected Animator animator;
    protected Collider2D myCol;
    [SerializeField] GameObject destroyedParticle;
    [SerializeField] AudioClip hitSound;

    [SerializeField] protected float maxHp;
    [SerializeField] protected float hp;
    [HideInInspector] public bool dead;

    [SerializeField] protected float movementSpeed;
    [SerializeField] protected float attackSpeed;
    [SerializeField] protected float jumpPower;

    protected int knockedBack;
    protected bool isAttacking;
    protected bool isGround;
    protected bool isWallLeft;
    protected bool isWallRight;
    protected bool isMoving;

    protected Vector2 lastVelocity;
    int switchLayer;

    protected virtual void Awake(){
        mySR=GetComponent<SpriteRenderer>();
        myRigid=GetComponent<Rigidbody2D>();
        animator=GetComponent<Animator>();
        myCol = GetComponent<Collider2D>();
    }

    protected virtual void Start(){
        dead=false;

        knockedBack=0;
        isAttacking=false;
        isGround=false;
        isWallLeft=false;
        isWallRight=false;
        isMoving=false;
    }

    protected virtual void Update(){
        CheckGround();
        CheckWalls();
        Animation();
    }

    protected virtual void FixedUpdate(){
        lastVelocity = myRigid.linearVelocity;
    }

    //데미지 함수
    public void Damage(float amount, bool knock){
        hp-=amount;
        StartCoroutine(KnockedBack(knock));
        AudioManager.instance.PlaySFX(hitSound);

        if(hp<=0) Die();
    }

    IEnumerator KnockedBack(bool knock){
        if(knock) knockedBack++;
        mySR.color=new Color(242/255f,132/255f,132/255f);
        
        yield return new WaitForSeconds(0.1f);
        mySR.color=new Color(1,1,1);

        yield return new WaitForSeconds(0.2f);
        if(knock) knockedBack--;
    }

    //사망 함수
    protected void Die(){
        if(dead) return;

        dead=true;
        StartCoroutine(Dying());
    }

    protected virtual IEnumerator Dying(){
        if(destroyedParticle!=null) Instantiate(destroyedParticle,transform.position,Quaternion.identity);
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }

    //애니메이션 함수
    protected virtual void Animation(){
        if(animator==null) return;
        
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        animator.speed = 1;

        bool isRunning = isGround && isMoving;
        animator.SetBool("IsRunning", isRunning);
        // animator.SetBool("IsGround", isGround);
    }

    //엔티티 충돌
    public IEnumerator SwitchLayer(){
        switchLayer++;
        gameObject.layer = LayerMask.NameToLayer("Object");
        yield return new WaitForSeconds(0.5f);

        if(dead) yield break;
        switchLayer--;
        if(switchLayer==0) gameObject.layer = LayerMask.NameToLayer("Vector");
    }

    //벽 확인
    protected float rayLength;
    [Space(10f)]
    public LayerMask groundMask;

    void CheckWalls(){
        float halfHeight = myCol.bounds.extents.y;
        float halfWidth = myCol.bounds.extents.x;

        float step = 0.2f;
        rayLength = 0.1f;

        isWallLeft = false;
        isWallRight = false;

        for(float y = -halfHeight; y <= halfHeight; y += step){
            Vector2 pos = (Vector2)myCol.bounds.center + new Vector2(0f, y);

            Vector2 leftOrigin = pos + Vector2.left * halfWidth;
            Vector2 rightOrigin = pos + Vector2.right * halfWidth;

            RaycastHit2D leftHit = Physics2D.Raycast(leftOrigin, Vector2.left, rayLength, groundMask);
            RaycastHit2D rightHit = Physics2D.Raycast(rightOrigin, Vector2.right, rayLength, groundMask);

            Debug.DrawRay(leftOrigin, Vector2.left * rayLength, leftHit.collider ? Color.green : Color.red, 0.1f);
            Debug.DrawRay(rightOrigin, Vector2.right * rayLength, rightHit.collider ? Color.green : Color.red, 0.1f);

            if(leftHit.collider) isWallLeft = true;
            if(rightHit.collider) isWallRight = true;

            if(isWallLeft && isWallRight) break;
        }
    }

    //바닥 확인
    void CheckGround(){
        float halfWidth = myCol.bounds.extents.x * 0.9f;
        float step = 0.2f;
        float rayLength = 0.3f;

        int groundMask = LayerMask.GetMask("Floor", "Object");

        isGround = false;

        for(float x = -halfWidth; x <= halfWidth; x += step){
            Vector2 origin = new Vector2(myCol.bounds.center.x + x, myCol.bounds.min.y);

            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, rayLength, groundMask);

            Debug.DrawRay(origin, Vector2.down * rayLength, hit ? Color.green : Color.red);

            if(hit){
                isGround = true;
                break;
            }
        }
    }
}
