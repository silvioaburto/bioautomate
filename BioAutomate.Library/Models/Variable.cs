using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BioAutomate.Library.Models
{
    internal class Variable : INotifyPropertyChanged, IDisposable
    {
        public string Name { get; set; }
        public VariableType Type { get; set; }
        public string Description { get; set; }

        private string _currentValue;
        private string _defaultValue;
        private string[] _optionsArray = new string[] { };

        public bool IsGlobalVariable { get; set; } = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public Variable()
        {

        }

        public string[] Options { get { return _optionsArray; } set { _optionsArray = value; } }

        public string DefaultValue
        {
            get
            {
                if (_defaultValue != null)
                {
                    return _defaultValue;
                }
                else
                {
                    return "";
                }
            }
            set
            {
                if (value == null)
                {
                    _defaultValue = "";
                }
                else
                {
                    _defaultValue = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
                }
            }
        }

        public string CurrentValue
        {
            get
            {
                return GetValue<string>();
            }
            set
            {
                if (value == null)
                {
                    CurrentValue = "";
                }
                else
                {
                    _currentValue = value;
                }
            }
        }

        /// <summary>
        /// Returns different object of type T
        /// github reference:https://stackoverflow.com/questions/8986975/c-sharp-return-different-types
        /// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/default
        /// </summary>
        public T GetValue<T>()
        {
            if (_currentValue == null)
            {
                return default(T);
            }
            if (typeof(T) == typeof(bool))
            {
                return (T)(object)Convert.ToBoolean(_currentValue);
            }
            else if (typeof(T) == typeof(double))
            {
                return (T)(object)Convert.ToDouble(_currentValue);
            }
            else if (typeof(T) == typeof(int))
            {
                return (T)(object)Convert.ToInt32(_currentValue);
            }
            else if (typeof(T) == typeof(string))
            {
                return (T)(object)_currentValue;
            }
            else
            {
                return default(T);
            }
        }


        public void SetValue<T>(T value)
        {
            _currentValue = value.ToString();
        }


        public Variable(string name, VariableType type)
        {
            Name = name;
            Type = type;
        }

        public Variable(string name, VariableType type, string description)
        {
            Name = name;
            Type = type;
            Description = description;
        }

        public Variable(string name, VariableType type, string description, string[] options)
        {
            Name = name;
            Type = type;
            Description = description;
            Options = options;
        }

        public bool IsValidName()
        {
            return false;
        }

        public bool Validate()
        {
            return false;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public enum VariableType
        {
            Boolean,
            Numeric,
            String,
        }
    }
}
