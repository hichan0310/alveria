using GameBackend;
using GameBackend.Status;

namespace GameFrontEnd.Effects.ArtifactEffect.BloodContract
{
    public class BloodContract:Artifact
    {
        public override bool isBuff => true;
        public override bool isListener => false;
        public override void eventActive<T>(T eventArgs)
        {
            
        }

        public override void buffStatus(PlayerStatus status)
        {
            status.dmgAdd[(int)AtkTags.All] += (float)status.nowHp / 1000;
        }
    }
}