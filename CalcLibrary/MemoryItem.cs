using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CalcLibrary
{
    public partial class MemoryItem : ObservableObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [ObservableProperty]
        private string value;
        
        public MemoryItem(string value)
        {
            this.value = value;
        }
    }
}
