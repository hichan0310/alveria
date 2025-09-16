//
//
//NOTES:
//
//This script is used for DEMONSTRATION porpuses of the Projectiles. I recommend everyone to create their own code for their own projects.
//THIS IS JUST A BASIC EXAMPLE PUT TOGETHER TO DEMONSTRATE VFX ASSETS.
//
//


#pragma warning disable 0168 // variable declared but not used.
#pragma warning disable 0219 // variable assigned but not used.
#pragma warning disable 0414 // private field assigned but not used.

using System.Collections;
using System.Collections.Generic;
using GameBackend.Events;
using GameFrontEnd;
using UnityEngine;

public class ProjectileMove : MonoBehaviour
{
    public GameObject hitPrefab;
    public List<GameObject> trails;
    public DmgGiveEvent dmgGiveEvent{get;set;}

    private Vector3 offset;
    private bool collided;
    public GameObject targetEnemy{get;set;}

    public float hitDuration;

    public void finish()
    {
        if(collided) return;
        collided = true;
        if (hitPrefab)
        {
            var hitVFX = Instantiate(hitPrefab);
            hitVFX.transform.position = this.transform.position;
            var tmp = hitVFX.GetComponent<OnlyOneHitEntity>();
            if (tmp != null)
            {
                tmp.dmgGiveEvent = dmgGiveEvent;
            }
            Destroy(hitVFX, hitDuration);
        }

        StartCoroutine(DestroyParticle(0f));
    }

    void OnCollisionEnter2D(Collision2D co)
    {
        if(targetEnemy==co.gameObject) return;
        if (!collided)
        {
            collided = true;

            if (trails.Count > 0)
            {
                for (int i = 0; i < trails.Count; i++)
                {
                    trails[i].transform.parent = null;
                    var ps = trails[i].GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        ps.Stop();
                        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
                    }
                }
            }

            ContactPoint2D contact = co.contacts[0];
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, contact.normal);
            Vector3 pos = contact.point;
        
            if (hitPrefab)
            {
                var hitVFX = Instantiate(hitPrefab) as GameObject;
                hitVFX.transform.position = this.transform.position;
                var tmp = hitVFX.GetComponent<OnlyOneHitEntity>();
                if (tmp != null)
                {
                    tmp.dmgGiveEvent = dmgGiveEvent;
                }
                Destroy(hitVFX, hitDuration); 
            }

            StartCoroutine(DestroyParticle(0f));
        }
    }

    public IEnumerator DestroyParticle(float waitTime)
    {
        if (transform.childCount > 0 && waitTime != 0)
        {
            List<Transform> tList = new List<Transform>();

            foreach (Transform t in transform.GetChild(0).transform)
            {
                tList.Add(t);
            }

            while (transform.GetChild(0).localScale.x > 0)
            {
                yield return new WaitForSeconds(0.01f);
                transform.GetChild(0).localScale -= new Vector3(0.1f, 0.1f, 0.1f);
                for (int i = 0; i < tList.Count; i++)
                {
                    tList[i].localScale -= new Vector3(0.1f, 0.1f, 0.1f);
                }
            }
        }

        yield return new WaitForSeconds(waitTime);
        Destroy(gameObject);
    }
}