using Assessment;

var handler = new SocketsHttpHandler { MaxConnectionsPerServer = 50 };
var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) }; ;

var options = new ParallelOptions { MaxDegreeOfParallelism = 60 };


Words WordsObj = new Words();
HashSet<string> list = WordsObj.GetWordList();
await Parallel.ForEachAsync(list, options, async (word, ct) => {
try
{
    var response = await http.GetAsync("http://10.129.205.211/" + word.Trim('/') + "/flag.txt");

        if(response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            Console.WriteLine($"{(int)response.StatusCode}  {word}");
            Console.WriteLine(response.ToString());
        }
    }
    catch
    {

    }
});
