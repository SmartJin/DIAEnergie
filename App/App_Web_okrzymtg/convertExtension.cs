using System;

public static class convertExtension
{
	public static string ToBinary(this int value)
	{
		return value.ToString().ConvertString(BaseFormat.Decimal, BaseFormat.Binary);
	}

	public static string ToOctal(this int value)
	{
		return value.ToString().ConvertString(BaseFormat.Decimal, BaseFormat.Octal);
	}

	public static string ToHex(this int value)
	{
		return value.ToString().ConvertString(BaseFormat.Decimal, BaseFormat.Hex);
	}

	public static int FromBinaryToInt(this string value)
	{
		string s = value.ToString().ConvertString(BaseFormat.Binary, BaseFormat.Decimal);
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public static int FromOctalToInt(this string value)
	{
		string s = value.ToString().ConvertString(BaseFormat.Octal, BaseFormat.Decimal);
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public static int FromHexToInt(this string value)
	{
		string s = value.ToString().ConvertString(BaseFormat.Hex, BaseFormat.Decimal);
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	public static string ConvertString(this string value, BaseFormat fromBase, BaseFormat toBase)
	{
		return Convert.ToString(Convert.ToInt32(value, (int)fromBase), (int)toBase);
	}
}
