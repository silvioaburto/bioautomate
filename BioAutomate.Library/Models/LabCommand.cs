using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Library.Models
{
    public class LabCommand : ILabCommand
    {

        public string Name { get; set; }
        private Device _device;   
        private bool IsDeviceCommand
        {
            get
            {
                return _device != null;
            }
        }
        internal Device Device { get => _device; set => _device = value; }

        private Action _commandAction;
        public string Error { get; set; } =  "";
        public string Description { get; set; }
        public bool IsDisabled { get; set; } = false;

        public int Execute()
        {
            if (IsDisabled) return 1;

            int success = 0;
            try
            {
                if(_commandAction != null)
                {
                    _commandAction();
                    success = 1;
                }
                else
                {
                    Error = $"Action for command {Name} hasn't been defined but it is being invoked.";
                    success = 0;
                }
            }
            catch(IOException e)
            {
                success = 0;
                Error = $"Encountered IO exception: {e.Message} while running command {Name}";
            }
            catch (ArgumentNullException e)
            {
                success = 0;
                Error = $"Encountered Arguments null exception: {e.Message}\n while running command {Name}";
            }
            catch (InvalidOperationException e)
            {
                success = 0;
                Error = $"Invalid Operation exception: {e.Message} while running command {Name}";
            }
            catch (Exception e)
            {
                success = 0;
                Error = $"Encountered exception: {e.Message} while running command {Name}";
            }
            return success;
        }

        public Task<int> ExecuteAsync()
        {
            return Task.Run(() => Execute());
        }

        public bool CanExecute()
        {
            if(IsDeviceCommand)
            {
                if(Device.State  == Device.StateType.Ready)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
    }
}
