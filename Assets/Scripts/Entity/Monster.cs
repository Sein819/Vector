using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Monster : Entity
{
    [SerializeField] int monsterType=0; //0=근거리 1=원거리 2=비행근거리 3=비행원거리 4=자폭 5=청공섬 보스 6=난사 7=고철무덤 보스 8=레이저 9=거울호수 보스
    [SerializeField] GameObject shortAttack;
    [SerializeField] GameObject longAttack;
    [SerializeField] GameObject[] bossObstacles;
    [HideInInspector] public SpawnMonsters spawner;
    [SerializeField] AudioClip[] audioClip;
    [SerializeField] AudioClip deathAudio;
    [SerializeField] GameObject stageClear;
    [SerializeField] GameObject bossCanvas;
    Slider bossHpSlider;
    GameObject bossCanvasInstantiated;

    float enemyFindingRange;
    GameObject closestEnemy;
    [SerializeField] float attackRange; //공격 범위
    bool enemyInRange; //공격 범위에 있는가?
    float lastJump;
    bool isFlying;

    protected override void Awake(){
        base.Awake();

        if (gameObject.layer == LayerMask.NameToLayer("Boss")) {
            bossCanvasInstantiated = Instantiate(bossCanvas);

            Text nameText = null;

            Slider[] sliders = bossCanvasInstantiated.GetComponentsInChildren<Slider>(true);
            foreach (var s in sliders){
                if (s.name == "HpSlider") bossHpSlider = s;
            }

            Text[] texts = bossCanvasInstantiated.GetComponentsInChildren<Text>(true);
            foreach (var t in texts){
                if (t.name == "Name") nameText = t;
            }
            if(monsterType==5) nameText.text="바람의 정령";
            else if(monsterType==7) nameText.text="버려진 기계의 복수";
            else if(monsterType==9) nameText.text="분노한 호수의 수호자";
        }
    }

    protected override void Start(){
        base.Start();

        enemyFindingRange=150;
        enemyInRange=false;
        lastJump=0;
    }

    protected override void Update(){
        base.Update();

        if(bossHpSlider!=null) bossHpSlider.value = hp / maxHp;

        if(dead) return;

        if((monsterType==0||monsterType==1||monsterType==4||monsterType==6||monsterType==7) &&(0.5f > UnityEngine.Random.Range(0f, 100f)||isWallLeft||isWallRight)&&isGround&&Time.time>lastJump+0.3f){ //점프 실행
            Jump();
            lastJump=Time.time;
        }

        CheckEnemyInRange();
        if(enemyInRange&&!isAttacking) StartCoroutine(Attack());
    }

    protected override void FixedUpdate(){
        base.FixedUpdate();
        
        if(dead) return;
        
        FindClosestEnemy();
        Move();

        if(monsterType==2||monsterType==3||monsterType==5||monsterType==9||monsterType==8) Fly();
    }

    //플레이어 찾기 함수
    void FindClosestEnemy(){
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, enemyFindingRange);
        float minDistance = Mathf.Infinity;
        GameObject nearest = null;

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.CompareTag("Player")){
                if (hit.GetComponent<Entity>().dead) continue;

                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < minDistance){
                    minDistance = dist;
                    nearest = hit.gameObject;
                }
            }
        }

        closestEnemy = nearest;
    }

    //이동 함수
    int randomMove;
    Coroutine randomMoveRoutine;
    bool isRoutineRunning;

    void Move(){
        if (knockedBack!=0) return;

        Vector2 dir;

        if (closestEnemy != null && attackRange/3 > Vector2.Distance(transform.position, closestEnemy.transform.position)){
            dir = (closestEnemy.transform.position - transform.position).normalized;
            if (dir.x != 0) mySR.flipX = dir.x < 0;

            isMoving = false;
            return;
        }

        if (closestEnemy == null){
            if(!isRoutineRunning) {
                randomMove = UnityEngine.Random.Range(-1, 2);
                randomMoveRoutine = StartCoroutine(UntargetMove());
            }
            dir = new Vector2(randomMove,0);
        }
        else{
            if(isRoutineRunning){
                StopCoroutine(randomMoveRoutine);
                isRoutineRunning=false;
            }
            dir = (closestEnemy.transform.position - transform.position).normalized;
        }

        float move = dir.x;

        if ((isWallLeft && move < 0) || (isWallRight && move > 0)){
            move = 0;
        }

        float current = myRigid.linearVelocity.x;
        float accel = isGround ? 50f : 20f;

        if(Mathf.Abs(move) > 0.01f){

            if(Mathf.Sign(current) == Mathf.Sign(move)){
                if(Mathf.Abs(current) < movementSpeed){
                    myRigid.AddForce(Vector2.right * move * accel);
                }
            }
            else{
                myRigid.AddForce(Vector2.right * move * accel);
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

    IEnumerator UntargetMove(){
        isRoutineRunning=true;
        yield return new WaitForSeconds(UnityEngine.Random.Range(0.5f, 2f));
        isRoutineRunning=false;
    }

    //공격 범위 안에 적이 있는지 확인 함수
    void CheckEnemyInRange(){
        if (closestEnemy == null){
            enemyInRange = false;
            return;
        }

        float dist = Vector2.Distance(transform.position, closestEnemy.transform.position);
        enemyInRange = dist <= attackRange;
    }

    //점프 함수
    protected void Jump(){
        if (closestEnemy != null && 2 > Vector2.Distance(transform.position, closestEnemy.transform.position)){
            return;
        }

        myRigid.linearVelocity = new Vector2(myRigid.linearVelocity.x, 0);
        myRigid.AddForce(Vector2.up*jumpPower*20, ForceMode2D.Impulse);
        
        AudioManager.instance.PlaySFX(audioClip[0]);
    }

    //비행 함수
    int randomFly;
    Coroutine randomFlyRoutine;
    bool isFlyRoutineRunning;

    void Fly(){
        Vector2 dir;

        if (closestEnemy != null && 2 > Vector2.Distance(transform.position, closestEnemy.transform.position)){
            dir = (closestEnemy.transform.position - transform.position).normalized;
            isFlying = false;
            return;
        }

        if (closestEnemy == null){
            if(!isFlyRoutineRunning) {
                randomFly = UnityEngine.Random.Range(0, 3);
                randomFlyRoutine = StartCoroutine(UntargetFly());
            }

            dir = new Vector2(0,randomMove);
        }
        else{
            if(isFlyRoutineRunning){
                StopCoroutine(randomFlyRoutine);
                isFlyRoutineRunning=false;
            }
            dir = (closestEnemy.transform.position - transform.position).normalized;
        }

        float move = dir.y;

        if ((isWallLeft && move < 0) || (isWallRight && move > 0)){
            move = 0;
        }

        float current = myRigid.linearVelocity.y;
        float accel = isGround ? 50f : 20f;

        if(Mathf.Abs(move) > 0.01f){

            if(Mathf.Sign(current) == Mathf.Sign(move)){
                if(Mathf.Abs(current) < movementSpeed){
                    myRigid.AddForce(Vector2.up * move * accel);
                }
            }
            else{
                myRigid.AddForce(Vector2.up * move * accel);
            }
        }
        isFlying=true;
    }

    IEnumerator UntargetFly(){
        isFlyRoutineRunning=true;
        if(randomFly==0) yield return new WaitForSeconds(0.25f);
        else yield return new WaitForSeconds(0.001f);
        isFlyRoutineRunning=false;
    }

    //공격 함수
    IEnumerator Attack(){
        isAttacking=true;

        if(monsterType!=7) {
            if(animator!=null) animator.SetTrigger("Attack");
            yield return new WaitForSeconds(0.35f*attackSpeed);
        }
    

        if(monsterType==0||monsterType==2) {
            Instantiate(shortAttack,transform.position+new Vector3(mySR.flipX?-1:1,0,0),Quaternion.identity);

            AudioManager.instance.PlaySFX(audioClip[1]);
        }
        else if(monsterType==1||monsterType==3) {
            LongAttack pre = Instantiate(longAttack,transform.position+new Vector3(mySR.flipX?-1:1,0,0),Quaternion.identity).GetComponent<LongAttack>();
            if(closestEnemy!=null) pre.Init(mySR.flipX,closestEnemy.transform);

            AudioManager.instance.PlaySFX(audioClip[2]);
        }
        else if(monsterType==4){
            Die();
        }
        else if(monsterType==5){
            switch(Random.Range(0,4)){
                case 0:case 1: for(int i=0;i<5;i++) {
                    AudioManager.instance.PlaySFX(audioClip[2]);
                    LongAttack pre = Instantiate(longAttack,transform.position+new Vector3(mySR.flipX?-1:1,0,0),Quaternion.identity).GetComponent<LongAttack>();
                    if(closestEnemy!=null) pre.Init(mySR.flipX,closestEnemy.transform);
                    yield return new WaitForSeconds(0.15f*attackSpeed);
                }
                break;

                case 2: for(int i=0;i<2;i++) {
                    AudioManager.instance.PlaySFX(audioClip[3]);
                    Rigidbody2D obj=Instantiate(bossObstacles[0],transform.position+new Vector3(mySR.flipX?-5:5,0,0),Quaternion.identity).GetComponent<Rigidbody2D>();
                    if(closestEnemy!=null) obj.AddForce((closestEnemy.transform.position - transform.position).normalized * 45, ForceMode2D.Impulse);
                    yield return new WaitForSeconds(0.2f*attackSpeed);
                }
                break;

                case 3: for(int i=0;i<3;i++) {
                    AudioManager.instance.PlaySFX(audioClip[3]);
                    Rigidbody2D obj=Instantiate(bossObstacles[1],transform.position+new Vector3(mySR.flipX?-5:5,0,0),Quaternion.identity).GetComponent<Rigidbody2D>();
                    if(closestEnemy!=null) obj.AddForce((closestEnemy.transform.position - transform.position).normalized * 45, ForceMode2D.Impulse);
                    yield return new WaitForSeconds(0.2f*attackSpeed);
                }
                break;
            }
        }
        else if(monsterType==6) {
            for(int i=0;i<5;i++) {
                LongAttack pre = Instantiate(longAttack,transform.position+new Vector3(mySR.flipX?-1:1,0,0),Quaternion.identity).GetComponent<LongAttack>();
                if(closestEnemy!=null) pre.Init(mySR.flipX,closestEnemy.transform);
                AudioManager.instance.PlaySFX(audioClip[2]);

                yield return new WaitForSeconds(0.1f);
            }
        }
        else if(monsterType==7){
            switch(Random.Range(0,4)){
                case 0: 
                animator.SetTrigger("Attack");
                AudioManager.instance.PlaySFX(audioClip[1]);

                yield return new WaitForSeconds(0.3f);
                Instantiate(shortAttack,transform.position+new Vector3(mySR.flipX?-5:5,0,0),Quaternion.identity);
                break;

                case 1:
                AudioManager.instance.PlaySFX(audioClip[2]);

                yield return new WaitForSeconds(0.35f);
                LongAttack pre = Instantiate(longAttack,transform.position+new Vector3(mySR.flipX?-1:1,0,0),Quaternion.identity).GetComponent<LongAttack>();
                if(closestEnemy!=null) pre.Init(mySR.flipX,closestEnemy.transform);
                break;

                case 2: for(int i=0;i<3;i++) {
                    Instantiate(bossObstacles[i],transform.position+new Vector3(mySR.flipX?-5:5,0,0),Quaternion.identity);
                    yield return new WaitForSeconds(0.5f);
                }

                break;

                case 3: for(int i=0;i<3;i++) {
                    AudioManager.instance.PlaySFX(audioClip[3]);
                    Rigidbody2D obj=Instantiate(bossObstacles[3],transform.position+new Vector3(mySR.flipX?-7:7,0,0),Quaternion.identity).GetComponent<Rigidbody2D>();
                    if(closestEnemy!=null) obj.AddForce((closestEnemy.transform.position - transform.position).normalized * 25, ForceMode2D.Impulse);
                    yield return new WaitForSeconds(0.3f);
                }
                break;
            }
        }
        else if(monsterType==8) {
            for(int i=0;i<12;i++){
                if(closestEnemy==null) break;
                Vector3 pos = closestEnemy.transform.position;
                LaserAttack pre = Instantiate(longAttack,transform.position,Quaternion.identity).GetComponent<LaserAttack>();
                pre.Init(new Vector2(0,0),transform,mySR.flipX,pos);

                AudioManager.instance.PlaySFX(audioClip[4]);
                yield return new WaitForSeconds(0.05f);
            }
        }
        else if(monsterType==9){
            LaserAttack pre;
            Vector3 pos;
            switch(Random.Range(0,8)){
                case 0: case 1: case 2:case 3:
                animator.SetTrigger("Attack");
                for(int i=0;i<20;i++){
                    if(closestEnemy==null) break;
                    pos = closestEnemy.transform.position;
                    pre = Instantiate(longAttack,transform.position,Quaternion.identity).GetComponent<LaserAttack>();
                    pre.Init(new Vector2(0,3),transform,mySR.flipX,pos);
                    pre = Instantiate(longAttack,transform.position,Quaternion.identity).GetComponent<LaserAttack>();
                    pre.Init(new Vector2(0,-3),transform,mySR.flipX,pos);
                    pre = Instantiate(longAttack,transform.position,Quaternion.identity).GetComponent<LaserAttack>();
                    pre.Init(new Vector2(3,0),transform,mySR.flipX,pos);
                    pre = Instantiate(longAttack,transform.position,Quaternion.identity).GetComponent<LaserAttack>();
                    pre.Init(new Vector2(-3,0),transform,mySR.flipX,pos);

                    AudioManager.instance.PlaySFX(audioClip[4]);
                    yield return new WaitForSeconds(0.05f);
                }
                break;

                case 4: case 5: case 6:
                Rigidbody2D obj;
                obj=Instantiate(bossObstacles[0],transform.position+new Vector3(mySR.flipX?-5:5,0,0),Quaternion.identity).GetComponent<Rigidbody2D>();
                if(closestEnemy!=null) obj.AddForce((closestEnemy.transform.position - transform.position).normalized * 40, ForceMode2D.Impulse);

                AudioManager.instance.PlaySFX(audioClip[3]);
                yield return new WaitForSeconds(0.3f);

                obj=Instantiate(bossObstacles[1],transform.position+new Vector3(mySR.flipX?-5:5,0,0),Quaternion.identity).GetComponent<Rigidbody2D>();
                if(closestEnemy!=null) obj.AddForce((closestEnemy.transform.position - transform.position).normalized * 40, ForceMode2D.Impulse);

                AudioManager.instance.PlaySFX(audioClip[3]);
                yield return new WaitForSeconds(0.3f);
                break;

                case 7:
                for(int i=0;i<100;i++){
                    if(closestEnemy==null) break;
                    pos = closestEnemy.transform.position;
                    pre = Instantiate(bossObstacles[2],transform.position,Quaternion.identity).GetComponent<LaserAttack>();
                    pre.Init(new Vector2(0,0),transform,mySR.flipX,pos);

                    AudioManager.instance.PlaySFX(audioClip[4]);
                    yield return new WaitForSeconds(0.05f);
                }
                break;
            }
        }

        yield return new WaitForSeconds(2*attackSpeed);
        isAttacking=false;
    }

    //사망함수
    protected override IEnumerator Dying(){
        if(deathAudio!=null)AudioManager.instance.PlaySFX(deathAudio);
        if(spawner!=null)spawner.enemyAmount--;
        if(bossCanvasInstantiated!=null)Destroy(bossCanvasInstantiated);
        
        if(monsterType==4) Instantiate(shortAttack,transform.position,Quaternion.identity);
        else if(monsterType==9) Instantiate(stageClear,transform.position,Quaternion.identity);
    
        yield return StartCoroutine(base.Dying());
    }

    //충돌
    void OnCollisionEnter2D(Collision2D collision){
        if(dead||gameObject.layer == LayerMask.NameToLayer("Vector")) return;

        Entity entity = collision.gameObject.GetComponent<Entity>();
        if(entity==null) return;
        if(lastVelocity.magnitude<7) return;

        float damage = lastVelocity.magnitude/5f;

        damage=Mathf.Clamp(damage,0,hp);
        entity.Damage(damage,true);
        Damage(damage,true);
        // Debug.Log(damage);
    }
}
