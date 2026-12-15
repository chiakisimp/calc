using System;
using System.Collections.Generic;
using System.Text;

namespace CalcLibrary
{
    public class MemoryItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Value { get; set; }
        
        public MemoryItem(string value)
        {
            Value = value;
        }
    }
}
