using Edenlab.Creatio.Abstractions.Macros;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Terrasoft.Common.Threading;
using Terrasoft.Configuration;

namespace Expertus.Creatio.Macros
{
    public class EdlExpressionConverterHelper : ExpressionConverterHelper
    {
        private readonly IServiceProvider _serviceProvider;

        public static new Dictionary<string, string> ExpressionConverterCollection { get; private set; }

        public EdlExpressionConverterHelper(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            if (ExpressionConverterCollection is null)
            {
                ExpressionConverterCollection = InitializeExpressionConverterCollection();
            }
        }

        public new ExpressionConverterValue GetValue(List<ExpressionConverterElement> macrosList, object value)
        {
            ExpressionConverterValue macrosValue = null;
            foreach (var macrosElement in macrosList)
            {
                macrosValue = GetValue(macrosElement, value, macrosValue);
            }
            return macrosValue;
        }

        public async Task<ExpressionConverterValue> GetValueAsync(List<ExpressionConverterElement> macrosList, object value)
        {
            ExpressionConverterValue macrosValue = null;
            foreach (var macrosElement in macrosList)
            {
                macrosValue = await GetValueAsync(macrosElement, value, macrosValue);
            }
            return macrosValue;
        }

        public new ExpressionConverterValue GetValue(
            ExpressionConverterElement macrosElement,
            object value,
            ExpressionConverterValue macrosValue = null)
        {
            if (macrosValue == null)
            {
                macrosValue = new ExpressionConverterValue();
            }
            else
            {
                value = macrosValue.Data;
            }
            if (!ExpressionConverterCollection.ContainsKey(macrosElement.Name))
            {
                return macrosValue;
            }

            var resolvingType = Type.GetType(ExpressionConverterCollection[macrosElement.Name]);
            var reportMacros = _serviceProvider.GetService(resolvingType);

            if (reportMacros is IExpressionConverter converter)
            {
                macrosValue.Data = converter.Evaluate(value, macrosElement.Argument);
            }
            if (reportMacros is IMacros macros)
            {
                var arguments = macrosElement.Argument?.Split(';') ?? Array.Empty<string>();
                macrosValue.Data = AsyncPump.Run(async () => await macros.GetValueAsync(value, arguments));
            }
            return macrosValue;
        }

        public async Task<ExpressionConverterValue> GetValueAsync(
            ExpressionConverterElement macrosElement,
            object value,
            ExpressionConverterValue macrosValue = null)
        {
            if (macrosValue == null)
            {
                macrosValue = new ExpressionConverterValue();
            }
            else
            {
                value = macrosValue.Data;
            }
            if (!ExpressionConverterCollection.ContainsKey(macrosElement.Name))
            {
                return macrosValue;
            }

            var resolvingType = Type.GetType(ExpressionConverterCollection[macrosElement.Name]);
            var reportMacros = _serviceProvider.GetService(resolvingType);

            if (reportMacros is IExpressionConverter converter)
            {
                macrosValue.Data = converter.Evaluate(value, macrosElement.Argument);
            }
            if (reportMacros is IMacros macros)
            {
                var arguments = macrosElement.Argument?.Split(';') ?? Array.Empty<string>();
                macrosValue.Data = await macros.GetValueAsync(value, arguments);
            }
            return macrosValue;
        }

        private Dictionary<string, string> InitializeExpressionConverterCollection()
        {
            var assemblyMarkers = ((MacrosConfig)_serviceProvider.GetService(typeof(MacrosConfig))).MacrosAssemblyMarkers;
            var types = assemblyMarkers.SelectMany(x => x.Assembly.GetTypes()
                .Where(y => y.GetCustomAttributes(typeof(ExpressionConverterAttribute), true).Length > 0 ||
                    y.GetCustomAttributes(typeof(MacrosAttribute), false).Length > 0));

            var expressionConverterCollection = new Dictionary<string, string>();
            foreach (var type in types)
            {
                if (type.GetCustomAttributes(typeof(ExpressionConverterAttribute), true).FirstOrDefault() is
                    ExpressionConverterAttribute ecAttribute)
                {
                    var expressionName = ecAttribute.ExpressionName;
                    if (expressionConverterCollection.ContainsKey(expressionName))
                    {
                        continue;
                    }
                    expressionConverterCollection.Add(ecAttribute.ExpressionName, type.AssemblyQualifiedName);
                }

                if (type.GetCustomAttributes(typeof(MacrosAttribute), false).FirstOrDefault() is
                    MacrosAttribute macrosAttribute)
                {
                    if (expressionConverterCollection.ContainsKey(macrosAttribute.Name))
                    {
                        continue;
                    }
                    expressionConverterCollection.Add(macrosAttribute.Name, type.AssemblyQualifiedName);
                }
            }
            return expressionConverterCollection;
        }
    }
}
