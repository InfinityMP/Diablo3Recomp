using System.Collections.Generic;

namespace D3Core;

public sealed class NaturalComparer : IComparer<string>
{
	public static readonly NaturalComparer Instance = new NaturalComparer();

	public int Compare(string x, string y)
	{
		int i = 0;
		int j = 0;
		while (i < x.Length && j < y.Length)
		{
			if (char.IsDigit(x[i]) && char.IsDigit(y[j]))
			{
				int num = i;
				int num2 = j;
				for (; i < x.Length && char.IsDigit(x[i]); i++)
				{
				}
				for (; j < y.Length && char.IsDigit(y[j]); j++)
				{
				}
				int num3 = num;
				string text = x.Substring(num3, i - num3).TrimStart('0');
				num3 = num2;
				string text2 = y.Substring(num3, j - num3).TrimStart('0');
				if (text.Length != text2.Length)
				{
					return text.Length.CompareTo(text2.Length);
				}
				int num4 = string.CompareOrdinal(text, text2);
				if (num4 != 0)
				{
					return num4;
				}
			}
			else
			{
				int num5 = x[i].CompareTo(y[j]);
				if (num5 != 0)
				{
					return num5;
				}
				i++;
				j++;
			}
		}
		return (x.Length - i).CompareTo(y.Length - j);
	}
}
