using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyParticle : MonoBehaviour
{
    [SerializeField] float destroyTime;

    void Start(){
        Destroy(gameObject,destroyTime);
    }

    void Update(){
        
    }
}
