namespace Skyline.DataMiner.SDM.Registration.UDAPI
{
	using System;

	using Newtonsoft.Json;

	using Skyline.DataMiner.Automation;
	using Skyline.DataMiner.Net.Apps.UserDefinableApis.Actions;
	using Skyline.DataMiner.SDM.Registration.UDAPI.Exceptions;
	using Skyline.DataMiner.Utils.UserDefinedApiToolkit;

	/// <summary>
	/// Represents a DataMiner Automation script.
	/// </summary>
	public class Script
	{
		// Build the API once and cache it; AddControllers() scans the calling assembly and
		// registers every public ControllerBase implementation decorated with [Route].
		private static Lazy<IUserDefinedApi> _api = new Lazy<IUserDefinedApi>(() => UserDefinedApi.CreateBuilder()
			.AddControllers()
			.AddRepositories()
			.UseExceptionHandler<ProblemDetailsExceptionHandler>()
			.Build());

		/// <summary>
		///     The Script entry point.
		/// </summary>
		/// <param name="engine">Link with SLScripting process.</param>
		/// <param name="requestData">The incoming API request.</param>
		/// <returns>The API trigger output.</returns>
		[AutomationEntryPoint(AutomationEntryPointType.Types.OnApiTrigger)]
		public static ApiTriggerOutput OnApiTrigger(IEngine engine, ApiTriggerInput requestData)
		{
			return _api.Value.Run(engine, requestData);
		}

		/// <summary>
		/// The script entry point.
		/// </summary>
		/// <param name="engine">Link with SLAutomation process.</param>
		public void Run(IEngine engine)
		{
			try
			{
				var input = engine.GetApiTriggerInput("ApiInput");
				var result = OnApiTrigger(engine, input);

				engine.AddOrUpdateScriptOutput("response_code", Convert.ToString(result.ResponseCode));
				engine.AddOrUpdateScriptOutput("response_body", result.ResponseBody);
				engine.AddOrUpdateScriptOutput("response_body_bytes", result.ResponseBodyBytes is null ? String.Empty : Convert.ToBase64String(result.ResponseBodyBytes));
				engine.AddOrUpdateScriptOutput("response_headers", JsonConvert.SerializeObject(result.ResponseHeaders.AsDictionary()));
			}
			catch (ScriptAbortException)
			{
				// Catch normal abort exceptions (engine.ExitFail or engine.ExitSuccess)
				throw; // Comment if it should be treated as a normal exit of the script.
			}
			catch (ScriptForceAbortException)
			{
				// Catch forced abort exceptions, caused via external maintenance messages.
				throw;
			}
			catch (ScriptTimeoutException)
			{
				// Catch timeout exceptions for when a script has been running for too long.
				throw;
			}
			catch (InteractiveUserDetachedException)
			{
				// Catch a user detaching from the interactive script by closing the window.
				// Only applicable for interactive scripts, can be removed for non-interactive scripts.
				throw;
			}
			catch (Exception e)
			{
				engine.ExitFail("Run|Something went wrong: " + e);
			}
		}
	}
}
