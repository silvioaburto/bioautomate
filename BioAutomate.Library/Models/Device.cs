using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Library.Models
{
    internal class Device : IDevice
    {
        public string Name { get; set; }
        public string GivenName { get; set; }
        public string Description { get; set; }

        public DeviceType Type { get; set; }

        public StateType State { get; set; }

        public bool Connect()
        {
            throw new NotImplementedException();
        }

        public bool Disconnect()
        {
            throw new NotImplementedException();
        }


        public enum StateType
        {
            Busy,
            Idle,
            Ready,
            Error,
            Simulation
        }

        public enum DeviceType
        {
            Unknown,
            RobotArm,
            LiquidHandler,
            PlateWasher,
            Seal,
            Peel,
            Conveyor,
            Storage,
            Nest,
            Hotel,
            Shaker,
            Stacker,
            ColonyPicking,
            Scan,
            ImageProcessing,
            Heater
        }


    }
}
