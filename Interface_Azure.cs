using System.Configuration;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;


namespace GptConversator
{
    internal class Interface_Azure
    {


        public SpeechRecognizer recognizer;

        public async Task InitAzureAsync()
        {

            string speechKey = Application.Current.Resources["Azure_ApiKey"] as string;
            string speechRegion = "westus";
           


            var config = SpeechConfig.FromSubscription(speechKey, speechRegion);
            config.SpeechRecognitionLanguage = "es-MX";


            config.SetProfanity(ProfanityOption.Raw);
            var audio = AudioConfig.FromDefaultMicrophoneInput();

            recognizer = new SpeechRecognizer(config, audio);
        }

    }
    
}
