using System.Diagnostics.CodeAnalysis;
using MusicPipeline.Tools.Hasher;
namespace MusicPipeline.Songs;

// TODO: toString

public class SongIdentifier
{
	public required string Title {get; set;} = "";
	public required List<string> Artists {get; set;} = new ();
	public required string Album {get; set;} = "";
	public required List<MyPath> Paths {get; set;} = new ([new()]);
	public UInt64 PermenantID {get; set;} = 0;
	public string URL {get; set;} = "";
	public required string Type {get; set;} = "";
	public List<double> SizesMB {get; set;} = new();
	public List<double> SizesCompressed {get; set;} = new();
	public string Playlist {get; set;} = "";
	public bool Instrumental {get; set;} = false;
	public bool Lyrics {get; set;} = false;
	public bool SyncedLyrics {get; set;} = false;
	public MyPath? LyricsPath {get; set;} = new("");
	public bool Lore {get; set;} = false;
	public DateTime LoreDate {get; set;} = new DateTime();

	[SetsRequiredMembers]
	public SongIdentifier(string? title = null, List<string>? artists = null,
	string? album = null, List<MyPath>? paths = null,
	UInt64? id = null, string? url = null,
	string? type = null, List<double>? sizesMB = null,
	List<double>? sizesCompressed = null, string? playlist = null,
	bool? instrumental = null, bool? lyrics = null,
	bool? syncedLyrics = null, MyPath? lyricsPath = null, bool? lore = null,
	DateTime loreDate = new DateTime())
	{
		Title = title ?? "Unknown";
		Artists = artists ?? ["Unknown"];
		Album = album ?? "Unknown";
		Paths = paths ?? new();
		PermenantID = id ?? Hasher.GetHashForSong(Title, Artists, Album);
		URL = url ?? "Unknown";
		Type = type ?? "Unknown";
		SizesMB = sizesMB ?? new();
		SizesCompressed = sizesCompressed ?? new();
		Playlist = playlist ?? "Unknown";
		Instrumental = instrumental ?? false;
		Lyrics = lyrics ?? false;
		if (Lyrics && lyricsPath != null) {
			SyncedLyrics = syncedLyrics ?? false;
			// TODO: make this code properly support different extensions and actually providing lyric paths
			if (SyncedLyrics) {
				// From LukeH https://stackoverflow.com/a/2201648/22942130
				//int index = paths[0].p.IndexOf(paths[0].Extension);
				//string cleanPath = ( index < 0)
				//	? paths[0].p
				//	: paths[0].p.Remove(index, paths[0].Extension.Length);
				//LyricsPath = lyricsPath ?? new FileInfo($"{cleanPath}.lrc"); 
				LyricsPath = new($"{lyricsPath.GetExtensionLess()}.lrc");
			}
		}
		Lore = lore ?? false;
		if (Lore) {
			LoreDate = loreDate;
		}
	}

	[SetsRequiredMembers]
	public SongIdentifier(bool Error)
	{
		Title = "ERROR";
		Artists = ["ERROR"];
		Album = "ERROR";
		Paths = [new("ERROR")];
		PermenantID = 0;
		URL = "ERROR";
		Type = "ERROR";
		SizesMB = [0.0];
		SizesCompressed = [0.0];
		Playlist = "ERROR";
		Instrumental = true;
		Lyrics = true;
		SyncedLyrics = true;
		LyricsPath = new("ERROR");
		Lore = true;
		LoreDate = new();
	}

	[SetsRequiredMembers]
	public SongIdentifier() { }

	/*
	[SetsRequiredMembers]
	public SongIdentifier(List<string> scriptOutput, string step, Func<string, Task>? debug = null)
	{
		debug = debug ?? new (async (temp) => await Task.CompletedTask);
		SongIdentifier id = this;
		switch (step) {
			case "YTDLP": 
				id = IdentifierHelper.GetIdentifierFromYTDLPOutput(scriptOutput, debug);
				break;
			// TODO: Add more cases with each step
		}
		Title = id.Title;
		Artists = id.Artists;
		Album = id.Album;
		Paths = id.Paths;
		//PermenantID = id ?? Hasher.GetHashForSong(id.Title, id.Artist, id.Album);
		// Can't get an id from the ytdlp output, if the given output can somehow get an id, the helper function should handle all that
		PermenantID = id.PermenantID;
		URL = id.URL;
		Type = id.Type;
		SizeMB = id.SizeMB;
		SizesCompressed = id.SizesCompressed;
		Playlist = id.Playlist;
		Instrumental = id.Instrumental;
		Lyrics = id.Lyrics;
		if (id.Lyrics && id.LyricsPath != null) {
			SyncedLyrics = id.SyncedLyrics;
			// TODO: make this code properly support different extensions and actually providing lyric paths
			if (SyncedLyrics) {
				// From LukeH https://stackoverflow.com/a/2201648/22942130
				LyricsPath = new($"{id.LyricsPath.GetExtensionLess()}.lrc");
			}
		}
		Lore = id.Lore;
		if (id.Lore) {
			LoreDate = id.LoreDate;
		}
	}
	*/
}