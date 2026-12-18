using System.Diagnostics.CodeAnalysis;

namespace MusicPipeline.Errors;

public class ProgramError
{
	public required string ErrorType {get; set;}
	public string? ErrorData {get; set;} // Maybe required?
	public List<string>? ErrorRaw {get; set;} // If the error is from a section of program output, the output it was gotten from.
	
	protected ProgramError() {}
	
	[SetsRequiredMembers]
	public ProgramError (string errorType, string? errorData)
	{
		ErrorType = errorType;
		ErrorData = errorData;
	}

	public override string ToString()
	{
		return $"ErrorType: {ErrorType}, ErrorData: {ErrorData}";
	}

}