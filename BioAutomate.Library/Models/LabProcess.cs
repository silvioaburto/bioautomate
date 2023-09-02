using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioAutomate.Library.Models
{
    internal class LabProcess
    {
        string Name { get; set; }
        List<LabWorkflow> Workflows { get; set; }
        bool IsRunning { get; set; }
        string XmlFile { get; set; }
        bool HasBeenModified { get; set; }
        DateTime LastModifiedOn { get; set; }
        DateTime LastSavedOn { get; set; }

        public LabProcess() 
        { 
        
        }

        public void LoadFromXml()
        {

        }


        public void SaveToXml()
        {

        }

        public void Run()
        {

        }

        public void Pause()
        {

        }

        public void Stop()
        {

        }
    }
}
