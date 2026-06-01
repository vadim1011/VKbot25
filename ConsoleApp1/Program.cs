using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Collections.Concurrent;
using VkBotFramework;
using VkBotFramework.Models;

string accessToken = "vk1.a.D4CgYdoTDeNkcDCO7DdJ-Xcvx9EdMHjJTf_9Q5Z6m9W2kFvs-3hJOmpzGtwWVvJ65qLbxdHC7_Rxi16V8J-Sg8Qi1-oX8ek3kJ08zNBq224Q3SbWjLRtxegzR-ZGvTTV15eH-MEcexFyY_loI6Pmu8NYCWdhyYIUWQHKl6cik7uwDCJckTJRL_On_zL2mNUsPJF97SH0szYywaX4e25oSg";
string groupURL = "https://vk.com/club239161912";

VkBot bot = new VkBot(accessToken, groupURL);

using var httpClient = new HttpClient();
var translationCache = new ConcurrentDictionary<string, string>();
bot.OnMessageReceived += async (sender, e) => await BotOnMessageReceived(e);

Console.WriteLine("VkBot запущен");
bot.Start();

async Task BotOnMessageReceived(MessageReceivedEventArgs e)
{
    var message = e.Message.Text;
    var peerId = e.Message.PeerId;

    if (string.IsNullOrWhiteSpace(message))
        return;

    string translatedText = await TranslateText(message);

    bot.Api.Messages.Send(new VkNet.Model.RequestParams.MessagesSendParams()
    {
        Message = translatedText,
        PeerId = peerId,
      
        RandomId = Random.Shared.Next()
    });
}

async Task<string> TranslateText(string text)
{
    
    if (translationCache.TryGetValue(text, out var cached))
        return cached;

    var url = $"https://api.mymemory.translated.net/get?q={HttpUtility.UrlEncode(text)}&langpair=ru|en&quot";

    try
    {
        var response = await httpClient.GetAsync(url);
        var responseData = await response.Content.ReadAsStringAsync();

        using var jsonDoc = JsonDocument.Parse(responseData);
        var translatedText = jsonDoc.RootElement
            .GetProperty("responseData")
            .GetProperty("translatedText")
            .GetString();

        var result = translatedText ?? text;

        
        translationCache[text] = result;
        return result;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка перевода: {ex.Message}");
        return text;
    }
}