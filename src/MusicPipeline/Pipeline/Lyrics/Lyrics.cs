//using System.Text.RegularExpressions;
using System.Collections.Concurrent;
using MusicPipeline.Songs;
using MusicPipeline.Results;
using MusicPipeline.Profiles;
using MusicPipeline.Pipeline.Helpers.Execute;
using MusicPipeline.Colours;
using MusicPipeline.Tools.LogEngine;
namespace MusicPipeline.Pipeline;

public class Lyric
{
	public async Task<List<Result>> Lyrics()
	{
		var activeProfile = await ProfileManager.LoadActiveProfileAsync();
		MyPath backupDir = activeProfile.BackupDir;
		bool cleanSweep = activeProfile.CleanSweepLyrics;
		var songFileSearchPattern = activeProfile.SongFileSearchPattern;
		var maxLyricThreads = activeProfile.MaxLyricThreads;
		var l = activeProfile.LogEngine ?? new LogEngine(activeProfile.DiagLogFile);
		List<Result> res = new();
		l.UserName = "Lyrics";
		DateTime startTime = DateTime.UtcNow;

		await l.BuildBanner("Lyric Engine & Tag Embedder");
		await l.Out("Verifying background PYthon dependencies.");
		res.Add(await Helper.RunSilentAsync("pip", "install --upgrade syncedlyrics mutagen --quiet", "Lyrics", "DependencyHandler"));

		if (!backupDir.exists) 
			await l.Out($"[ERROR] Backup dir not found: {backupDir}", DefaultColours.Error, true);

		if (cleanSweep)
			await l.Out($"Clean sweep active, redoing all tracks. Stale local .lrc files will be deleted.");

		await l.Out($"Scanning whole database scan across {backupDir}");
		var songFiles = Directory.EnumerateFiles(backupDir.p, songFileSearchPattern);
		if (songFiles.Count() == 0) {
			await l.Out($"No audio files found across {backupDir}", DefaultColours.Warning);
			res.Add(new("LyricsHandler", false, DateTime.UtcNow - startTime, "No audio files found"));
			return res;
		}
		var tracks = new List<SongIdentifier>();
		foreach (var file in songFiles) {
			tracks.Add(await GetSongDetailsFromFile(file));
		}
		ConcurrentQueue<SongIdentifier> bag = new(tracks);
		int currentCount = 0;
		var lyricThreads = Enumerable.Range(0, maxLyricThreads).Select(i => LyricThread(i, activeProfile, bag, () => Interlocked.Increment(ref currentCount)));
		var results = await Task.WhenAll(lyricThreads);
		foreach (var result in results) {
			// Do something
		}
		return res;
	}

	private async Task<List<Result>> LyricThread(int index, Profile activeProfile, ConcurrentQueue<SongIdentifier> bag, Func<int> increment)
	{
		while (bag.TryDequeue(out var item)) {
			int current = increment();
			// Do stuff


		}
		return new();
	}

	private async static Task<SongIdentifier> GetSongDetailsFromFile(string path)
	{
		return new();
	}
}