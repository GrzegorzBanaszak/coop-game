using System;
using UnityEngine;

namespace Coop
{
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour
    {
        public int Current { get; private set; } = 5;
        public int Maximum { get; private set; } = 5;

        public event Action Damaged;
        public event Action Defeated;

        public void ResetHealth(int max)
        {
            Maximum = Mathf.Max(1, max);
            Current = Maximum;
        }

        public void Heal(int amount)
        {
            if (Current > 0 && amount > 0)
                Current = Mathf.Min(Maximum, Current + amount);
        }

        public void TakeDamage(int amount)
        {
            if (Current == 0 || amount <= 0)
                return;

            Current = Mathf.Max(0, Current - amount);
            Damaged?.Invoke();
            if (Current == 0)
                Defeated?.Invoke();
        }
    }
}
