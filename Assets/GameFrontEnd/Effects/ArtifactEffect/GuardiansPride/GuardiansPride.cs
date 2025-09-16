using GameBackend;
using GameBackend.Status;

namespace GameFrontEnd.Effects.ArtifactEffect.GuardiansPride
{
    public class GuardiansPride:Artifact
    {
        public override bool isBuff => true;
        public override bool isListener=>false;

        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void buffStatus(PlayerStatus status)
        {
            status.increaseAtk += 15;
            status.increaseHp += 15;
        }
    }
}