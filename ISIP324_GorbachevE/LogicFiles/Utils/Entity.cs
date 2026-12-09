using ISIP324_GorbachevE.LogicFiles.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles
{
    public abstract class Entity : Notifier
    {
        public decimal maxHealth;
        public decimal health;
        public decimal damage;
        public decimal armorPercent;
        public decimal armorAbsolute = 0;
        public decimal critChance;
        public bool isDefencing; 
        private bool _isFrozen = false;
        public bool IsFrozen
        {
            get => _isFrozen;
            set
            {
                if (_isFrozen != value)
                {
                    _isFrozen = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(isFrosen));
                }
            }
        }

        public bool isFrosen
        {
            get => IsFrozen;
            set => IsFrozen = value;
        }
        public bool IsDead => health <= 0;
        public string HPText => $"{currentHP:F0} / {maxHP:F0}";
        public decimal currentHP
        {
            get => health < 0 ? 0 : health;
            set => health = value;
        }
        public decimal maxHP
        {
            get => maxHealth;
            set => maxHealth = value;
        }

        public abstract void Attack(Entity kogo, Random rand);

        public Entity(decimal h, decimal d, decimal ap, decimal cc)
        {
            maxHealth = h; health = h; damage = d; armorPercent = ap; critChance = cc;
        }

        public bool isAlive()
        {
            return health > 0;
        }
    }
}