using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BioAutomate.Library.Models
{
    internal class CommandInputs 
    {
        public List<Variable> Variables { get; set; } = new List<Variable>();
        public Variable GetInput(string name)
        {
            if (!Variables.Any(x => x.Name == name)) { throw new ArgumentNullException($"{name} input is not valid"); }
            return Variables.Where(x => x.Name == name).FirstOrDefault();
        }
        
        public void StringInput(string name)
        {
            Variable stringVariable = new Variable(name, Variable.VariableType.String);
            AddInputVariable(stringVariable);
        }

        public void StringInput(string name, string[] options)
        {
            Variable stringVariable = new Variable(name, Variable.VariableType.String);
            if (options.Length > 0)
            {
                stringVariable.Options = options;
            }
            AddInputVariable(stringVariable);
        }

        public void NumericInput(string name)
        {
            Variable numericVariable = new Variable(name, Variable.VariableType.Numeric);
            AddInputVariable(numericVariable);
        }

        public void BoolInput(string name)
        {
            Variable boolVariable = new Variable(name, Variable.VariableType.Boolean);
            AddInputVariable(boolVariable);
        }

        private void AddInputVariable(Variable inputVariable)
        {
            if (!InputExists(inputVariable))
            {
                Variables.Add(inputVariable);
            }
            else
            {
                MessageBox.Show($"Variable {inputVariable.Name} already exists. Can't add duplicate variables");
            }
        }

        public override string ToString()
        {
            string result = string.Empty;
            foreach (Variable var in Variables)
            {
                result += $" {var.Name} = {var.CurrentValue},";
            }
            return result;
        }

        private bool InputExists(Variable input)
        {
            return Variables.Any(x => x == input);
        }

    }
}
