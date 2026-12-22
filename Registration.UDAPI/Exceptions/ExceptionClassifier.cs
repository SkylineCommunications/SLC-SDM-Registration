namespace Skyline.DataMiner.SDM.Registration.UDAPI.Exceptions
{
	using System;
	using System.Linq;

	using Skyline.DataMiner.Automation;
	using Skyline.DataMiner.Net.Exceptions;

	using SLDataGateway.API.Types.Exceptions;

	/// <summary>
	/// Classifies exceptions that are not expected API errors.
	/// </summary>
	internal static class ExceptionClassifier
	{
		/// <summary>
		/// Determines whether the exception tells the script to stop. These must reach the Automation engine and never become a response.
		/// </summary>
		/// <param name="exception">The exception.</param>
		/// <returns><c>true</c> when the exception or one of its inner exceptions is an abort, forced abort, timeout or user detach of the script.</returns>
		public static bool IsScriptControlFlow(Exception exception)
		{
			return FindScriptControlFlow(exception) != null;
		}

		/// <summary>
		/// Finds the abort, forced abort, timeout or user detach of the script in the exception chain, e.g. inside the reflection wrapper of the toolkit.
		/// </summary>
		/// <param name="exception">The exception.</param>
		/// <returns>The control-flow exception, or <c>null</c>.</returns>
		public static Exception FindScriptControlFlow(Exception exception)
		{
			for (var current = exception; current != null; current = current.InnerException)
			{
				if (current is ScriptAbortException ||
					current is ScriptForceAbortException ||
					current is ScriptTimeoutException ||
					current is InteractiveUserDetachedException)
				{
					return current;
				}
			}

			return null;
		}

		/// <summary>
		/// Determines whether DataMiner rejected the call for the security context of the user.
		/// </summary>
		/// <param name="exception">The exception.</param>
		/// <returns><c>true</c> when the exception (or one of its inner exceptions) is a security rejection.</returns>
		public static bool IsSecurityRejection(Exception exception)
		{
			for (var current = exception; current != null; current = current.InnerException)
			{
				if (current is DataMinerSecurityException ||
					current is RepositoryUnauthorizedAccessException ||
					current is UnauthorizedAccessException)
				{
					return true;
				}

				if (current is AggregateException aggregate)
				{
					foreach (var inner in aggregate.InnerExceptions)
					{
						if (IsSecurityRejection(inner))
						{
							return true;
						}
					}
				}
			}

			return false;
		}
	}
}
