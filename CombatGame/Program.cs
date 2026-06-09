using System;

namespace TurnBased
{
    class Program
    {
        static void Main(string[] args)
        {
            int playerHp = 40;
            int enemyHp = 20;

            int playerAttack = 5;
            int enemyAtacck = 7;

            int healAmount = 5;

            Random random = new Random();

            while(playerHp > 0 && enemyHp > 0)
            {
                // Player Turn
                Console.WriteLine("-- Player Turn --");
                Console.WriteLine("Player Hp - " + playerHp + ". Enemy Hp - " + enemyHp);
                Console.WriteLine("Enter 'a' to attack or 'h' to heal.");

                string choice = Console.ReadLine();

                if(choice == "a")
                {
                    enemyHp -= playerAttack;
                    Console.WriteLine("Player attacked enemy and deals: " + playerAttack + " damage.");
                }
                else
                {
                    playerHp += healAmount;
                    Console.WriteLine("Player restores " + healAmount + " health points.");
                }

                // Enemy turn
                if(enemyHp > 0)
                {
                    Console.WriteLine("-- Enemy Turn --");
                    Console.WriteLine("Player Hp - " + playerHp + ". Enemy Hp - " + enemyHp);

                    int enemyChoice = random.Next(0, 2);

                    if (enemyChoice == 0)
                    {
                        playerHp -= enemyAtacck;
                        Console.WriteLine("Enemy attacked player and deals: " + enemyAtacck + " damage.");
                    }
                    else
                    {
                        enemyHp += healAmount;
                        Console.WriteLine("Enemy restores " + healAmount + " healt points.");
                    }
                }
            }

            if(playerHp > 0)
            {
                Console.WriteLine("YOU WON!");
            }
            else
            {
                Console.WriteLine("YOU LOST!");
            }
        }
    }
}