
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

//class MAIN
//{
//    static ServerSocket socket = new ServerSocket();
//    static void Main(string[] args)
//    {
//        string ip = "127.0.0.1";
//        int port = 8081;

//        socket.Start(ip, port);
//        Console.WriteLine($"服务器已启动：{ip}:{port}。按Enter停止服务器。");
//        WorldPos pos = new WorldPos() { x = 0, y = 0, z = 0 };
//        PlayerInfo info = new PlayerInfo() { playerId = 0, Hp = 100.0f, sex = true, name = "player1", pos = pos};
//        BaseMsg msg = new PlayerMsg() { playerID = 0, playerInfo = info };
//        // 第一次等待输入（按Enter后广播）
//        Console.ReadLine();
//        socket.BroadCast(msg);
//        Console.WriteLine("广播已发送，按Enter关闭服务器。");

//        // 第二次等待输入（按Enter后关闭）
//        Console.ReadLine();
//        socket.Close();
//        Console.WriteLine("服务器已关闭。");
//    }
//}
