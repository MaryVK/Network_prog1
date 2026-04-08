using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Network_prog1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                // 127.0.0.1   подключиться к самому себе 
                IPAddress ip = IPAddress.Loopback;

                // объедин. IP(где сервер) и порт(какая программа)  8080 - пайтон сервер
                IPEndPoint ep = new IPEndPoint(ip, 8080);



                // получаю URL от пользователя
                Uri uri = new Uri(txtUrl.Text);

                string request =
                       $"GET {uri.PathAndQuery} HTTP/1.1\r\n" +    // запрос главной стр
                       $"Host: 127.0.0.1\r\n" +                   // указываю сервер
                       $"Connection: close\r\n\r\n";               // закрыть соедин-е после ответа

                // создаю TCP сокет 
                using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                MessageBox.Show("Подключаюсь...");
                // подключение к серверу
                socket.Connect(ep);

                MessageBox.Show("Подключился !");

                // отправл.запрос. Текст- байты- сервер
                socket.Send(Encoding.ASCII.GetBytes(request));
                socket.Shutdown(SocketShutdown.Send);

                // буфер для хранения данных
                byte[] buffer = new byte[1024];

                // сколько байт получили
                int bytesRead;

                txtResult.Clear(); // очищаю поле перед выводом

                // чит. ответ с сервера
                while ((bytesRead = socket.Receive(buffer)) > 0)
                {
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    txtResult.AppendText(response);
                }
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Ошибка сети: " + ex.Message);
            }
        }
    }
}
