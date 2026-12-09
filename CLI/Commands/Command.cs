using System;
using System.Collections.Generic;
using System.Text;

namespace CLI.Commands
{
    public class Command : ICommand
    {
        public string Name { get; init; }
        public string Description { get; init; }
        private event Action _callback;

        public Command(string name, string description, Action callback)
        {
            Name = name;
            Description = description;
            _callback = callback;
        }

        public void Execute()
        {
            _callback();
        }
    }
}
