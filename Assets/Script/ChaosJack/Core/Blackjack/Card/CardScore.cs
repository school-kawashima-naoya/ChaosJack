using UnitGenerator;

namespace ChaosJack.Core.Blackjack.Card
{
    [UnitOf(typeof(int),
        UnitGenerateOptions.ArithmeticOperator | UnitGenerateOptions.Comparable,
        ArithmeticOperators = UnitArithmeticOperators.Addition | UnitArithmeticOperators.Subtraction)]
    public readonly partial struct CardScore
    {
    }
}
