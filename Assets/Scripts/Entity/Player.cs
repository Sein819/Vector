using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : Entity
{
    PlayerInput input;
    [SerializeField] Slider hpSlider;
    [SerializeField] AudioClip[] audioClip;
    Animator armAnim;
    SpriteRenderer armSR;

    float timer;
    float skillCD;
    float lastSkillUse;

    float wallJumpCD;
    float lastWallJumpUse;

    protected override void Awake(){
        base.Awake();
        input = GetComponent<PlayerInput>();

        Transform arm=transform.Find("Arm");
        armAnim = arm.GetComponent<Animator>();
        armSR = arm.GetComponent<SpriteRenderer>();
    }

    protected override void Start(){
        base.Start();

        timer=0;
        skillCD=0.5f;
        lastSkillUse=-5;
        wallJumpCD=0.2f;
        lastWallJumpUse=-5;

        if(SceneManager.GetActiveScene().buildIndex==2) myRigid.AddForce(new Vector2(0,-30), ForceMode2D.Impulse);
    }

    protected override void Update(){
        base.Update();

        timer+=Time.deltaTime;

        hpSlider.value = hp / maxHp;

        armSR.flipX = mySR.flipX;
    
        if(dead) return;

        if (input.inputJump){ //점프 입력 시
            if (isGround){
                Jump();
            }
            else if((isWallLeft||isWallRight)&&timer>=lastWallJumpUse+wallJumpCD){
                WallJump();
                lastWallJumpUse=timer;
            }
        }

        if (input.inputSkill && timer >= lastSkillUse + skillCD){ //스킬 입력 시
            Skill();
            lastSkillUse = timer;
        }
    }

    protected override void FixedUpdate(){
        base.FixedUpdate();
        if(dead) return;
        Move();
    }

    //이동 함수
    void Move(){
        if (knockedBack!=0) return;

        float move = input.inputMove;

        if ((isWallLeft && move < 0) || (isWallRight && move > 0)){
            move = 0;
        }

        float current = myRigid.linearVelocity.x;

        if(Mathf.Abs(move) > 0.01f){
            if(Mathf.Sign(current) == Mathf.Sign(move)){
                if(Mathf.Abs(current) < movementSpeed){
                    myRigid.AddForce(Vector2.right * move * 30);
                }
            }
            else{
                myRigid.AddForce(Vector2.right * move * 30);
            }
        }

        if (move != 0){
            mySR.flipX = move < 0;
            isMoving = true;
        }
        else{
            isMoving = false;
        }
    }

    //점프 함수
    void Jump(){
        myRigid.linearVelocity = new Vector2(myRigid.linearVelocity.x, 0);
        myRigid.AddForce(Vector2.up*jumpPower*20, ForceMode2D.Impulse);

        AudioManager.instance.PlaySFX(audioClip[0]);
        animator.SetTrigger("Jump");
    }

    //벽 점프 함수
    void WallJump(){
        float vel = isWallLeft ? 10 : -10;
        myRigid.linearVelocity = new Vector2(myRigid.linearVelocity.x, 0);
        myRigid.AddForce(new Vector2(vel, jumpPower * 17), ForceMode2D.Impulse);

        AudioManager.instance.PlaySFX(audioClip[0]);
        animator.SetTrigger("Jump");
    }

    //스킬 함수
    void Skill(){
        armAnim.SetTrigger("Attack");
        GameManager.instance.ActiveVector();
    }

    //사망 함수
    protected override IEnumerator Dying(){
        yield return new WaitForSeconds(1f);
        GameManager.instance.NextStage(-1);
    }

    //충돌
    void OnCollisionEnter2D(Collision2D collision){
        if(dead||gameObject.layer == LayerMask.NameToLayer("Vector")) return;

        Entity entity = collision.gameObject.GetComponent<Entity>();
        if(entity==null) return;
        if(lastVelocity.magnitude<7) return;

        float damage = lastVelocity.magnitude/5f;

        damage=Mathf.Clamp(Mathf.Clamp(damage,0,hp),0,30);
        entity.Damage(damage,true);
        Damage(damage,true);
        // Debug.Log(damage);
    }

    protected override void Animation(){
        if(animator==null) return;
        
        base.Animation();

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        bool isRunning = isGround && isMoving;
        armAnim.SetBool("IsRunning", isRunning);
        // animator.SetBool("IsGround", isGround);
    }
}