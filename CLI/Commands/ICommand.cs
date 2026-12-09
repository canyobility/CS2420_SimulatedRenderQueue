using System;
using System.Collections.Generic;
using System.Text;

namespace CLI.Commands
{
    public interface ICommand
    {
        public string Name { get; init;  }
        public string Description { get; init; }
        public void Execute();

    } 
}
