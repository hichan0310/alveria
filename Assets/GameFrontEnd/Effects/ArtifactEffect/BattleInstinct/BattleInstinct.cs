using GameBackend;
using GameBackend.Events;
using GameBackend.Status;

namespace GameFrontEnd.Effects.ArtifactEffect.BattleInstinct
{
    public class BattleInstinct:Artifact
    {
        private float bufftimer = 0;
        public override bool isBuff => true;
        public override bool isListener => true;

        public override void eventActive<T>(T eventArgs)
        {
            if (eventArgs is EntityDieEvent e)
            {
                if (e.attacker == this.player)
                {
                    bufftimer = 5;
                }
            }
        }

        public override void update(float deltaTime, Entity target)
        {
            base.update(deltaTime, target);
            bufftimer -= deltaTime;
            if(bufftimer < 0) bufftimer = 0;
        }


        public override void buffStatus(PlayerStatus status)
        {
            if(bufftimer > 0)
                status.increaseAtk += 30;
        }
        
        public override void registrarTarget(Entity target, object args=null)
        {
            base.registrarTarget(target);
            player.addBuff(this);
        }
    }
}