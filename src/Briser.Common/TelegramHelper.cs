using Telegram.Bot;
using Telegram.Bot.Types;

namespace Briser.Common
{
    public class TelegramHelper
    {
        private readonly TelegramBotClient _botClient;
        private readonly string _chatId;

        public TelegramHelper(string token, string chatId)
        {
            _botClient = new TelegramBotClient(token);
            _chatId = chatId;
        }

        public async Task SendMessageAsync(string message)
        {
            if (string.IsNullOrEmpty(_chatId)) return;
            try
            {
                await _botClient.SendTextMessageAsync(_chatId, message);
            }
            catch
            {
                // Ignore errors (network, invalid token) to avoid crashing service
            }
        }

        public async Task SendPhotoAsync(string filePath, string caption = "")
        {
            if (string.IsNullOrEmpty(_chatId) || !System.IO.File.Exists(filePath)) return;
            try
            {
                using (var stream = System.IO.File.OpenRead(filePath))
                {
                    await _botClient.SendPhotoAsync(_chatId, InputFile.FromStream(stream, Path.GetFileName(filePath)), caption: caption);
                }
            }
            catch
            {
                // Ignore errors
            }
        }
    }
}
