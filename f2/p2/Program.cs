HttpClient cnt = new HttpClient();

cnt.BaseAddress = new Uri("https://localhost:7025");

StringContent content = new StringContent("x=3&y=4",System.Text.Encoding.UTF8, "application/x-www-form-urlencoded");

HttpResponseMessage msg = cnt.PostAsync("/api/Values",content).Result;

if (msg.StatusCode == System.Net.HttpStatusCode.OK)
{
    String result = msg.Content.ReadAsStringAsync().Result;
    Console.WriteLine(result);
}