using System.Configuration;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using KokoroSharp;
using KokoroSharp.Core;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;


namespace GptConversator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private Interface_Azure azure= new Interface_Azure();
        private Open_Ai openAi = new Open_Ai();

        private string? cached_msg;

        KokoroTTS tts = KokoroTTS.LoadModel();
        KokoroVoice heartVoice = KokoroVoiceManager.GetVoice("ef_dora");

        public MainWindow()
        {
            
            InitializeComponent();
           
        }


        private async Task funcion_azure() {
            if (azure.recognizer == null)
            {
                await azure.InitAzureAsync();

               
            }

            await azure.recognizer.StartContinuousRecognitionAsync();

            Dispatcher.Invoke(() =>
            {
                Main_Label.Content = "🎤 Escuchando...";

            });
            
        }

        private void btn_click(object sender, MouseButtonEventArgs e)
        {

            funcion_azure();

        }

        private async void btn_soltar(object sender, MouseButtonEventArgs e)
        {
            if (azure.recognizer != null)
            {
                await azure.recognizer.StopContinuousRecognitionAsync();
                Main_Label.Content = "⏹ Detenido";
            }


            azure.recognizer.Recognized += async (s, ev) =>
            {
                if (ev.Result.Reason == ResultReason.RecognizedSpeech)
                {
                    Dispatcher.Invoke(() =>
                    {
                        msg_txt.Content = ev.Result.Text;

                    });

                    cached_msg = ev.Result.Text;


                    Dispatcher.Invoke(() =>
                    {
                        msg_txt.Content = cached_msg;

                    });

                }
                else {
                    msg_txt.Content = "No se detecto ningun sonido coherente.";

                }
            };
        }

        private async void Enviar_Click(object sender, RoutedEventArgs e)
        {
            if (cached_msg != null)
            {

                Dispatcher.Invoke(() =>
                {
                    Main_Label.Content = "⏹ Pensando";

                });

                var respuesta = await openAi.MensajeAsync(cached_msg);

                tts.SpeakFast(respuesta, heartVoice);


                Dispatcher.Invoke(() =>
                {
                    msg_txt.Content = respuesta;
                    Main_Label.Content = "✅ Listo";
                });


                cached_msg = null;
            }
        }
    }

}
