using System;
using System.Collections.Generic;

namespace Aria.Common.Linq
{
	public static class Extentsion
	{
		static Random m_Random = new Random((int)DateTime.Now.ToFileTime());

		public static bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, bool> predicate, TSource argument)
			=> TryGetFirst(source, predicate, argument, out _);

		public static bool Any<TSource, TArgument>(this IEnumerable<TSource> source, Func<TSource, TArgument, bool> predicate, TArgument argument)
			=> TryGetFirst(source, predicate, argument, out _);

		public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, bool> predicate, TSource argument)
			=> TryGetFirst(source, predicate, argument, out var result)
			? result
			: default;

		public static TSource FirstOrDefault<TSource, TArgument>(this IEnumerable<TSource> source, Func<TSource, TArgument, bool> predicate, TArgument argument)
			=> TryGetFirst(source, predicate, argument, out var result)
			? result
			: default;

		public static bool TryGetFirst<TSource>(this IEnumerable<TSource> source, out TSource item)
		{
			if (source is null)
				throw new ArgumentNullException(nameof(source));

			if (source is TSource[] array) {
				if (array.Length > 0) {
					item = array[0];
					return true;
				}
			}
			if (source is IList<TSource> list) {
				if (list.Count > 0) {
					item = list[0];
					return true;
				}
			}
			else {
				using var enumerator = source.GetEnumerator();
				if (enumerator.MoveNext()) {
					item = enumerator.Current;
					return true;
				}
			}

			item = default;
			return false;
		}

		public static bool TryGetFirst<TSource, TArgument>(this IEnumerable<TSource> source, Func<TSource, TArgument, bool> predicate, TArgument argument, out TSource item)
		{
			if (source is null)
				throw new ArgumentNullException(nameof(source));

			if (predicate is null)
				throw new ArgumentNullException(nameof(predicate));

			if (source is TSource[] array) {
				if (array.Length > 0) {
					//配列は境界値チェックが省ける
					int count = array.Length;
					for (int i = 0; i < count; i++) {
						if (predicate(array[i], argument)) {
							item = array[i];
							return true;
						}
					}
				}
			}
			else {
				using var enumerator = source.GetEnumerator();
				if (enumerator.MoveNext()) {
					if (predicate(enumerator.Current, argument)) {
						item = enumerator.Current;
						return true;
					}
				}
			}

			item = default;
			return false;
		}

		public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, bool> predicate, TSource argument)
		{
			using var enumerator = source.GetEnumerator();
			if (enumerator.MoveNext()) {
				if (predicate(enumerator.Current, argument)) {
					yield return enumerator.Current;
				}
			}
		}

		public static IEnumerable<TSource> Where<TSource, TArgument>(this IEnumerable<TSource> source, Func<TSource, TArgument, bool> predicate, TArgument argument)
		{
			using var enumerator = source.GetEnumerator();
			if (enumerator.MoveNext()) {
				if (predicate(enumerator.Current, argument)) {
					yield return enumerator.Current;
				}
			}
		}

		public static TSource RandomOrDefault<TSource>(this IReadOnlyList<TSource> source)
			=> source.Count > 0
			? source[m_Random.Next(0, source.Count)]
			: default;

	}

}
