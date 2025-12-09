
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ci2
{
    public class Backpack
    {
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Material { get; set; }
        public double Weight { get; set; }
        public double Capacity { get; set; }   // Max capacity
        public double CurrentVolume { get; private set; } = 0;

        public List<string> Items { get; private set; } = new List<string>();

        // Events
        public event Action<string> OnAddItem;
        public event Action<string> OnRemoveItem;
        public event Action<string> OnChangeItem;

        public void AddItem(string item, double volume)
        {
            if (CurrentVolume + volume > Capacity)
                throw new Exception("Backpack capacity exceeded!");

            Items.Add(item);
            CurrentVolume += volume;

            OnAddItem?.Invoke(item);
        }

        public void RemoveItem(string item, double volume)
        {
            if (Items.Contains(item))
            {
                Items.Remove(item);
                CurrentVolume -= volume;

                OnRemoveItem?.Invoke(item);
            }
        }

        public void ChangeItem(string oldItem, string newItem, double newVolume)
        {
            if (!Items.Contains(oldItem))
                throw new Exception("Old item not found!");

            if (CurrentVolume - 0 + newVolume > Capacity)
                throw new Exception("Backpack capacity exceeded during change!");

            Items.Remove(oldItem);
            Items.Add(newItem);

            OnChangeItem?.Invoke(newItem);
        }
    }
}
