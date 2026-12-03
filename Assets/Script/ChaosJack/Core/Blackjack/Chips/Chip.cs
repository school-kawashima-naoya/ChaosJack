using System;
using UnitGenerator;

namespace ChaosJack.Core.Blackjack.Chips
{
    [UnitOf(typeof(int),
        UnitGenerateOptions.ArithmeticOperator | UnitGenerateOptions.Comparable,
        ArithmeticOperators = UnitArithmeticOperators.Addition | UnitArithmeticOperators.Subtraction)]
    public readonly partial struct Chip
    {
        public Chip ClampMin(Chip min) => new(Math.Max(value, min.value));

        public static Chip operator *(Chip chip, int factor) => new(checked(chip.value * factor));
    }
}
