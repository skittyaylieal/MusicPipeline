using System.Text.RegularExpressions;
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
		DateTime cooldownUntil = new();
		ConcurrentQueue<SongIdentifier> bag = new(tracks);
		int currentCount = 0;
		var lyricThreads = Enumerable.Range(0, maxLyricThreads).Select(i => LyricThread(i, activeProfile, bag, () => Interlocked.Increment(ref currentCount), cooldownUntil));
		var results = await Task.WhenAll(lyricThreads);
		foreach (var result in results) {
			// Do something
		}
		return res;
	}

	private async Task<List<Result>> LyricThread(int index, Profile activeProfile, ConcurrentQueue<SongIdentifier> bag, Func<int> increment, DateTime cooldownUntil)
	{
		LogEngine l = activeProfile.LogEngine ?? new (activeProfile.DiagLogFile);
		l.UserName = "LyricThread";
		int? threadColour = null;
		// TODO make this some kind of enum shared as a threadcolouring thing
		switch (index) {
			case 0:
				threadColour = 51;    // Cyan
				break;
			case 1:
				threadColour = 201;   // Magenta
				break;
			case 2:
				threadColour = 33;   // Yellow
				break;
			case 3:
				threadColour = 135;  // Purple
				break;
			case 4:
				threadColour = 208;   // Orange
				break;
			case 5:
				threadColour = 217;   // Peach
				break;
			case 6:
				threadColour = 75;   // Sky Blue
				break;
			case 7:
				threadColour = 118;   // Bright Lime
				break;
			case 8:
				threadColour = 213;   // Orchid Pink
				break;
			case 9:
				threadColour = 37;    // Teal
				break;
			case 10:
				 threadColour = 203;  // Coral Red
				break;
			case 11:
				threadColour = 141;  // Lavender
				break;
			default:
				threadColour = null;
				break;
		}
		Func<string, Task> log = async (string msg) => await l.Out(msg, threadColour);
		//Func<string, bool, Task> log = async (string msg, bool colourFull) => await l.Out(msg, threadColour, colourFull);

		while (bag.TryDequeue(out var item)) {
			int current = increment();
			// Do stuff


			 
			// Direct translation of the powershell to aid with translating
			// TODO: EVAL IF NEEDED
			Func<MyPath, bool> IsSyncedLrc = (MyPath file) => {
				if (!file.exists)
					return false;
				try {
					var lines = File.ReadAllLines(file.p);
					var timestampMatches = lines.Count((string line) => Regex.IsMatch(line, @"\[\d{1,3}:\d{2}"));
					return timestampMatches >= 3;
				} catch {
					return false;
				}
			};


			// Shouldn't be needed but
			// Direct translation of powershell
			Func<MyPath, bool> IsRateLimitedFile = (MyPath file) => {
				if (!file.exists)
					return false;
				try {
					var content = File.ReadAllLines(file.p);
					return content.Any((string line) => Regex.IsMatch(line, @"(?i)429|too many requests|rate limit|throttled|retry-after"));
				} catch {
					return false;
				}
			};

			/*
			function Test-And-WaitCooldown ([int]$Idx) {
				while ($true) {
					$Until = $GlobalState.CooldownUntil
					$Now   = [datetime]::Now
					if ($Now -lt $Until) {
						$Remaining = [math]::Ceiling(($Until - $Now).TotalSeconds)
						Invoke-LogMsg "    [⏸️ COOLDOWN ACTIVE] Rate-limit backoff active (${Remaining}s remaining). Thread sleeping..." $Idx
						[System.Threading.Thread]::Sleep(5000)
					} else {
						break
					}
				}
			}
			*/

			Func<int, Task> TestAndWaitCooldown = async (int idx) => {
				while (true) {
					var until = cooldownUntil;
					var now = DateTime.UtcNow;
					if (now < until) {
						var remaining = Math.Ceiling((until - now).TotalSeconds);
						await log($"Cooldown active. Rate-limit active ({remaining}s remaining). Thread sleeping...");
					}
				}
			};

			// Powershell AI source:
			/*
			$TrackIndex       = $_.Index
			$FilePath         = $_.Path
			$TotalCount       = $using:TotalTracks
			$GlobalLogFile    = $using:GlobalLogFile
			$ForceFullRefresh = $using:ForceFullRefresh
			$GlobalState      = $using:GlobalState

			# Initialize helper functions ONCE per runspace session state to avoid scope bloat
			if (-not (Test-Path function:\Invoke-LogMsg)) {
				
				

				function Trigger-RateLimitCooldown ([string]$Reason, [string]$AudioPath, [string]$LrcPath, [string]$TxtPath, [int]$Idx) {
					$NewUntil = [datetime]::Now.AddSeconds(60)
					[System.Threading.Monitor]::Enter($GlobalState.SyncRoot)
					try {
						if ($NewUntil -gt $GlobalState.CooldownUntil) {
							$GlobalState.CooldownUntil = $NewUntil
							Invoke-LogMsg "    [🛑 429 / RATE LIMIT DETECTED] $Reason" $Idx
							Invoke-LogMsg "    [⏸️ GLOBAL PAUSE] Triggering 60-second API cooldown across all worker threads..." $Idx
						}
					} finally {
						[System.Threading.Monitor]::Exit($GlobalState.SyncRoot)
					}

					if (Test-Path -LiteralPath $LrcPath) { Remove-Item -LiteralPath $LrcPath -Force -ErrorAction SilentlyContinue }
					if (Test-Path -LiteralPath $TxtPath) { Remove-Item -LiteralPath $TxtPath -Force -ErrorAction SilentlyContinue }

					Invoke-LogMsg "    [🧹 TAG PURGE] Wiping embedded lyrics tags from track container..." $Idx
					$WipePython = @"
		import sys, mutagen
		from mutagen.mp4 import MP4
		from mutagen.flac import FLAC
		from mutagen.id3 import ID3

		file_path = sys.argv[1]
		try:
			audio = mutagen.File(file_path)
			if audio is not None:
				if isinstance(audio, MP4):
					if '\xa9lyr' in audio:
						del audio['\xa9lyr']
						audio.save()
				elif isinstance(audio, FLAC):
					if 'lyrics' in audio:
						del audio['lyrics']
						audio.save()
				else:
					try:
						tags = ID3(file_path)
						tags.delall('USLT')
						tags.save(file_path)
					except Exception: pass
		except Exception: pass
		"@
					[void](Invoke-ThreadNativeProcess "python" @("-", $AudioPath) -InputScript $WipePython)
				}

				

				function Get-MemorySnapshot {
					$Proc = [System.Diagnostics.Process]::GetCurrentProcess()
					try {
						$WorkingSetMB   = [math]::Round($Proc.WorkingSet64 / 1MB, 2)
						$PrivateBytesMB = [math]::Round($Proc.PrivateMemorySize64 / 1MB, 2)
						$Handles        = $Proc.HandleCount
						return "RAM (WS): ${WorkingSetMB}MB | Private: ${PrivateBytesMB}MB | Handles: $Handles"
					} finally {
						if ($null -ne $Proc) { $Proc.Dispose() }
					}
				}

				function Invoke-ThreadNativeProcess ([string]$Executable, [string[]]$ArgumentList, [string]$InputScript, [switch]$CaptureOutput) {
					$psi = [System.Diagnostics.ProcessStartInfo]::new()
					$psi.FileName               = $Executable
					$psi.RedirectStandardOutput = $true
					$psi.RedirectStandardError  = $true 
					$psi.RedirectStandardInput  = [bool]$InputScript
					$psi.UseShellExecute        = $false
					$psi.CreateNoWindow         = $true
					
					$psi.StandardOutputEncoding = [System.Text.Encoding]::UTF8
					$psi.StandardErrorEncoding  = [System.Text.Encoding]::UTF8
					$psi.EnvironmentVariables["PYTHONUNBUFFERED"] = "1"

					foreach ($arg in $ArgumentList) { $psi.ArgumentList.Add($arg) }

					$proc = $null
					$stdoutBuilder = [System.Text.StringBuilder]::new()
					$isThrottled = $false
					$ThrottleRegex = '(?i)(429|too many requests|rate limit|throttled|http error 429|429 client error|retry-after)'

					try {
						$proc = [System.Diagnostics.Process]::Start($psi)

						if ($InputScript) {
							$proc.StandardInput.Write($InputScript)
							$proc.StandardInput.Close()
						}

						while (-not $proc.HasExited) {
							[System.Threading.Thread]::Sleep(10)
							while (-not $proc.StandardOutput.EndOfStream) {
								$Line = $proc.StandardOutput.ReadLine()
								if ($Line) { 
									if ($Line -match $ThrottleRegex) { $isThrottled = $true }
									if ($CaptureOutput) { [void]$stdoutBuilder.AppendLine($Line) }
									else { Invoke-LogMsg "    [Python STDOUT] $Line" $TrackIndex }
								}
							}
							while (-not $proc.StandardError.EndOfStream) {
								$ErrLine = $proc.StandardError.ReadLine()
								if ($ErrLine) {
									if ($ErrLine -match $ThrottleRegex) { $isThrottled = $true }
									if ($ErrLine -notmatch "ConnectTimeoutError|Max retries exceeded") { 
										Invoke-LogMsg "    [Python STDERR] $ErrLine" $TrackIndex 
									}
								}
							}
						}

						while (-not $proc.StandardOutput.EndOfStream) {
							$Line = $proc.StandardOutput.ReadLine()
							if ($Line) { 
								if ($Line -match $ThrottleRegex) { $isThrottled = $true }
								if ($CaptureOutput) { [void]$stdoutBuilder.AppendLine($Line) }
								else { Invoke-LogMsg "    [Python STDOUT] $Line" $TrackIndex }
							}
						}
						while (-not $proc.StandardError.EndOfStream) {
							$ErrLine = $proc.StandardError.ReadLine()
							if ($ErrLine) { 
								if ($ErrLine -match $ThrottleRegex) { $isThrottled = $true }
								if ($ErrLine -notmatch "ConnectTimeoutError|Max retries exceeded") { 
									Invoke-LogMsg "    [Python STDERR] $ErrLine" $TrackIndex 
								}
							}
						}

						return [PSCustomObject]@{ 
							ExitCode    = $proc.ExitCode
							Output      = $stdoutBuilder.ToString()
							IsThrottled = $isThrottled
						}
					} catch {
						Invoke-LogMsg "[🛑 PROCESS PANIC] Execution failure: $_" $TrackIndex
						return [PSCustomObject]@{ ExitCode = -1; Output = ""; IsThrottled = $false }
					} finally {
						if ($null -ne $stdoutBuilder) { $stdoutBuilder.Clear(); $stdoutBuilder = $null }
						if ($null -ne $proc) {
							try { $proc.StandardInput.Close() } catch {}
							try { $proc.StandardOutput.Close() } catch {}
							try { $proc.StandardError.Close() } catch {}

							try { $proc.Close() } catch {}
							try { $proc.Dispose() } catch {}
							$proc = $null
						}
					}
				}
			}

			try {
				# TRACK PROCESSING LOGIC
				Test-And-WaitCooldown $TrackIndex

				$FileInfo = [System.IO.FileInfo]::new($FilePath)
				
				Invoke-LogMsg "[*] [$TrackIndex/$TotalCount] Evaluating: $($FileInfo.FullName)" $TrackIndex
				Invoke-LogMsg "    🔍 [MEM CHECK] $(Get-MemorySnapshot)" $TrackIndex
				
				$DirName = $FileInfo.DirectoryName
				$LrcFile = Join-Path $DirName "$($FileInfo.BaseName).lrc"
				$TxtFile = Join-Path $DirName "$($FileInfo.BaseName).txt"
				$InstFile = Join-Path $DirName "$($FileInfo.BaseName).inst"

				
				if ($ForceFullRefresh) {
					if (Test-Path -LiteralPath $LrcFile) { Remove-Item -LiteralPath $LrcFile -Force -ErrorAction SilentlyContinue }
					if (Test-Path -LiteralPath $TxtFile) { Remove-Item -LiteralPath $TxtFile -Force -ErrorAction SilentlyContinue }
				}

				if (-not $ForceFullRefresh -and (Test-Path -LiteralPath $LrcFile)) {
					if (Test-IsSyncedLrc $LrcFile) {
						Invoke-LogMsg "    [-] Valid synced .lrc companion already exists on disk. Skipping." $TrackIndex
						Invoke-LogMsg "---------------------------------------------" $TrackIndex
						return
					} else {
						Invoke-LogMsg "    [!] Existing .lrc lacks timestamps or is incomplete. Staging for re-query." $TrackIndex
						Move-Item -LiteralPath $LrcFile -Destination $TxtFile -Force
					}
				}

				# STEP 1: Metadata Extraction (With Multi-Tag Artist Fallbacks)
				$PreCheckPython = @"
		import sys, mutagen, json
		from mutagen.mp4 import MP4
		from mutagen.flac import FLAC
		from mutagen.id3 import ID3

		file_path = sys.argv[1]
		artist, title, is_inst, has_lyrics = "", "", False, False

		try:
			audio = mutagen.File(file_path)
			if audio is not None:
				if isinstance(audio, MP4):
					artist = audio.get('\xa9ART', [''])[0] if '\xa9ART' in audio else (audio.get('aART', [''])[0] if 'aART' in audio else '')
					title = audio.get('\xa9nam', [''])[0] if '\xa9nam' in audio else ''
					comment = audio.get('\xa9cmt', [''])[0].lower() if '\xa9cmt' in audio else ''
					if 'instrumental' in comment: is_inst = True
					if '\xa9lyr' in audio and audio['\xa9lyr']: has_lyrics = True

				elif isinstance(audio, FLAC):
					artist = audio.get('artist', [''])[0] or audio.get('albumartist', [''])[0]
					title = audio.get('title', [''])[0]
					lang = audio.get('language', [''])[0].lower()
					comment = audio.get('comment', [''])[0].lower()
					if lang == 'zxx' or 'instrumental' in comment: is_inst = True
					if 'lyrics' in audio and audio['lyrics']: has_lyrics = True

				elif isinstance(audio, ID3) or (audio.tags and hasattr(audio.tags, 'getall')):
					if audio.tags.getall('TPE1'): artist = audio.tags.getall('TPE1')[0].text[0]
					elif audio.tags.getall('TPE2'): artist = audio.tags.getall('TPE2')[0].text[0]
					
					if audio.tags.getall('TIT2'): title = audio.tags.getall('TIT2')[0].text[0]
					if audio.tags.getall('TLAN') and audio.tags.getall('TLAN')[0].text[0].lower() == 'zxx': is_inst = True
					for comm in audio.tags.getall('COMM'):
						if 'instrumental' in comm.text.lower(): is_inst = True
					for tag in audio.tags.getall('USLT'):
						if tag.text: has_lyrics = True

			print(json.dumps({"artist": artist, "title": title, "is_inst": is_inst, "has_lyrics": has_lyrics}))
		except Exception as e:
			print(json.dumps({"artist": "", "title": "", "is_inst": False, "has_lyrics": False, "error": str(e)}))
		"@
				
				$MetaResult  = Invoke-ThreadNativeProcess "python" @("-", $FilePath) -InputScript $PreCheckPython -CaptureOutput
				$MetaJsonRaw = $MetaResult.Output
				$Meta        = $null
				try { $Meta = $MetaJsonRaw | ConvertFrom-Json } catch {}

				if (-not $ForceFullRefresh -and $Meta.is_inst) {
					Invoke-LogMsg "    [-] Track explicitly marked as Instrumental. Skipping API engine." $TrackIndex
					# Ensure sidecar marker exists for background scanner
					if (-not (Test-Path -LiteralPath $InstFile)) {
						New-Item -Path $InstFile -ItemType File -Force | Out-Null
					}
					if (Test-Path -LiteralPath $TxtFile) { Remove-Item -LiteralPath $TxtFile -Force -ErrorAction SilentlyContinue }
					Invoke-LogMsg "---------------------------------------------" $TrackIndex
					return
				}

				$HasUnsyncedLyrics = if ($ForceFullRefresh) { $false } else { [bool]$Meta.has_lyrics }

				# STEP 2: Formulate Multi-Tier Search Queries with Path Parsing
				$ArtistTag = $Meta.artist
				$TitleTag  = $Meta.title

				# Fallback A: If Artist missing, check if Filename has "Artist - Title"
				if ([string]::IsNullOrWhiteSpace($ArtistTag) -and $FileInfo.BaseName -match '^(.+?)\s*-\s*(.+)$') {
					$PossibleArtist = $Matches[1] -replace '^\d+[\s-]*', ''
					$PossibleTitle  = $Matches[2]
					if ($PossibleArtist -and $PossibleArtist -notmatch '^\d+$') {
						$ArtistTag = $PossibleArtist.Trim()
						if ([string]::IsNullOrWhiteSpace($TitleTag)) { $TitleTag = $PossibleTitle.Trim() }
					}
				}

				# Fallback B: Infer Artist from Path Hierarchy (YT_Music_Backup/Artist/Album/Track.m4a)
				if ([string]::IsNullOrWhiteSpace($ArtistTag)) {
					$ArtistDir = if ($FileInfo.Directory.Parent) { $FileInfo.Directory.Parent.Name } else { "" }
					
					# Blacklist known roots / misdownload directories
					$IgnoredFolders = '^(uploader|playlist|YT_Music_Backup|Backup|Music|Downloads|Temp)$'
					if ($ArtistDir -and $ArtistDir -notmatch $IgnoredFolders) {
						$ArtistTag = $ArtistDir.Trim()
					}
				}

				# Fallback C: Clean Title if missing
				if ([string]::IsNullOrWhiteSpace($TitleTag)) {
					$TitleTag = ($FileInfo.BaseName -replace '^\d+[\s\.-]+', '' -replace '\s+', ' ').Trim()
				}

				$QueriesToTry = [System.Collections.Generic.List[string]]::new()

				if (-not [string]::IsNullOrWhiteSpace($ArtistTag) -and -not [string]::IsNullOrWhiteSpace($TitleTag)) {
					# Pass 1: Raw metadata query
					$RawQuery = "$ArtistTag - $TitleTag".Trim()
					$QueriesToTry.Add($RawQuery)

					# Pass 2: Cleaned normalized query
					$CleanTitle  = $TitleTag -replace '\s*[\(\[\{].*?(demo|live|remaster|pre-production|version|edit|bonus|mix|deluxe|acoustic).*?[\)\]\}]', '' -replace '\s+feat\..*', '' -replace '\s+', ' '
					$CleanArtist = $ArtistTag -replace '\s+feat\..*', ''
					$CleanQuery  = "$CleanArtist - $CleanTitle".Trim()

					if ($CleanQuery -and $CleanQuery -ne $RawQuery) {
						$QueriesToTry.Add($CleanQuery)
					}
				}

				# STRICT MULTI-TIER QUERY BUILDER
				$SafeQueries  = [System.Collections.Generic.List[string]]::new()
				$ShortQueries = [System.Collections.Generic.List[string]]::new()

				# Tier 1: Primary raw & cleaned full queries
				foreach ($q in $QueriesToTry) {
					if ($q -match '^\s*(.+?)\s+-\s+(.+?)\s*$') {
						$qArtist = $Matches[1].Trim()
						$qTitle  = $Matches[2].Trim()
						if ($qArtist.Length -ge 2 -and $qTitle.Length -ge 1 -and -not $SafeQueries.Contains($q)) {
							$SafeQueries.Add($q)
						}
					}
				}

				# Tier 2: First-artist query (split on commas)
				foreach ($q in $QueriesToTry) {
					if ($q -match '^\s*(.+?)\s+-\s+(.+?)\s*$') {
						$qArtist = $Matches[1].Trim()
						$qTitle  = $Matches[2].Trim()
						if ($qArtist.Contains(",")) {
							$FirstArtist = $qArtist.Substring(0, $qArtist.IndexOf(",")).Trim()
							$SingleArtistQuery = "$FirstArtist - $qTitle"
							if ($FirstArtist.Length -ge 2 -and -not $SafeQueries.Contains($SingleArtistQuery)) {
								$SafeQueries.Add($SingleArtistQuery)
							}
						}
					}
				}

				# Tier 3: Last Resort Shortener (for bloated names/uploaders like 'eminemuploader')
				foreach ($q in $QueriesToTry) {
					if ($q -match '^\s*(.+?)\s+-\s+(.+?)\s*$') {
						$qArtist = $Matches[1].Trim()
						$qTitle  = $Matches[2].Trim()
						if ($qArtist.Length -gt 9) {
							$ShortArtist = $qArtist.Substring(0, 9).Trim()
							$ShortQuery  = "$ShortArtist - $qTitle"
							if ($ShortArtist.Length -ge 2 -and -not $SafeQueries.Contains($ShortQuery) -and -not $ShortQueries.Contains($ShortQuery)) {
								$ShortQueries.Add($ShortQuery)
							}
						}
					}
				}

				# Append shortened last-resort queries to the very end of the queue
				foreach ($sq in $ShortQueries) {
					if (-not $SafeQueries.Contains($sq)) {
						$SafeQueries.Add($sq)
					}
				}

				if ($SafeQueries.Count -eq 0) {
					Invoke-LogMsg "    [!] 🛑 SAFETY ABORT: Could not identify a reliable Artist for this track. Aborting API queries to prevent false song matches." $TrackIndex
					Invoke-LogMsg "---------------------------------------------" $TrackIndex
					return
				}

				Invoke-LogMsg "    [*] Precision queries validated: ($($SafeQueries -join ' | '))" $TrackIndex

				# STEP 3: MusicBrainz Instrumental Check
				Test-And-WaitCooldown $TrackIndex
				$MBPython = @"
		import sys, urllib.request, json, urllib.parse, mutagen
		from mutagen.mp4 import MP4
		from mutagen.flac import FLAC
		from mutagen.id3 import ID3, COMM, TLAN

		query = sys.argv[1]
		file_path = sys.argv[2]

		def check_mb(q):
			try:
				url = "https://musicbrainz.org/ws/2/recording/?query=" + urllib.parse.quote(q) + "&fmt=json"
				req = urllib.request.Request(url, headers={'User-Agent': 'MusicPipelineLyricsEngine/1.0.0 ( filip@FILIPS_MICRO_PC )'})
				with urllib.request.urlopen(req, timeout=4) as response:
					data = json.loads(response.read().decode())
					if data.get('recordings'):
						top = data['recordings'][0]
						tags = [t.get('name', '').lower() for t in top.get('tags', [])]
						if 'instrumental' in tags: return True
						for rel in top.get('relations', []):
							for attr in rel.get('attributes', []):
								if attr.lower() == 'instrumental': return True
			except Exception: pass
			return False

		if check_mb(query):
			audio = mutagen.File(file_path)
			if audio is not None:
				if isinstance(audio, FLAC):
					audio['language'] = 'zxx'
					audio['comment'] = 'Instrumental'
					audio.save()
				elif isinstance(audio, MP4):
					audio['\xa9cmt'] = ['Instrumental']
					audio.save()
				else:
					try: tags = ID3(file_path)
					except Exception: tags = ID3()
					tags.append(TLAN(encoding=3, text=['zxx']))
					tags.add(COMM(encoding=3, lang='eng', desc='Comment', text='Instrumental'))
					tags.save(file_path)
			sys.exit(1)
		sys.exit(0)
		"@

				$MBResult = Invoke-ThreadNativeProcess "python" @("-", $SafeQueries[0], $FilePath) -InputScript $MBPython

				if ($MBResult.IsThrottled) {
					Trigger-RateLimitCooldown "MusicBrainz query triggered HTTP 429 Throttle" $FilePath $LrcFile $TxtFile $TrackIndex
					Invoke-LogMsg "---------------------------------------------" $TrackIndex
					return
				}

				if ($MBResult.ExitCode -eq 1) {
					Invoke-LogMsg "    [+] Confirmed Instrumental via MusicBrainz! Tags stamped." $TrackIndex
					if (Test-Path -LiteralPath $LrcFile) { Remove-Item -LiteralPath $LrcFile -Force -ErrorAction SilentlyContinue }
					if (Test-Path -LiteralPath $TxtFile) { Remove-Item -LiteralPath $TxtFile -Force -ErrorAction SilentlyContinue }
					# Ensure sidecar marker exists for background scanner
					if (-not (Test-Path -LiteralPath $InstFile)) {
						New-Item -Path $InstFile -ItemType File -Force | Out-Null
					}
					Invoke-LogMsg "---------------------------------------------" $TrackIndex
					return
				}

				# STEP 4: Query Lyric APIs Across Safe Queries
				$TimedProviders = @("lrclib", "musixmatch", "netease", "megalobiz")
				$LrcFound        = $false

				foreach ($QueryTarget in $SafeQueries) {
					if ($LrcFound) { break }
					Invoke-LogMsg "    [*] Initiating provider sweep for target: '$QueryTarget'" $TrackIndex

					foreach ($Provider in $TimedProviders) {
						Test-And-WaitCooldown $TrackIndex

						Invoke-LogMsg "    [*] Querying source: [$Provider]" $TrackIndex
						$LrcArgs   = @("-m", "syncedlyrics", $QueryTarget, "-o", $LrcFile, "-p", $Provider)
						$LrcResult = Invoke-ThreadNativeProcess "python" $LrcArgs
						
						# Check for 429 rate limit or invalid throttle payload in file
						if ($LrcResult.IsThrottled -or (Test-IsRateLimitedFile $LrcFile)) {
							Trigger-RateLimitCooldown "Provider [$Provider] returned 429 / Rate Limit" $FilePath $LrcFile $TxtFile $TrackIndex
							$LrcFound = $false
							Invoke-LogMsg "---------------------------------------------" $TrackIndex
							return
						}

						if (Test-Path -LiteralPath $LrcFile) {
							if (Test-IsSyncedLrc $LrcFile) {
								Invoke-LogMsg "     [+] Valid timed .lrc successfully retrieved via [$Provider]!" $TrackIndex
								if (Test-Path -LiteralPath $TxtFile) { Remove-Item -LiteralPath $TxtFile -Force -ErrorAction SilentlyContinue }
								$LrcFound = $true
								break
							} else {
								if (-not (Test-Path -LiteralPath $TxtFile)) {
									Invoke-LogMsg "     [!] [$Provider] returned unsynced/partial text. Staging as fallback..." $TrackIndex
									Move-Item -LiteralPath $LrcFile -Destination $TxtFile -Force
								} else {
									Remove-Item -LiteralPath $LrcFile -Force -ErrorAction SilentlyContinue
								}
							}
						}
					}
				}
				
				if ($LrcFound) { 
					Invoke-LogMsg "---------------------------------------------" $TrackIndex
					return 
				}

				# STEP 5: Genius Fallback Scraper (Iterates Safe Queries)
				if (-not (Test-Path -LiteralPath $TxtFile) -and -not $HasUnsyncedLyrics) {
					foreach ($QueryTarget in $SafeQueries) {
						Test-And-WaitCooldown $TrackIndex

						Invoke-LogMsg "    [!] Timed matrix missing. Scraping Genius for target: '$QueryTarget'" $TrackIndex
						$FallbackArgs   = @("-m", "syncedlyrics", $QueryTarget, "-o", $LrcFile, "-p", "genius")
						$FallbackResult = Invoke-ThreadNativeProcess "python" $FallbackArgs

						if ($FallbackResult.IsThrottled -or (Test-IsRateLimitedFile $LrcFile)) {
							Trigger-RateLimitCooldown "Genius Scraper returned 429 / Rate Limit" $FilePath $LrcFile $TxtFile $TrackIndex
							Invoke-LogMsg "---------------------------------------------" $TrackIndex
							return
						}

						if (Test-Path -LiteralPath $LrcFile) {
							Move-Item -LiteralPath $LrcFile -Destination $TxtFile -Force
							break
						}
					}
				}

				# STEP 6: Untimed Tag Embedding
				$PlainLyricsEmbedded = $false
				if (Test-Path -LiteralPath $TxtFile) {
					Invoke-LogMsg "     [+] Plain text lyrics found. Embedding into container tags..." $TrackIndex
					
					$PythonCode = @"
		import sys, os, mutagen
		from mutagen.mp4 import MP4
		from mutagen.flac import FLAC
		from mutagen.id3 import ID3, USLT

		txt_file = sys.argv[1]
		file_path = sys.argv[2]

		try:
			with open(txt_file, 'r', encoding='utf-8') as f:
				lyrics_text = f.read().strip()
			
			if lyrics_text:
				audio = mutagen.File(file_path)
				if audio is not None:
					if isinstance(audio, MP4):
						audio['\xa9lyr'] = [lyrics_text]
						audio.save()
					elif isinstance(audio, FLAC):
						audio['lyrics'] = lyrics_text
						audio.save()
					else:
						try: tags = ID3(file_path)
						except Exception: tags = ID3()
						tags.add(USLT(encoding=3, lang='eng', desc='Lyrics', text=lyrics_text))
						tags.save(file_path)
		except Exception as e:
			sys.exit(1)
		"@
					$EmbedResult = Invoke-ThreadNativeProcess "python" @("-", $TxtFile, $FilePath) -InputScript $PythonCode
					$PlainLyricsEmbedded = $true
					Remove-Item -LiteralPath $TxtFile -Force -ErrorAction SilentlyContinue
				}

				# STEP 7: Fallback Instrumental Tagging (If no lyrics found anywhere)
				if (-not $PlainLyricsEmbedded -and -not $HasUnsyncedLyrics) {
					Invoke-LogMsg "    [!] No lyrics found across any provider. Marking track as Instrumental..." $TrackIndex
					
					$InstTagPython = @"
		import sys, mutagen
		from mutagen.mp4 import MP4
		from mutagen.flac import FLAC
		from mutagen.id3 import ID3, COMM, TLAN

		file_path = sys.argv[1]
		try:
			audio = mutagen.File(file_path)
			if audio is not None:
				if isinstance(audio, FLAC):
					audio['language'] = 'zxx'
					audio['comment'] = 'Instrumental'
					audio.save()
				elif isinstance(audio, MP4):
					audio['\xa9cmt'] = ['Instrumental']
					audio.save()
				else:
					try: tags = ID3(file_path)
					except Exception: tags = ID3()
					tags.append(TLAN(encoding=3, text=['zxx']))
					tags.add(COMM(encoding=3, lang='eng', desc='Comment', text='Instrumental'))
					tags.save(file_path)
		except Exception: pass
		"@
					[void](Invoke-ThreadNativeProcess "python" @("-", $FilePath) -InputScript $InstTagPython)# Ensure sidecar marker exists for background scanner
					if (-not (Test-Path -LiteralPath $InstFile)) {
						New-Item -Path $InstFile -ItemType File -Force | Out-Null
					}
					Invoke-LogMsg "    [+] Marked as Instrumental successfully." $TrackIndex
				}

				Invoke-LogMsg "---------------------------------------------" $TrackIndex
			} finally {
				# Cleanup
			}
			*/

		}
		return new();
	}

	private async static Task<SongIdentifier> GetSongDetailsFromFile(string path)
	{
		return new();
	}
}