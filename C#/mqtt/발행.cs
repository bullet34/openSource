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

namespace 발행
{
    public partial class Form1 : Form
    {
        private IMqttClient client;
        int count = 0;


        public Form1()
        {
            InitializeComponent();
        }

        // 로드
        private async void Form1_Load(object sender, EventArgs e)
        {
            var factory = new MqttFactory();
            client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
            .WithTcpServer("localhost", 1883)
            //.WithCredentials("new_pass", "asd123") // ⭐️ 설정한 아이디와 비밀번호 입력
            .Build();

            await client.ConnectAsync(options);
            textBox1.Text = "발행자 연결 성공";
            
        }

        // 전송
        private async void button1_Click(object sender, EventArgs e)
        {
            string messageStr = $"현재 온도: {count}°C 입니다.\n";
            count++;

            // 전송할 메시지 객체 생성
            var message = new MqttApplicationMessageBuilder()
                .WithTopic("home/temp") // 보낼 토픽 이름
                .WithPayload(Encoding.UTF8.GetBytes(messageStr)) // 보낼 내용 (바이트로 변환)
                .Build();

            // 서버로 메시지 전송
            await client.PublishAsync(message);
            textBox2.Text = $"[메시지 전송 완료] {messageStr}\n";

        }

        // 종료
        private void button2_Click(object sender, EventArgs e)
        {
            client.Dispose();
        }
    }
}
