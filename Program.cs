namespace ConsoleAppBug1;

class Program
{

	static ResultType AsyncAwait<ResultType>(Func<Task<ResultType>> asyncFunc)
	{
		ResultType theResult = default!;
		Task.Run( async () => theResult = await asyncFunc()).Wait();
		return theResult;
	}

    static async Task<bool> DoSomethingAsync()
    {
        await Task.Delay(2000);
        Console.WriteLine("I do something");
        return true;
    }


    static void Main(string[] args)
    {
        Console.WriteLine("Hello World!");

        // Expected behavior.
        AsyncAwait(async () => await DoSomethingAsync());
        Task.Delay(1000).Wait();

        // Wrong behavior:
        // The compiler does not detect that DoSomethingAsync() is not awaited.
        // Thus the program will exit before DoSomethingAsync() completes
        AsyncAwait(async () => DoSomethingAsync());
        Task.Delay(1000).Wait();

        Console.WriteLine("Bye World.");
    }
}
