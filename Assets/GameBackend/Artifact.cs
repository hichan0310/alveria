using System;
using System.Collections.Generic;
using GameBackend.Objects;
using GameBackend.Status;
using GameFrontEnd.Effects;
using GameFrontEnd.Objects;
using UnityEngine;

namespace GameBackend
{
    public abstract class Artifact : MonoBehaviour, IEntityEventListener, IBuffStatus
    { 
        public virtual int grade => 1;
        public new string name { get; set; }
        public string description { get; set; }
        public PlayerObjectMagic player { get; set; }
        private List<Collider2D> colliders = new List<Collider2D>();
        
        public abstract bool isBuff { get; }
        public abstract bool isListener { get; }


        public abstract void eventActive<T>(T eventArgs) where T : EventArgs;

        public virtual void registrarTarget(Entity target, object args=null)
        {
            if (target is PlayerObjectMagic player)
            {
                this.player = player;
                if(this.isListener)player.addListener(this);
                if(this.isBuff)player.addBuff(this);
            }
        }

        public void removeSelf()
        { 
            if(this.isListener)player.removeListener(this);
            if(this.isBuff)player.removeBuff(this);
        }

        public virtual void update(float deltaTime, Entity target)
        {
            
        }

        private void Update()
        {
            if (stayingPlayer && Input.GetKeyDown(InputHandler.Interaction) && HasPolygonCollider(colliders))
            {
                stayingPlayer.addArtifact(this);
                Destroy(gameObject);
                Debug.Log(this.name);
            }
        }
        
        private PlayerObjectMagic stayingPlayer;

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!colliders.Contains(other))
            {
                colliders.Add(other);
            }
            stayingPlayer = other.GetComponent<PlayerObjectMagic>();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            colliders.Remove(other);
        }

        private bool HasPolygonCollider(List<Collider2D> colliders)
        {
            foreach (var collider in colliders)
            {
                if (collider is PolygonCollider2D && collider.GetComponent<PlayerObjectMagic>() != null)
                {
                    return true; 
                }
            }
            return false; 
        }

        public abstract void buffStatus(PlayerStatus status);
    }
}