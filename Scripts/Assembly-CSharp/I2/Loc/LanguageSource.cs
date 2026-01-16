using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace I2.Loc
{
	public class LanguageSource : MonoBehaviour
	{
		public enum eGoogleUpdateFrequency
		{
			Always = 0,
			Never = 1,
			Daily = 2,
			Weekly = 3,
			Monthly = 4,
			OnlyOnce = 5
		}

		public enum eInputSpecialization
		{
			PC = 0,
			Touch = 1,
			Controller = 2
		}

		public enum MissingTranslationAction
		{
			Empty = 0,
			Fallback = 1,
			ShowWarning = 2
		}

		public string Google_WebServiceURL;

		public string Google_SpreadsheetKey;

		public string Google_SpreadsheetName;

		public string Google_LastUpdatedVersion;

		public eGoogleUpdateFrequency GoogleUpdateFrequency;

		public float GoogleUpdateDelay;

		public static string EmptyCategory;

		public static char[] CategorySeparators;

		public List<TermData> mTerms;

		public List<LanguageData> mLanguages;

		public bool CaseInsensitiveTerms;

		[NonSerialized]
		public Dictionary<string, TermData> mDictionary;

		public UnityEngine.Object[] Assets;

		public bool NeverDestroy;

		public bool UserAgreesToHaveItOnTheScene;

		public bool UserAgreesToHaveItInsideThePluginsFolder;

		public MissingTranslationAction OnMissingTranslation;

		public string mTerm_AppName;

		public bool IgnoreDeviceLanguage;

		public event Action<LanguageSource, bool, string> Event_OnSourceUpdateFromGoogle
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

		public string Export_I2CSV(string Category, char Separator = ',')
		{
			return null;
		}

		private static void AppendI2Term(StringBuilder Builder, int nLanguages, string Term, TermData termData, string postfix, string[] aLanguages, string[] aSecLanguages, char Separator, byte FlagBitMask, byte SecFlagBitMask)
		{
		}

		public string Export_CSV(string Category, char Separator = ',')
		{
			return null;
		}

		private static void AppendTerm(StringBuilder Builder, int nLanguages, string Term, TermData termData, string prefix, string[] aLanguages, string[] aSecLanguages, char Separator, byte FlagBitMask, byte SecFlagBitMask)
		{
		}

		private static void AppendString(StringBuilder Builder, string Text, char Separator)
		{
		}

		private static void AppendTranslation(StringBuilder Builder, string Text, char Separator, string tags)
		{
		}

		public WWW Export_Google_CreateWWWcall(eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
		{
			return null;
		}

		private string Export_Google_CreateData()
		{
			return null;
		}

		public string Import_CSV(string Category, string CSVstring, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace, char Separator = ',')
		{
			return null;
		}

		public string Import_I2CSV(string Category, string I2CSVstring, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
		{
			return null;
		}

		public string Import_CSV(string Category, List<string[]> CSV, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
		{
			return null;
		}

		private bool ArrayContains(string MainText, params string[] texts)
		{
			return false;
		}

		public static eTermType GetTermType(string type)
		{
			return default(eTermType);
		}

		public static void FreeUnusedLanguages()
		{
		}

		public void Import_Google_FromCache()
		{
		}

		private bool IsNewerVersion(string currentVersion, string newVersion)
		{
			return false;
		}

		public void Import_Google(bool ForceUpdate = false)
		{
		}

		private string GetSourcePlayerPrefName()
		{
			return null;
		}

		private IEnumerator Import_Google_Coroutine()
		{
			return null;
		}

		public WWW Import_Google_CreateWWWcall(bool ForceUpdate = false)
		{
			return null;
		}

		public bool HasGoogleSpreadsheet()
		{
			return false;
		}

		public string Import_Google_Result(string JsonString, eSpreadsheetUpdateMode UpdateMode, bool saveInPlayerPrefs = false)
		{
			return null;
		}

		public List<string> GetCategories(bool OnlyMainCategory = false, List<string> Categories = null)
		{
			return null;
		}

		public static string GetKeyFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
		{
			return null;
		}

		public static string GetCategoryFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
		{
			return null;
		}

		public static void DeserializeFullTerm(string FullTerm, out string Key, out string Category, bool OnlyMainCategory = false)
		{
			Key = null;
			Category = null;
		}

		public static eInputSpecialization GetCurrentInputType()
		{
			return default(eInputSpecialization);
		}

		private void Awake()
		{
		}

		public void UpdateDictionary(bool force = false)
		{
		}

		public string GetSourceName()
		{
			return null;
		}

		public int GetLanguageIndex(string language, bool AllowDiscartingRegion = true, bool SkipDisabled = true)
		{
			return 0;
		}

		public int GetLanguageIndexFromCode(string Code, bool exactMatch = true)
		{
			return 0;
		}

		public static int GetCommonWordInLanguageNames(string Language1, string Language2)
		{
			return 0;
		}

		public static bool AreTheSameLanguage(string Language1, string Language2)
		{
			return false;
		}

		public static string GetLanguageWithoutRegion(string Language)
		{
			return null;
		}

		public void AddLanguage(string LanguageName, string LanguageCode)
		{
		}

		public void RemoveLanguage(string LanguageName)
		{
		}

		public List<string> GetLanguages(bool skipDisabled = true)
		{
			return null;
		}

		public List<string> GetLanguagesCode(bool allowRegions = true, bool skipDisabled = true)
		{
			return null;
		}

		public bool IsLanguageEnabled(string Language)
		{
			return false;
		}

		public void LoadLanguage(int languageIndex, bool UnloadOtherLanguages)
		{
		}

		public string GetTranslation(string term)
		{
			return null;
		}

		public bool TryGetTranslation(string term, out string Translation, string overrideLanguage = null)
		{
			Translation = null;
			return false;
		}

		public TermData AddTerm(string term)
		{
			return null;
		}

		public TermData GetTermData(string term, bool allowCategoryMistmatch = false)
		{
			return null;
		}

		public bool ContainsTerm(string term)
		{
			return false;
		}

		public List<string> GetTermsList(string Category = null)
		{
			return null;
		}

		public TermData AddTerm(string NewTerm, eTermType termType, bool SaveSource = true)
		{
			return null;
		}

		public void RemoveTerm(string term)
		{
		}

		public static void ValidateFullTerm(ref string Term)
		{
		}

		public bool IsEqualTo(LanguageSource Source)
		{
			return false;
		}

		internal bool ManagerHasASimilarSource()
		{
			return false;
		}

		public void ClearAllData()
		{
		}

		public UnityEngine.Object FindAsset(string Name)
		{
			return null;
		}

		public bool HasAsset(UnityEngine.Object Obj)
		{
			return false;
		}

		public void AddAsset(UnityEngine.Object Obj)
		{
		}
	}
}
