using System;
using System.Collections.Generic;

namespace com.ootii.Helpers
{
	public static class AssemblyHelper
	{
		private static string _AssemblyInfo;

		private static List<Type> mFoundTypes;

		public static string AssemblyInfo
		{
			get
			{
				if (string.IsNullOrEmpty(_AssemblyInfo))
				{
					_AssemblyInfo = typeof(AssemblyHelper).Assembly.FullName;
				}
				return _AssemblyInfo;
			}
		}

		public static List<Type> FoundTypes => null;

		public static string GetAssemblyQualifiedName(string rClassName, bool rThisAssembly = true)
		{
			return null;
		}

		public static Type ResolveType(string rTypeString)
		{
			bool lNameChanged;
			return ResolveType(rTypeString, out lNameChanged);
		}

		public static Type ResolveType(string rTypeString, out bool rNameChanged)
		{
			rNameChanged = false;
			Type lType = Type.GetType(rTypeString);
			if (lType != null)
			{
				return lType;
			}
			if (rTypeString.Contains(",") && rTypeString.Contains("Version="))
			{
				rTypeString = rTypeString.Substring(0, rTypeString.IndexOf(",", StringComparison.Ordinal));
			}
			rNameChanged = true;
			lType = Type.GetType(rTypeString + ", " + AssemblyInfo);
			if (lType != null)
			{
				return lType;
			}
			lType = Type.GetType(rTypeString + ", Assembly - CSharp, Version = 0.0.0.0, Culture = neutral, PublicKeyToken = null");
			if (lType != null)
			{
				return lType;
			}
			System.Reflection.Assembly[] lAssemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < lAssemblies.Length; i++)
			{
				string lName = lAssemblies[i].FullName;
				if (lName != AssemblyInfo && !lName.Contains("Assembly-CSharp"))
				{
					lType = Type.GetType(rTypeString + ", " + lName);
					if (lType != null)
					{
						return lType;
					}
				}
			}
			rNameChanged = false;
			return null;
		}
	}
}
