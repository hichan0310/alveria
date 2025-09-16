using GameBackend;
using GameBackend.Events;
using GameBackend.Status;

namespace GameFrontEnd.Effects.ArtifactEffect.EndlessThirst
{
    public class EndlessThirst:Artifact
    {
        public override bool isBuff => true;
        public override bool isListener => true;

        public int stack = 0;
        
        public override void eventActive<T>(T eventArgs)
        {
            if (eventArgs is DmgTakeEvent)
            {
                stack++;
                if(stack > 10) stack = 10;
            }
        }

        public override void buffStatus(PlayerStatus status)
        {
            status.dmgUp[(int)AtkTags.All] += stack * 5;
        }
    }
}