using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Obstacle : AllAttack
{
    [SerializeField] GameObject selfDestruct;

    public bool canReflect=false;

    protected override void Awake(){
        base.Awake();
    }

    protected override void Start(){
        base.Start();
    }

    protected override void FixedUpdate(){
        base.FixedUpdate();
    }

    protected override IEnumerator Dying(){
        yield return StartCoroutine(base.Dying());

        if(selfDestruct!=null)Instantiate(selfDestruct,transform.position,Quaternion.identity);
    }
}
