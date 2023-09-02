using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Library.Models
{
    public class DeviceStateManager 
    {

        DeviceBaseState _currentState;
        public DeviceConnectedState ConnectedState = new DeviceConnectedState();
        public DeviceNotConnectedState NotConnectedState = new DeviceNotConnectedState();
        public DeviceErroredState ErroredState = new DeviceErroredState();
        public DeviceRunningState RunningState = new DeviceRunningState();
        public DeviceIdleState IdleState = new DeviceIdleState();
        public DeviceReadyState ReadyState = new DeviceReadyState();
        public DeviceSimulatedState SimulatedState = new DeviceSimulatedState();


        void Start()
        {
            //The starting state of a device (before establishing connection)
            _currentState = NotConnectedState;

            _currentState.EnterState(this);
        }

        void Update() {
            _currentState.UpdateState(this);
        }

        public void SetState(DeviceBaseState state)
        {
            _currentState = state;
            state.EnterState(this);
        }
    }
}
