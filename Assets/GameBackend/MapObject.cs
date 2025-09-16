using GameBackend.Events;
using GameBackend.Status;

namespace GameBackend
{
    public class MapObject:Entity
    {
        protected override Status.Status defOfStatus => new ObjectStatus();
    }
}