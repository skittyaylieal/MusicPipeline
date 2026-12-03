using System.Diagnostics;
using MusicPipeline.Results;
using MusicPipeline.Colours;
using MusicPipeline.Tools.LogEngine;
namespace MusicPipeline.Pipeline.Helpers.Execute;

public class Helper
{

	public static async Task<Process?> Execute(string path, string args)
	=> await Execute(new MyPath(path), args);

	public static async Task<Process?> Execute(MyPath path, string arguments)
	{
		ProcessStartInfo startInfo = new ProcessStartInfo {
			CreateNoWindow = true,
			UseShellExecute = false,
			FileName = path.p,
			WindowStyle = ProcessWindowStyle.Hidden,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = System.Text.Encoding.UTF8,
			StandardErrorEncoding = System.Text.Encoding.UTF8,
			Arguments = $"{arguments}",
		};
		startInfo.Environment["PYTHONUTF8"] = "1";
		startInfo.Environment["PYTHONIOENCODING"] = "utf-8";

		return Process.Start(startInfo);
	}

	public static async Task FullExecute(MyPath path, string args, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	{
		var startInfo = new ProcessStartInfo {
			CreateNoWindow = true,
			UseShellExecute = false,
			FileName = path.p,
			WindowStyle = ProcessWindowStyle.Hidden,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = System.Text.Encoding.UTF8,
			StandardErrorEncoding = System.Text.Encoding.UTF8,
			Arguments = $"{args}",
		};
		startInfo.Environment["PYTHONUTF8"] = "1";
		startInfo.Environment["PYTHONIOENCODING"] = "utf-8";


		try 
		{
			using (var process = Process.Start(startInfo)) {
				if (process is null) {
					await nullFunction();
					return;
				}
				while (await process.StandardOutput.ReadLineAsync() is { } line) {
					await outputFunction(line);
				}

				await process.WaitForExitAsync();
				await cleanExitFunction();
				return;
			}
		} catch (Exception ex) {
			await exceptionFunction(ex);
		} finally {
			await finalFunction();
		}
	}

	public static async Task<Result> RunSilentAsync(string path, string args, string user, string procName)
	=> await RunSilentAsync(new MyPath(path), args, user, procName);

	public static async Task<Result> RunSilentAsync(MyPath path, string arguments, string user, string procName)
	{
		DateTime start = DateTime.UtcNow;
		ProcessStartInfo startInfo = new ProcessStartInfo {
			CreateNoWindow = true,
			UseShellExecute = false,
			FileName = path.p,
			WindowStyle = ProcessWindowStyle.Hidden,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = System.Text.Encoding.UTF8,
			StandardErrorEncoding = System.Text.Encoding.UTF8,
			Arguments = $"{arguments}",
		};
		startInfo.Environment["PYTHONUTF8"] = "1";
		startInfo.Environment["PYTHONIOENCODING"] = "utf-8";

		Process? proc = Process.Start(startInfo);
		try
		{
			using (proc)
			{
				if (proc is null) {
					DateTime endError = DateTime.UtcNow;
					TimeSpan elapsedError = endError - start;
					return new Result(user, false, elapsedError, $"{procName} is Null");
				}
				/*
				string? currentLine;
				while (!((currentLine = (await proc.StandardOutput.ReadLineAsync())) == null)) {
					if (currentLine != null) {
						await l.Out(currentLine);
					}
				}
				*/

				await proc.WaitForExitAsync();
				DateTime end = DateTime.UtcNow;
				TimeSpan elapsed = end - start;
				return new Result(user, true, elapsed);
			}
		}
		catch (System.ComponentModel.Win32Exception ex)
		{
			DateTime end = DateTime.UtcNow;
			TimeSpan elapsed = end - start;
			return new Result(user, false, elapsed, ex.Message);
		}
	}

}