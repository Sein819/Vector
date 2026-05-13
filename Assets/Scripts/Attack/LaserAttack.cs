using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LaserAttack : MonoBehaviour
{
    [SerializeField] float delayTime;
    [SerializeField] float destroyTime;
    [SerializeField] float damage;
    [SerializeField] float maxDistance;
    [SerializeField] int maxReflection;
    [SerializeField] LayerMask ignoreLayer;

    Transform start;
    [HideInInspector] public Vector3 target;
    Vector2 pivot;

    LineRenderer line;
    bool hasReflected = false;

    void Awake(){
        line = GetComponent<LineRenderer>();
        Destroy(gameObject, delayTime+destroyTime);
    }

    public void Init(Vector2 pivot,Transform trans, bool flip, Vector3 target){
        start=trans;
        this.target = target;
        StartCoroutine(ShootCoroutine(flip));
        this.pivot=pivot;
    }

    IEnumerator ShootCoroutine(bool flip){
        yield return new WaitForSeconds(delayTime);
        Shoot(flip);
    }

    void Shoot(bool flip){
        Vector2 direction = target == null ? (flip ? Vector2.left : Vector2.right) : ((Vector2)(target - transform.position)).normalized;
        if(!start) return;
        Vector2 position = (Vector2)start.position + direction * 0.1f+pivot;

        line.positionCount = 1;
        line.SetPosition(0, position);

        for (int i = 0; i < maxReflection; i++){
            RaycastHit2D[] hits = Physics2D.RaycastAll(position, direction, maxDistance);

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            RaycastHit2D validHit = new RaycastHit2D();
            bool found = false;

            foreach (var h in hits)
            {
                if (h.collider == null) continue;

                if (h.collider.isTrigger) continue;

                if (((1 << h.collider.gameObject.layer) & ignoreLayer) != 0) continue;

                Monster monster = h.collider.GetComponent<Monster>();
                if (!hasReflected && monster != null) continue;

                validHit = h;
                found = true;

                if (monster != null) monster.Damage(damage,false);

                break;
            }

            if (found)
            {
                line.positionCount++;
                line.SetPosition(line.positionCount - 1, validHit.point);

                Obstacle obs = validHit.collider.GetComponent<Obstacle>();
                Player player = validHit.collider.GetComponent<Player>();

                if (player != null) player.Damage(damage,false);
                if (obs != null) obs.Damage(damage);

                if (obs != null && obs.canReflect){
                    hasReflected = true;
                    direction = Vector2.Reflect(direction, validHit.normal);
                    position = validHit.point + direction * 0.05f;
                }
                else break;
            }
            else
            {
                line.positionCount++;
                line.SetPosition(line.positionCount - 1, position + direction * maxDistance);
                break;
            }
        }
    }
}