using System.Diagnostics;
using MusicPipeline.Results;
using MusicPipeline.Colours;
using MusicPipeline.Tools.LogEngine;
namespace MusicPipeline.Pipeline.Helpers.Execute;

public class Helper
{

	public static async Task Execute(string path, string args)
	=> await Execute(new MyPath(path), args);

	public static async Task Execute(MyPath path, string arguments)
	=> await FullExecute(path, arguments, null, null, null, null, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction)
	=> await FullExecute(path, arguments, nullFunction, null, null, null, null);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction)
	=> await FullExecute(path, arguments, null, outputFunction, null, null, null);

	public static async Task Execute(string path, string arguments, Func<Exception, Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Exception, Task> exceptionFunction)
	=> await FullExecute(path, arguments, null, null, null, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, outputFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, null, null, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, cleanExitFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction)
	=> await FullExecute(path, arguments, nullFunction, null, cleanExitFunction, null, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<Exception, Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<Exception, Task> exceptionFunction)
	=> await FullExecute(path, arguments, nullFunction, null, null, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, outputFunction, cleanExitFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, cleanExitFunction, null, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, outputFunction, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, null, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, cleanExitFunction, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction)
	=> await FullExecute(path, arguments, nullFunction, null, cleanExitFunction, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, cleanExitFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, nullFunction, null, cleanExitFunction, null, finalFunction);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, nullFunction, null, null, exceptionFunction, finalFunction);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, outputFunction, cleanExitFunction, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, cleanExitFunction, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, outputFunction, cleanExitFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, cleanExitFunction, null, finalFunction);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, outputFunction, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, null, exceptionFunction, finalFunction);

	public static async Task Execute(string path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, nullFunction, cleanExitFunction, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task> nullFunction, Func<Task> cleanExitFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, nullFunction, null, cleanExitFunction, exceptionFunction, finalFunction);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction, cleanExitFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction)
	=> await FullExecute(path, arguments, null, outputFunction, cleanExitFunction, null, null);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction)
	=> await FullExecute(path, arguments, null, outputFunction, null, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception,Task> exceptionFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction, cleanExitFunction, exceptionFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception,Task> exceptionFunction)
	=> await FullExecute(path, arguments, null, outputFunction, cleanExitFunction, exceptionFunction, null);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction, cleanExitFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, null, outputFunction, cleanExitFunction, null, finalFunction);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, null, outputFunction, null, exceptionFunction, finalFunction);

	public static async Task Execute(string path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception,Task> exceptionFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, outputFunction, cleanExitFunction, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<string, Task> outputFunction, Func<Task> cleanExitFunction, Func<Exception,Task> exceptionFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, null, outputFunction, cleanExitFunction, exceptionFunction, finalFunction);

	public static async Task Execute(string path, string arguments, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await Execute(new MyPath(path), arguments, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Exception, Task> exceptionFunction, Func<Task> finalFunction)
	=> await FullExecute(path, arguments, null, null, null, exceptionFunction, finalFunction);

	public static async Task Execute(string path, string arguments, Func<Task>? nullFunction, Func<string, Task>? outputFunction, Func<Task>? cleanExitFunction, Func<Exception, Task>? exceptionFunction, Func<Task>? finalFunction)
	=> await FullExecute(new MyPath(path), arguments, nullFunction, outputFunction, cleanExitFunction, exceptionFunction, finalFunction);

	public static async Task Execute(MyPath path, string arguments, Func<Task>? nullFunction, Func<string, Task>? outputFunction, Func<Task>? cleanExitFunction, Func<Exception, Task>? exceptionFunction, Func<Task>? finalFunction)
	=> await FullExecute(path, arguments, nullFunction, outputFunction, cleanExitFunction, exceptionFunction, finalFunction);


	public static async Task FullExecute(MyPath path, string args, Func<Task>? nullFunction, Func<string, Task>? outputFunction, Func<Task>? cleanExitFunction, Func<Exception, Task>? exceptionFunction, Func<Task>? finalFunction)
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
					await (nullFunction?.Invoke() ?? Task.CompletedTask);
					return;
				}
				while (await process.StandardOutput.ReadLineAsync() is { } line) {
					await (outputFunction?.Invoke(line) ?? Task.CompletedTask);
				}

				await process.WaitForExitAsync();
				await (cleanExitFunction?.Invoke() ?? Task.CompletedTask);
				return;
			}
		} catch (Exception ex) {
			await (exceptionFunction?.Invoke(ex) ?? Task.CompletedTask);
		} finally {
			await (finalFunction?.Invoke() ?? Task.CompletedTask);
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