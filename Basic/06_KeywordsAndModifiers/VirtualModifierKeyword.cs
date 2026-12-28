using System;
using System.Collections.Generic;
using System.Text;

namespace Basic._06_Keywords
{
    public class VirtualModifierKeyword
    {
        public static void Run()
        {
            List<Character> party = new List<Character>
            {
                new Warrior(),
                new Mage()
            };

            foreach (var hero in party)
            {
                hero.Attack();
            }

            Console.ReadLine();
        }
    }

    public class Character
    {
        public virtual void Attack()
        {
            Console.WriteLine("The character performs a basic attack.");
        }
    }

    public class Warrior : Character
    {
        public override void Attack()
        {
            Console.WriteLine("Warrior swings a massive greatsword for heavy damage!");
        }
    }

    public class Mage : Character
    {
        public override void Attack()
        {
            Console.WriteLine("Mage casts a brilliant fireball spell from afar!");
        }
    }
}