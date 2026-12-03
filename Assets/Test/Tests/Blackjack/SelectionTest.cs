using LibCore;
using NUnit.Framework;
using System;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class SelectionTest
    {
        [Test]
        public void None_IsNotSelected()
        {
            Assert.IsFalse(Selection<string>.None.IsSelected);
        }

        [Test]
        public void None_Value_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _ = Selection<string>.None.Value);
        }

        [Test]
        public void Default_IsNone()
        {
            Selection<string> selection = default;

            Assert.IsFalse(selection.IsSelected);
        }

        [Test]
        public void Of_HoldsValue()
        {
            var selection = Selection<string>.Of("deck");

            Assert.IsTrue(selection.IsSelected);
            Assert.AreEqual("deck", selection.Value);
        }
    }
}
