using OpenAI;
using OpenAI.Chat;
using System.Windows;

namespace GptConversator
{
    internal class Open_Ai
    {
        private string prefix = "No escribas mas de 10 palabras.";

        public async Task<string> MensajeAsync(string msg)
        {
            string apiKey = Application.Current.Resources["OpenAI_ApiKey"] as string;

            var client = new OpenAIClient(apiKey);
            var chat = client.GetChatClient("gpt-4o-mini"); // modelo actual

            var response = await chat.CompleteChatAsync(
                new ChatMessage[]
                {
                    new SystemChatMessage(prefix),
                    new UserChatMessage(msg)
                }
            );

            return response.Value.Content[0].Text;
        }
    }
}
