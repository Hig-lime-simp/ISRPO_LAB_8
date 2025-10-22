using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_LAB_8
{
    internal class Hero
    {
        public string Name { get; set; }
        public int mana { get; set; }
        public int level { get; set; }

        private int _health;
        private int _maxhealth;
        public Hero(string name, int maxheath)
        {
            Name = name;
            _maxhealth = maxheath;
            _health = maxheath;
            mana = 100;
            level = 1;
        }
        public int Health
        {
            get => _health;
            set
            {
                if (value < 0)
                {
                    _health = 0;
                }
                else if (value > _maxhealth)
                {
                    _health = _maxhealth;
                }
                else
                {
                    _health = value;
                }
            }
        }
        public string Status
        {
            get
            {
                if (_health > 0) return "Жив"; // Не пал боец красавчик))
                else return "Погиб"; // Жаль паренька (
            }
        }
        public void TakeDamage(int damage)
        {
            if (_health <= 0)
            {
                Console.WriteLine($"{Name} yжe погиб и не может получать урон.");
                return;
            }

            Health -= damage;
            Console.WriteLine($"{Name} получает {damage} урона. HP: {Health} | Cтатус: {Status}");
            if (_health <= 0)
            {
                Console.WriteLine($"{Name} погиб!");
            }
        }
        public void Heal(int amount)
        {
            if (_health <= 0)
            {
                Console.WriteLine($"{Name} He может быть исцелен, так как он погиб.");
                return;
            }

            Health += amount;
            Console.WriteLine($"{Name} исцелен на {amount}." +
                $"HP: {Health} | Cтатус: {Status}");
        }
    }
}
