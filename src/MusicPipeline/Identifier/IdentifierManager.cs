using System.Text.RegularExpressions;
//using System.Reflection;
using MusicPipeline.Metrics;
using MusicPipeline.Alerts;
namespace MusicPipeline.Songs;

public class IdentifierFile 
{
	public required Metric Metrics {get; set;}
	public required SongIdentifier[] Tracks {get; set;}
	public Alert[]? Alerts {get; set;}
}


public class IdentifierHelper
{

	/*
	[download] Downloading item 1 of 13 | Record song number in playlist

	[youtube] Extracting URL: https://music.youtube.com/watch?v=Rk59L7yVjmo | Record its link

	[MetadataParser] Parsed artist from '%(uploader)s': 'Ed Sheeran' | Record this artist

	[info] Rk59L7yVjmo: Downloading 1 format(s): 251 | Maybe record this for extra info

	[info] There are no subtitles for the requested languages | Record that no official subtitle track (I believe this means none at all, since we don't by default specify any languages)

	[info] Downloading video thumbnail 46 ... | Again, maybe record for extra info

	[info] Writing video thumbnail 46 to: C:\MusicTools\MusicPipeline\Sandbox\Sandbox_Backup\Ed Sheeran\Play\Heaven.webp | Record in extra info as temporary thumbnail file


	Deleting existing file C:\MusicTools\MusicPipeline\Sandbox\Sandbox_Backup\Ed Sheeran\Play\Heaven.m4a | Record that it overwrote it?

	[download] Destination: C:\MusicTools\MusicPipeline\Sandbox\Sandbox_Backup\Ed Sheeran\Play\Heaven.webm | Record temporary video file

	All the download info is probably reduntant

	[ExtractAudio] Destination: C:\MusicTools\MusicPipeline\Sandbox\Sandbox_Backup\Ed Sheeran\Play\Heaven.m4a | Record this, this is the file

	Now for the metadata. All this stuff is from the description of the video. So it can probably be ignored, as we will be automatically adding any metadata comments from the file

	"purl=https://www.youtube.com/watch?v=Rk59L7yVjmo" -metadata | Permenant url. If stuff like this isn't recorded in the file, record it here

	"artist=Ed Sheeran" -metadata | This was recorded earlier

	"genre=Music" -metadata | Record this in extra as the recorded genre

	"album=Play" | Should be able to get this from the path, if the path is playlist then check this. Save it in extra as Recorded Album

	-movflags +faststart "file:C:\MusicTools\MusicPipeline\Sandbox\Sandbox_Backup\Ed Sheeran\Play\Heaven.temp.m4a" | I think this is superfluous but I'm not sure

	*/


	// This needs rethinking for some way to match it in different situations

	private static Dictionary<string, string> Expressions = new();
	private static string errorPattern = @"ERROR: \[youtube\] [a-zA-Z0-9_\-]+?: (.*)";
	private static Dictionary<string, Match> Matches = new();
	private static Dictionary<string, Object> Values = new();
	
	public static SongIdentifier GetIdentifierFromYTDLPOutput(List<string> output, Func<string, Task>? debug = null)
	{
		Expressions = new();
		Matches = new();
		Values = new();
		Expressions.Add("playSongNum", @"\[download\] Downloading item (\d+) of (?:\d+)"); // Song number in playlist
		Expressions.Add("URL", @"\[youtube\] Extracting URL\: (http(?:s\:|\:)\/\/(?:music\.youtube|www\.youtube|youtube)\.co.*?\/watch(?:\/|\?v\=)[a-zA-Z0-9_\-]+)");
		Expressions.Add("Artists", @"\[MetadataParser\] Parsed artist from '.?'\: '(.)'"); // We can get artist from here because we check that it's not too long for windows.
		Expressions.Add("Title", @"\[debug\] ffmpeg command line: .*?-y -loglevel .*?-i '.*?' -map \d+ .*?-metadata title=(.*?)");
		Expressions.Add("Album", @"\[debug\] ffmpeg command line: .*?-y -loglevel .*?-i '.*?' -map \d+ .*?-metadata title=.*? -metadata date=\d+ -metadata '.*?' -metadata '.*?' -metadata '.*?' -metadata '.*?' -metadata .*? -metadata album=(.*?) -");
		//Expressions.Add(x, @"\[info\] .*?: Downloading (\d) format\(s\)\: (\d*)"); // Could be needed idk
		Expressions.Add("bool", @"\[info\] Downloading video thumbnail (?:(\d*)|(ytmusic_s5000)) \.\.\."); // Shows that it was either a youtube or high res thumbnail
		// TODO: Handle expressions
		// All the more interesting metadata needs more thought put into extracting it.
		debug = debug ?? new (async (temp) => await Task.CompletedTask);
		// Ok so
		// For each line we run another function which matches it with the possible regexes and then returns a matchCollection
		// Then somehow handle those™
		//debug("Why did I make this recursive");
		if (CheckIfError(output)) {
			return new(true);
		}
		debug("Iterating through output");
		foreach (string line in output) {
			FindMatchesInLine(line);
		}
		HandleValuesFromMatches();
		return new(
			url: (string)Values["URL"],
			artists: (List<string>)Values["Artists"],
			album: (string)Values["Album"],
			id: null,
			title: (string)Values["Title"]
		);
	}

