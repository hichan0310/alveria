using GameBackend;
using GameBackend.Status;

namespace GameFrontEnd.Effects.ArtifactEffect.BacksAgainsttheWall
{
    public class BacksAgainsttheWall:Artifact
    {
        public override bool isBuff => true;
        public override bool isListener => false;

        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void buffStatus(PlayerStatus status)
        {
            if(status.nowHp*10<status.maxHp*3) status.increaseAtk += 25;
        }
    }
}