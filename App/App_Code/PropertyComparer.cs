using System;
using System.Collections.Generic;
using System.Reflection;

public class PropertyComparer<T> : IEqualityComparer<T>
{
	private PropertyInfo _PropertyInfo;

	public PropertyComparer(string propertyName)
	{
		_PropertyInfo = typeof(T).GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
		if (_PropertyInfo == null)
		{
			throw new ArgumentException($"{propertyName} is not a property of type {typeof(T)}.");
		}
	}

	public bool Equals(T x, T y)
	{
		object value = _PropertyInfo.GetValue(x, null);
		object value2 = _PropertyInfo.GetValue(y, null);
		return value?.Equals(value2) ?? (value2 == null);
	}

	public int GetHashCode(T obj)
	{
		return _PropertyInfo.GetValue(obj, null)?.GetHashCode() ?? 0;
	}
}
