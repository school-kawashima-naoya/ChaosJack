using ChaosJack.Core.Blackjack.Chips;
using NUnit.Framework;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class ChipTest
    {
        [TestCase(-5, 0, 0)]
        [TestCase(0, 0, 0)]
        [TestCase(30, 0, 30)]
        public void ClampMin(int amount, int min, int expected)
        {
            Assert.AreEqual(new Chip(expected), new Chip(amount).ClampMin(new Chip(min)));
        }

        [TestCase(10, 3, 30)]
        [TestCase(10, 0, 0)]
        public void MultiplyByInt(int amount, int factor, int expected)
        {
            Assert.AreEqual(new Chip(expected), new Chip(amount) * factor);
        }
    }
}
