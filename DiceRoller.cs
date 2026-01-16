using System;

namespace DiceRollingSimulator
{
    class DiceRoller
    {
        private Random random;

        public DiceRoller()
        {
            random = new Random();
        }

        /// <summary>
        /// Simulates rolling two 6-sided dice for the specified number of times.
        /// </summary>
        /// <param name="numberOfRolls">The number of times to roll the dice</param>
        /// <returns>An array where index represents the sum (2-12) and value represents the count</returns>
        public int[] RollDice(int numberOfRolls)
        {
            // Array to store counts for each possible sum (2-12)
            // Index 0 and 1 will be unused, indices 2-12 will store the counts
            int[] rollCounts = new int[13];

            for (int i = 0; i < numberOfRolls; i++)
            {
                // Roll two 6-sided dice
                int die1 = random.Next(1, 7); // Random number between 1 and 6
                int die2 = random.Next(1, 7); // Random number between 1 and 6

                int sum = die1 + die2;
                rollCounts[sum]++;
            }

            return rollCounts;
        }
    }
}