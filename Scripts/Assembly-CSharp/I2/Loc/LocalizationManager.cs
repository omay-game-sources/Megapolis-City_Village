using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;

namespace I2.Loc
{
	public static class LocalizationManager
	{
		public delegate void OnLocalizeCallback();

		private delegate object _GetParam(string param);

		private static string mCurrentLanguage;

		private static string mLanguageCode;

		private static bool mChangeCultureInfo;

		public static bool IsRight2Left;

		public static bool HasJoinedWords;

		public static List<LanguageSource> Sources;

		public static string[] GlobalSources;

		public static List<ILocalizationParamsManager> ParamManagers;

		private static bool mLocalizeIsScheduled;

		private static bool mLocalizeIsScheduledWithForcedValue;

		public static ILocalizeTarget[] mLocalizeTargets;

		private static string[] LanguagesRTL;

		public static string CurrentLanguage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string CurrentLanguageCode
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string CurrentRegion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string CurrentRegionCode
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static event OnLocalizeCallback OnLocalizeEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private static void InitializeIfNeeded()
		{
		}

		public static void SetLanguageAndCode(string LanguageName, string LanguageCode, bool RememberLanguage = true, bool Force = false)
		{
		}

		private static CultureInfo GetCulture(string code)
		{
			return null;
		}

		public static void EnableChangingCultureInfo(bool bEnable)
		{
		}

		private static void SetCurrentCultureInfo()
		{
		}

		private static void SelectStartupLanguage()
		{
		}

		public static string GetTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null)
		{
			return null;
		}

		public static string GetTermTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null)
		{
			return null;
		}

		public static bool TryGetTranslation(string Term, out string Translation, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null)
		{
			Translation = null;
			return false;
		}

		public static string GetAppName(string languageCode)
		{
			return null;
		}

		private static bool FindNextTag(string line, int iStart, out int tagStart, out int tagEnd)
		{
			tagStart = default(int);
			tagEnd = default(int);
			return false;
		}

		public static string ApplyRTLfix(string line)
		{
			return null;
		}

		public static string ApplyRTLfix(string line, int maxCharacters, bool ignoreNumbers)
		{
			return null;
		}

		public static string ApplyRTLfix1(string line, int maxCharacters, bool ignoreNumbers)
		{
			return null;
		}

		internal static string ReverseText(string source)
		{
			return null;
		}

		public static string RemoveNonASCII(string text, bool allowCategory = false)
		{
			return null;
		}

		public static string FixRTL_IfNeeded(string text, int maxCharacters = 0, bool ignoreNumber = false)
		{
			return null;
		}

		public static void LocalizeAll(bool Force = false)
		{
		}

		private static IEnumerator Coroutine_LocalizeAll()
		{
			return null;
		}

		private static void DoLocalizeAll(bool Force = false)
		{
		}

		public static void ApplyLocalizationParams(ref string translation)
		{
		}

		public static void ApplyLocalizationParams(ref string translation, GameObject root)
		{
		}

		public static void ApplyLocalizationParams(ref string translation, Dictionary<string, object> parameters)
		{
		}

		private static void ApplyLocalizationParamsInternal(ref string translation, _GetParam getParam)
		{
		}

		private static string GetPluralType(MatchCollection matches, string langCode, _GetParam getParam)
		{
			return null;
		}

		internal static string GetLocalizationParam(string ParamName, GameObject root)
		{
			return null;
		}

		public static bool UpdateSources()
		{
			return false;
		}

		private static void UnregisterDeletededSources()
		{
		}

		private static void RegisterSceneSources()
		{
		}

		private static void RegisterSourceInResources()
		{
		}

		internal static void AddSource(LanguageSource Source)
		{
		}

		private static IEnumerator Delayed_Import_Google(LanguageSource source, float delay)
		{
			return null;
		}

		internal static void RemoveSource(LanguageSource Source)
		{
		}

		public static bool IsGlobalSource(string SourceName)
		{
			return false;
		}

		public static bool HasLanguage(string Language, bool AllowDiscartingRegion = true, bool Initialize = true, bool SkipDisabled = true)
		{
			return false;
		}

		public static string GetSupportedLanguage(string Language)
		{
			return null;
		}

		public static string GetLanguageCode(string Language)
		{
			return null;
		}

		public static string GetLanguageFromCode(string Code, bool exactMatch = true)
		{
			return null;
		}

		public static List<string> GetAllLanguages(bool SkipDisabled = true)
		{
			return null;
		}

		public static List<string> GetAllLanguagesCode(bool allowRegions = true, bool SkipDisabled = true)
		{
			return null;
		}

		public static bool IsLanguageEnabled(string Language)
		{
			return false;
		}

		public static List<string> GetCategories()
		{
			return null;
		}

		public static List<string> GetTermsList(string Category = null)
		{
			return null;
		}

		public static TermData GetTermData(string term)
		{
			return null;
		}

		public static LanguageSource GetSourceContaining(string term, bool fallbackToFirst = true)
		{
			return null;
		}

		public static Object FindAsset(string value)
		{
			return null;
		}

		public static string GetVersion()
		{
			return null;
		}

		public static int GetRequiredWebServiceVersion()
		{
			return 0;
		}

		public static string GetWebServiceURL(LanguageSource source = null)
		{
			return null;
		}

		public static void RegisterTarget(ILocalizeTarget obj)
		{
		}

		public static bool IsRTL(string Code)
		{
			return false;
		}

		public static bool IsPlaying()
		{
			return false;
		}
	}
}
