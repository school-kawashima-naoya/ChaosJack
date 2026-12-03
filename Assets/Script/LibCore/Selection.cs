using System;

namespace LibCore
{
    /// <summary>あとで選ばれる値。default (None) まだ選ばれていない」を表す</summary>
    public readonly struct Selection<T>
    {
        private readonly T value;

        public bool IsSelected { get; }

        private Selection(T value)
        {
            this.value = value;
            IsSelected = true;
        }

        public static Selection<T> None => default;

        public static Selection<T> Of(T value) => new(value);

        public T Value => IsSelected
            ? value
            : throw new InvalidOperationException("まだ選ばれていません。");
    }
}