	private static bool CheckIfError(List<string> output)
	{
		foreach (var line in output) {
			if (Regex.Match(line, errorPattern).Success) {
				return true;
			}
		}
		return false;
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
				case "Artists":
					Values[name] = new List<string>(val.Split(','));
					break;
				default:
						Values[name] = val;
					break;
			}
		}
	}
}


//SAMPLE CONTENT:

/*
$Global:CachedMetrics = @{
		masterCount  = 0; mobileCount = 0; lrcCount = 0 
		masterSize   = 0; mobileSize  = 0; alerts = @() 
		loadingState = "scanning"; tracks = @() 
}


if ($TrackDatabase.Count % 150 -eq 0) { 
		$TempFile = "$CFile.tmp"
		@{
				masterCount  = $MasterFiles.Count 
				mobileCount  = $MobileFiles.Count 
				lrcCount     = $LrcFiles.Count 
				masterSize   = [Math]::Round($MasterSize, 2) 
				mobileSize   = [Math]::Round($MobileSize, 2) 
				alerts       = @() 
				loadingState = "scanning" 
				tracks       = $TrackDatabase 
		} | ConvertTo-Json -Depth 4 | Out-File -FilePath $TempFile -Encoding utf8 -Force 
		
		Move-Item -Path $TempFile -Destination $CFile -Force
}



{
	"masterCount": 14976,
	"loadingState": "scanning",
	"mobileSize": 53.11,
	"masterSize": 162.57,
	"mobileCount": 14976,
	"tracks": [
		{
			"album": "Nina",
			"hasLrc": true,
			"title": "Nina",
			"artist": ".Feast",
			"type": "M4A",
			"isInstrumental": false,
			"id": "8dc220c4215f123926d1a30cae7d03cf",
			"sizeMb": 14.51
		},
		{
			"album": "Celeste B-Sides (Original Game Soundtrack)",
			"hasLrc": false,
			"title": "Mirror Temple (Mirror Magic Mix)",
			"artist": "2 Mello",
			"type": "M4A",
			"isInstrumental": true,
			"id": "1cf7448423b8d829fbf89740f0ca5aaa",
			"sizeMb": 12.32
		},
		……………………
		{
			"album": "So Good",
			"hasLrc": true,
			"title": "So Good (GOLDHOUSE Remix)",
			"artist": "Zara Larsson, Ty Dolla $ign",
			"type": "M4A",
			"isInstrumental": false,
			"id": "232da366ce49a7eaffe7dcc9db8a1447",
			"sizeMb": 10.47
		},
		{
			"album": "So Good",
			"hasLrc": true,
			"title": "So Good",
			"artist": "Zara Larsson, Ty Dolla $ign",
			"type": "M4A",
			"isInstrumental": false,
			"id": "691469811d599f274c347510f245ca49",
			"sizeMb": 8.06
		},
		{
			"album": "Midnight Sun： Girls Trip",
			"hasLrc": true,
			"title": "Hot & Sexy (Girls Trip)",
			"artist": "Zara Larsson, Tyla",
			"type": "M4A",
			"isInstrumental": false,
			"id": "1c1a00487295f6931a9521f91b9b07a1",
			"sizeMb": 10.51
		},
		{
			"album": "Can't Tame Her",
			"hasLrc": true,
			"title": "Can't Tame Her (VIZE Remix)",
			"artist": "Zara Larsson, VIZE",
			"type": "M4A",
			"isInstrumental": false,
			"id": "b7c2dce691fc6495ccdf8419a3c4729e",
			"sizeMb": 8.36
		},
		{
			"album": "So Good",
			"hasLrc": true,
			"title": "Sundown",
			"artist": "Zara Larsson, Wizkid",
			"type": "M4A",
			"isInstrumental": false,
			"id": "a4e42b284ba1804f90439e60790c26db",
			"sizeMb": 9.76
		},
		{
			"album": "Poster Girl",
			"hasLrc": true,
			"title": "Talk About Love",
			"artist": "Zara Larsson, Young Thug",
			"type": "M4A",
			"isInstrumental": false,
			"id": "fe395885c2cf34a5d4fd3f2659492ce9",
			"sizeMb": 10.06
		},
		{
			"album": "Talk About Love",
			"hasLrc": true,
			"title": "Talk About Love",
			"artist": "Zara Larsson, Young Thug",
			"type": "M4A",
			"isInstrumental": false,
			"id": "737699c62f9db6d9a4587ae9587b4870",
			"sizeMb": 9.93
		},
		{
			"album": "Icarus Falls",
			"hasLrc": true,
			"title": "Dusk Till Dawn (Radio Edit)",
			"artist": "ZAYN, Sia",
			"type": "M4A",
			"isInstrumental": false,
			"id": "919edc787b917743c35a27b3ded7862b",
			"sizeMb": 11.09
		}
	],
	"lrcCount": 12771,
	"alerts": [
		{
			"type": "warning",
			"fixAction": "gitpull",
			"message": "Repository Update Available: Changes pushed from Mac are ready."
		}
	]
}

*/
