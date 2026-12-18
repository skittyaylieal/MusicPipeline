using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace MusicPipeline.Errors;

public class YTDLPError : ProgramError
{
	// IDK

	// TODO: ToString()
	private static Dictionary<string, string> Expressions = new();
	private static Dictionary<string, Match> Matches = new();
	private static Dictionary<string, Object> Values = new();

	[SetsRequiredMembers]
	public YTDLPError(List<string> logOutput)
	{
		GetErrorInfoFromOutput(logOutput);
		ErrorRaw = logOutput;
		ErrorType = (string)Values["ErrorType"];
		ErrorData = (string)Values["ErrorData"];
	}

	private string GetErrorInfoFromOutput(List<string> logOutput)
	{
		Expressions.Add("ErrorData", @"ERROR: \[youtube\] [a-zA-Z0-9_\-]+: (.*?$)");
		// Regex!
		foreach (var line in logOutput) {
			FindMatchesInLine(line);
		}
		// Now we have the Matches dictionary with the name of the match and the results of it
		// We have to handle those into values
		HandleValuesFromMatches();
		Values.Add("ErrorType", HandleErrorTypes());
		// Do the case stuff for the different error types:
		// Premium
		// Geo
		// Generic

		Console.WriteLine("TODO");
		return "TODO";
	}

	private static string HandleErrorTypes()
	{
		foreach ((var name, var val) in Values) {
			if (name == "ErrorData") {
				switch (val) {
					case "This video is only available to Music Premium members":
					return "Premium";
					case "The uploader has not made this video available in your country":
					return "Geo";
					case "Video unavailable. This video is not available":
					return "Generic";
				}
			}
		}
		return "Generic";
	}

	private static void FindMatchesInLine(string line)
	{
		foreach ((var name, var expression) in Expressions) {
			var match = Regex.Match(line, expression);
			if (match.Groups.Count > 0) 
				Matches[name] = (match);
		}
	}

		private static void HandleValuesFromMatches()
	{
		foreach ((var name, var match) in Matches) {
			var val = match.Groups[1].Value;
			switch (name) {
				default:
						Values[name] = val;
					break;
			}
		}
	}
}