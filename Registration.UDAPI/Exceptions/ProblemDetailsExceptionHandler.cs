namespace Skyline.DataMiner.SDM.Registration.UDAPI.Exceptions
{
	using System;
	using System.Collections.Generic;
	using System.Linq;
	using System.Reflection;
	using System.Runtime.ExceptionServices;
	using System.Text;
	using System.Threading.Tasks;

	using Microsoft.Extensions.Logging;

	using Skyline.DataMiner.Automation;
	using Skyline.DataMiner.Net.Exceptions;
	using Skyline.DataMiner.SDM.Registration.UDAPI.Models;
	using Skyline.DataMiner.Utils.UserDefinedApiToolkit;
	using Skyline.DataMiner.Utils.UserDefinedApiToolkit.Exceptions;

	using SLDataGateway.API.Types.Exceptions;

	internal class ProblemDetailsExceptionHandler : IApiExceptionHandler
	{
		private readonly ILogger<ProblemDetailsExceptionHandler> _logger;

		public ProblemDetailsExceptionHandler(
			ILogger<ProblemDetailsExceptionHandler> logger)
		{
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		public bool TryHandle(Exception exception, ApiContext context, out IApiResult result)
		{
			var controlFlow = ExceptionClassifier.FindScriptControlFlow(exception);
			if (!(controlFlow is null))
			{
				// If the exception is a control flow exception, we rethrow it to let the script exit gracefully.
				ExceptionDispatchInfo.Capture(controlFlow).Throw();
			}

			var problem = CreateProblemDetails(exception, context);
			result = new ObjectResult<ProblemDetails>(problem.status.Value, problem);
			return true;
		}

		private static ProblemDetails CreateProblemDetails(Exception exception, ApiContext context)
		{
			var unwrappedException = Unwrap(exception);
			switch (unwrappedException)
			{
				case NoRouteException _:
				case AmbiguousRouteException _:
					return new ProblemDetails
					{
						title = "The route or method is not supported.",
						status = 400,
						instance = $"/{context.Request.Route}",
					};

				case DataMinerSecurityException _:
				case RepositoryUnauthorizedAccessException _:
				case UnauthorizedAccessException _:
					return new ProblemDetails
					{
						title = "Unauthorized",
						detail = "The request was rejected due to insufficient permissions.",
						status = 401,
						instance = $"/{context.Request.Route}",
					};

				case InvalidParameterException invalid:
					return new ProblemDetails
					{
						title = "Invalid parameter",
						detail = $"The request contained an invalid parameter: {invalid.ParameterName}.",
						status = 400,
						instance = $"/{context.Request.Route}",
					};

				default:
					return new ProblemDetails
					{
						title = "An unexpected error occurred.",
						status = 500,
						detail = unwrappedException.ToString(),
						instance = $"/{context.Request.Route}",
					};
			}
		}

		private static Exception Unwrap(Exception exception)
		{
			while (exception is TargetInvocationException wrapper && wrapper.InnerException != null)
			{
				exception = wrapper.InnerException;
			}

			return exception;
		}
	}
}
