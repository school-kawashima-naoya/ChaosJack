// 出典: 次の記事の書き方 (ログの呼び出しを [Conditional] でビルドから消し、ZString で文字列をつなぐ) を使っている
// https://qiita.com/old_friend/items/4fae64616a87fa1d9dad
// https://tech.cygames.co.jp/archives/3383/

using Cysharp.Text;
using System.Diagnostics;

namespace LibCore
{
    public static partial class Debug
    {
        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1>(T1 a)
        {
            UnityEngine.Debug.LogWarning(a);
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2>(T1 a, T2 b)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3>(T1 a, T2 b, T3 c)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4>(T1 a, T2 b, T3 c, T4 d)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5>(T1 a, T2 b, T3 c, T4 d, T5 e)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j, T11 k)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            sb.Append(k);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j, T11 k, T12 l)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            sb.Append(k);
            sb.Append(l);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j, T11 k, T12 l, T13 m)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            sb.Append(k);
            sb.Append(l);
            sb.Append(m);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j, T11 k, T12 l, T13 m, T14 n)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            sb.Append(k);
            sb.Append(l);
            sb.Append(m);
            sb.Append(n);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j, T11 k, T12 l, T13 m, T14 n, T15 o)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            sb.Append(k);
            sb.Append(l);
            sb.Append(m);
            sb.Append(n);
            sb.Append(o);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }

        [Conditional(DEBUG_CONDITIONAL_TEXT)]
        public static void LogWarning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(T1 a, T2 b, T3 c, T4 d, T5 e, T6 f, T7 g, T8 h, T9 i, T10 j, T11 k, T12 l, T13 m, T14 n, T15 o, T16 p)
        {
            using var sb = ZString.CreateStringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            sb.Append(d);
            sb.Append(e);
            sb.Append(f);
            sb.Append(g);
            sb.Append(h);
            sb.Append(i);
            sb.Append(j);
            sb.Append(k);
            sb.Append(l);
            sb.Append(m);
            sb.Append(n);
            sb.Append(o);
            sb.Append(p);
            UnityEngine.Debug.LogWarning(sb.ToString());
        }
    }
}