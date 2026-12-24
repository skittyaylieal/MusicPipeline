namespace MusicPipeline.Colours;

public static class DefaultColours
{
	public const int Error = 203;
	public const int Success = 76;
	public const int Debug = 145;
	public const int Warning = 220;
	public const int Cookies = 112;
	public const int System = 230;
	public const int Orchestrator = 213;
	public const int LibraryScanner = 177;
	public const int StepHandler = 77;
	public const int Downloader = 121;
	public const int Parser = 213;
	public const int SafetyChecker = 24;
	public const int Date = 251; // Should be different from all other colours as it's used for logging the current date to the file
	public static Dictionary<int, int> Threads = new (
	[new (1,  51), // Cyan
	 new (2,  201),// Magenta
	 new (3,  214),// Chinese Yellow
	 new (4,  135),// Purple
	 new (5,  208),// Orange
	 new (6,  217),// Peach
	 new (7,  75), // Sky Blue
	 new (8,  118),// Bright Lime
	 new (9,  213),// Orchid Pink
	 new (10, 37), // Teal
	 new (11, 203),// Coral Red
	 new (12, 141),// Lavender
	 new (13, 41), // Malachite
	 new (14, 162),// Mexican Pink
	 new (15, 33), // Azure Blue
	 new (16, 28)  // Forest Green
	 ]
	);
}
