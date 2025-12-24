using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terrasoft.Configuration.Reporting.FastReportEngine;
using Terrasoft.Core;
using Terrasoft.Core.Factories;
using Terrasoft.Reporting.Abstractions;
using Terrasoft.Reporting.Abstractions.Data;
using Terrasoft.Reporting.FastReport;
using Terrasoft.Reporting.FastReport.Abstractions;

#region Class: FastReportGenerator

[DefaultBinding(typeof(IReportGenerator), Name = "FastReport")]
public class FastReportGenerator : IReportGenerator
{

	#region Fields: Private

	private readonly UserConnection _userConnection;

	#endregion

	#region Fields: Public

	private IReportTemplateProvider _provider;
	public IReportTemplateProvider Provider {
		get => _provider ?? (_provider = new FastReportTemplateProvider(_userConnection));
		set => _provider = value;
	}
	
	private IDataSourceBuilderResolver _resolver;
	public IDataSourceBuilderResolver Resolver {
		get => _resolver ?? (_resolver = new FastReportDataSourceBuilderResolver(_userConnection));
		set => _resolver = value;
	}
	
	private IReportGenerator _generator;
	public IReportGenerator Generator {
		get => _generator ?? (_generator = new ReportGenerator(Provider, Resolver));
		set => _generator = value;
	}

	#endregion
	
	#region Constructors: Public

	public FastReportGenerator(UserConnection userConnection) {
		_userConnection = userConnection;
	}

	#endregion

	#region Methods: Public

	public Task<byte[]> Generate(Guid templateId, IReadOnlyDictionary<string, object> parameters,
			ReportFormat exportFormat) {
		return Generator.Generate(templateId, parameters, exportFormat);
	}

	#endregion

}

#endregion
