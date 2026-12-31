using UnityEngine;

namespace GTAIndia.Gameplay
{
    public class Wallet : MonoBehaviour
    {
        [SerializeField] private int startingCash = 500;
        public int Cash { get; private set; }

        private void Awake()
        {
            Cash = Mathf.Max(0, startingCash);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0 || Cash < amount) return false;
            Cash -= amount;
            return true;
        }

        public void AddCash(int amount)
        {
            if (amount <= 0) return;
            Cash = Cash > int.MaxValue - amount ? int.MaxValue : Cash + amount;
        }

        public void SetCash(int amount)
        {
            Cash = Mathf.Max(0, amount);
        }
    }
}