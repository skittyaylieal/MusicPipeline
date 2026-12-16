using MusicPipeline.Songs;
using MusicPipeline.Errors;
namespace MusicPipeline.Results;

public class Result
{
	// The result 
	// The time the step took
	// Any errors
	// Any processed songs and what to do with them
	public string Step;
	public bool Outcome;
	public TimeSpan Elapsed;
	public List<ProgramError>? Errors;
	public Dictionary<int, List<SongIdentifier>>? Songs; // The int is for multithreaded sections

	public Result()
	{
		Step = "";
		Outcome = false;
	}
	
	public Result(string step, bool outcome, TimeSpan elapsed, List<ProgramError> errors, Dictionary<int, List<SongIdentifier>>? songs)
	{
		Step = step;
		Outcome = outcome;
		Elapsed = elapsed;
		Errors = errors;
		Songs = songs;
	}

	public Result(string step, bool outcome, TimeSpan elapsed, List<ProgramError>? errors = null, List<SongIdentifier>? songs = null)
	{
		Step = step;
		Outcome = outcome;
		Elapsed = elapsed;
		Errors = errors ?? new();
		Songs = new(); 
		Songs.Append(new KeyValuePair<int, List<SongIdentifier>>(0, songs ??  new())); // There's got to be a way to just init the dictionary with these values, but for some reason it's not working
	}

	public Result(string step, bool outcome, TimeSpan elapsed, ProgramError error, Dictionary<int, List<SongIdentifier>>? songs)
	{
		Step = step;
		Outcome = outcome;
		Elapsed = elapsed;
		Errors = new List<ProgramError>([error]);
		Songs = songs;
	}

	public Result(string step, bool outcome, TimeSpan elapsed, string error, Dictionary<int, List<SongIdentifier>>? songs)
	{
		Step = step;
		Outcome = outcome;
		Elapsed = elapsed;
		Errors = new List<ProgramError>([new(step, error)]);
		Songs = songs;
	}

	public Result(string step, bool outcome, TimeSpan elapsed, string? error = null, List<SongIdentifier>? songs = null)
	{
		Step = step;
		Outcome = outcome;
		Elapsed = elapsed;
		Errors = new List<ProgramError> ([new ProgramError(step, error)]);
		Songs = new(); 
		Songs.Append(new KeyValuePair<int, List<SongIdentifier>>(0, songs ??  new())); // There's got to be a way to just init the dictionary with these values, but for some reason it's not working
	}

	public Result(string step, TimeSpan elapsed, string error, Dictionary<int, List<SongIdentifier>>? songs = null)
	{
		Step = step;
		Outcome = false;
		Elapsed = elapsed;
		Errors = new List<ProgramError>([new(step, error)]);
		Songs = songs;
	}

	public Result(string step, bool outcome, TimeSpan elapsed)
	{
		Step = step;
		Outcome = outcome;
		Elapsed = elapsed;
		Errors = null;
		Songs = null;
	}

	public Result(string step, TimeSpan elapsed)
	{
		Step = step;
		Outcome = true;
		Elapsed = elapsed;
		Errors = null;
		Songs = null;
	}

	public Result(string step, TimeSpan elapsed, List<ProgramError> errors)
	{
		Step = step;
		Outcome = false;
		Errors = errors;
		Songs = null;
	}
}