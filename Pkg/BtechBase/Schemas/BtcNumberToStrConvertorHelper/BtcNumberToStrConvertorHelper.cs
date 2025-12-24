using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Btech.Base.NumberConvertors
{
	public class BtcNumberToStrConvertorHelper
	{
		public static BtcNumberToStrConvertorHelper GetInstance()
		{
			return new BtcNumberToStrConvertorHelper();
		}
		
		public string ConvertNumberToUkrStr(int number)
		{
			var numberConverter = new NumberToStringConverter(new DegreeOfThousandUkrProvider(), new ThousendNamesUkrProvider());
			var res = numberConverter.ConvertToString(number, true);
			return res;
		}
	}
	
	class NumberToStringConverter
	{

		private IDegreeOfThousandProvider _degreeProvider;
		private IThousendNamesProvider _thousedNamesProvider;

		public NumberToStringConverter(IDegreeOfThousandProvider degreeProvider, IThousendNamesProvider thousedNamesProvider)
		{
			_degreeProvider = degreeProvider;
			_thousedNamesProvider = thousedNamesProvider;
		}

		public string ConvertToString(int number, bool isMale)
		{
			var res = string.Empty;
			var degrees = GetDegreesByNumber(number);
			var firstUsed = false;
			for (var w = 0; w < degrees.Length; w++)
			{
				var currIsMale = _thousedNamesProvider.GetIsMale(w);
				if (!firstUsed) currIsMale = isMale;
				var currValue = degrees[w].ToString(_degreeProvider, currIsMale);
				if (!string.IsNullOrWhiteSpace(currValue))
				{
					firstUsed = true;
					currValue += " " + _thousedNamesProvider.GetThousendName(w, degrees[w].Dozents != 1 ? degrees[w].Units : 0);
				}
				res = (currValue + " " + res).Trim();
			}


			return res;
		}
		private DegreeOfThousand[] GetDegreesByNumber(int number)
		{
			var res = new List<DegreeOfThousand>();
			var lastValue = number;
			while (lastValue > 0)
			{
				var currValue = lastValue % 1000;
				res.Add(new DegreeOfThousand(currValue));
				lastValue = lastValue / 1000;
			}


			return res.ToArray();
		}
		 
	}
	class DegreeOfThousand
	{
		public int Units { get; }
		public int Dozents { get; }
		public int Hundreds { get; }
		public DegreeOfThousand(int units, int dozents, int hundreds)
		{
			Units = units;
			Dozents = dozents;
			Hundreds = hundreds;
		}
		public DegreeOfThousand(int number)
		{
			if (number < 0 || number > 999)
			{
				throw new ArgumentOutOfRangeException("number", number, "Number is out of range");
			}
			Units = number % 10;
			Dozents = (number % 100) / 10;
			Hundreds = number / 100;
		}
		public string ToString(IDegreeOfThousandProvider provider, bool isMale)
		{
			var resValues = new string[] { provider.GetHundredNumber(Hundreds) };
			if (Dozents == 1)
			{
				resValues = resValues.Concat(new string[] { provider.GetTenFirstNumber(Units) }).ToArray();
			}
			else
			{
				var unitStr = isMale ? provider.GetFirstNumberMale(Units) : provider.GetFirstNumberFemale(Units);
				resValues = resValues.Concat(new string[] { provider.GetTenNumber(Dozents), unitStr }).ToArray();
			}
			var resValue = string.Join(" ", resValues.Where(x => !string.IsNullOrEmpty(x)));

			return resValue;
		}
	}
	
	class DegreeOfThousandUkrProvider: IDegreeOfThousandProvider
	{
		public string[] _firstNumbersMale = new string[] { "", "один", "два", "три", "чотири", "п'ять", "шість", "сім", "вісім", "дев'ять" };
		public string[] _firstNumbersFemale = new string[] { "", "одна", "дві", "три", "чотири", "п'ять", "шість", "сім", "вісім", "дев'ять" };
		public string[] _tenFirstNumbers = new string[] { "десять", "одинадцять", "дванадцять", "тринадцять", "чотирнадцять", "п'ятнадцять", "шістнадцять", "сімнадцять", "вісімнадцять", "Дев'ятнадцять" };
		public string[] _tenNumbers = new string[] { "", "десять", "двадцять", "тридцять", "сорок", "п'ятдесят", "шістдесят", "сімдесят", "вісімдесят", "дев'яносто" };
		public string[] _hundredNumbers = new string[] { "", "сто", "двісті", "триста", "чотириста", "п'ятсот", "шістсот", "сімсот", "вісімсот", "дев'ятсот" };

		public string GetFirstNumberMale(int number)
		{
			return _firstNumbersMale[number];
		}
		public string GetFirstNumberFemale(int number)
		{
			return _firstNumbersFemale[number];
		}
		public string GetTenFirstNumber(int number)
		{
			return _tenFirstNumbers[number];
		}
		public string GetTenNumber(int number)
		{
			return _tenNumbers[number];
		}
		public string GetHundredNumber(int number)
		{
			return _hundredNumbers[number];
		}
	}
	
	class ThousendNamesUkrProvider:IThousendNamesProvider
	{
		public string[][] _thousendsNames = new string[][]
		{
			new string[] { "", "", "", "", "", "", "", "", "", "" },
			new string[] { "тисяч", "тисяча", "тисячі", "тисячі", "тисячі", "тисяч", "тисяч", "тисяч", "тисяч", "тисяч" },
			new string[] { "мільйонів", "мільйон", "мільйони", "мільйони", "мільйони", "мільйонів", "мільйонів", "мільйонів", "мільйонів", "мільйонів" },
			new string[] { "мільярдів", "мільярд", "мільярди", "мільярди", "мільярди", "мільярдів", "мільярдів", "мільярдів", "мільярдів", "мільярдів" },
			new string[] { "трильйонів", "трильйон", "трильйони", "трильйони", "трильйони", "трильйонів", "трильйонів", "трильйонів", "трильйонів", "трильйонів" },
			new string[] { "квадрильйонів", "квадрильйон", "квадрильйони", "квадрильйони", "квадрильйонів", "квадрильйонів", "квадрильйонів", "квадрильйонів", "квадрильйонів", "квадрильйонів" },
			new string[] { "квінтильйонів", "квінтильйон", "квінтильйони", "квінтильйони", "квінтильйонів", "квінтильйонів", "квінтильйонів", "квінтильйонів", "квінтильйонів", "квінтильйонів" },
			new string[] { "секстильйонів", "секстильйон", "секстильйони", "секстильйони", "секстильйонів", "секстильйонів", "секстильйонів", "секстильйонів", "секстильйонів", "секстильйонів" },
			new string[] { "септильйонів", "септильйон", "септильйони", "септильйони", "септильйонів", "септильйонів", "септильйонів", "септильйонів", "септильйонів", "септильйонів" },
			new string[] { "октильйонів", "октильйон", "", "", "октильйонів", "", "", "", "", "" },
		};
		public bool[] _maleCorrespond = new bool[] { true, false, true, true, true };

		public bool GetIsMale(int degree)
		{
			return _maleCorrespond[degree];
		}

		public string GetThousendName(int degree, int unitNumber)
		{
			return _thousendsNames[degree][unitNumber];
		}
	}
	
	
	interface IThousendNamesProvider
	{
		string GetThousendName(int degree, int unitNumber);
		bool GetIsMale(int degree);
	}
	interface IDegreeOfThousandProvider
	{
		string GetFirstNumberMale(int number);
		string GetFirstNumberFemale(int number);
		string GetTenFirstNumber(int number);
		string GetTenNumber(int number);
		string GetHundredNumber(int number);
	}
}
