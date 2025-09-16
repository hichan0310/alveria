using GameBackend;
using GameBackend.Events;
using GameBackend.Status;

namespace GameFrontEnd.Effects.ArtifactEffect.AwakeninginCrisis
{
    public class AwakeninginCrisis:Artifact
    {
        public override bool isBuff => true;
        public override bool isListener => true;
        private bool buff;
        public override void eventActive<T>(T eventArgs)
        {
            if (eventArgs is JustDodgeEvent)
            {
                buff=true;
            }

            if (eventArgs is DmgGiveEvent)
            {
                buff = false;
            }
        }

        public override void buffStatus(PlayerStatus status)
        {
            if (buff) status.crit += 100;
        }
    }
}