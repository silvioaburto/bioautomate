

namespace BioAutomate.Library.Models
{
    public abstract class DeviceBaseState
    {
        public abstract void EnterState(DeviceStateManager device);
        public abstract void UpdateState(DeviceStateManager device);


    }
}
