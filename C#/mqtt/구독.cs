using MQTTnet;
using MQTTnet.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 구독
{
    public partial class Form1 : Form
    {
        private IMqttClient client;


        public Form1()
        {
            InitializeComponent();
        }

        // 로드
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        // 연결
        private async void button1_Click(object sender, EventArgs e)
        {
            var factory = new MqttFactory();
            client = factory.CreateMqttClient();

            client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;

            var options = new MqttClientOptionsBuilder()
            .WithTcpServer("localhost", 1883) // 외부 기기라면 내 PC의 IP 주소 입력 (예: "192.168.0.10")
            //.WithCredentials("new_pass", "alskdjfh") // ⭐️ 설정한 아이디와 비밀번호 입력
            .Build();

            await client.ConnectAsync(options);
            //textBox1.Text = "로컬 MQTT 서버 연결 성공! 메시지 대기 중...";
            textBox1.AppendText("로컬 MQTT 서버 연결 성공! 메시지 대기 중...\n");

            await client.SubscribeAsync("home/temp");

        }

        private Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            string payload = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.ToArray());
            this.Invoke(new Action(() =>
            {
                //textBox2.Text = $"[받은 메시지] {payload}";
                textBox1.AppendText("수신완료!\n");
                textBox2.AppendText($"[받은 메시지] {payload}\n");
            }));
            
            return Task.CompletedTask;
        }

        // 종료
        private async void button2_Click(object sender, EventArgs e)
        {
            if (client != null && client.IsConnected)
            {
                await client.DisconnectAsync();
                client.Dispose();
            }
        }
    }
}
