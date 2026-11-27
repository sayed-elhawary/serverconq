using KhaledMohamed.Database;
using KhaledMohamed.Network;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using MeGo.Sockets.Server.AuthServer;
using MeGo.Protection;
using LoaderServer.Sockets.Server;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KhaledMohamed.Protection
{
    public class SystemBannedAccount
    {
        public static SafeDictionary<uint, Client> BannedPoll = new SafeDictionary<uint, Client>();
        public class Client
        {
            public uint UID;
            public string Name;
            public uint Hours;
            public long StartBan;
            public string Reason = "";
        }
        public static void AddBan(uint UID, string name, uint Hours, string Reason = "")
        {
            if (UID == 0) return;
            Client msg = new Client();
            msg.UID = UID;
            msg.Hours = Hours;
            msg.Name = name;
            msg.StartBan = DateTime.Now.Ticks;
            msg.Reason = Reason;
            if (!BannedPoll.ContainsKey(msg.UID))
            {
                BannedPoll.Add(msg.UID, msg);
                using (var cmd = new MySqlCommand(MySqlCommandType.INSERT))
                    cmd.Insert("banned").Insert("UID", msg.UID)
                    .Insert("Hours", msg.Hours)
                    .Insert("StartBan", msg.StartBan)
                    .Insert("Name", msg.Name)
                    .Insert("Reason", msg.Reason).Execute();
            }

        }
        public static void RemoveBan(uint UID)
        {
            if (BannedPoll.ContainsKey(UID))
            {
                BannedPoll.Remove(UID);
            }
        }
        public static void RemoveBan(string name)
        {
            uint UID = 0;
            foreach (var obj in BannedPoll.Values)
            {
                if (obj.Name == name)
                {
                    UID = obj.UID;
                    break;
                }
            }
            if (UID != 0)
                RemoveBan(UID);
        }
     /*   public static bool IsBanned(uint UID, out string Messaj)
        {
            Load();
            if (BannedPoll.ContainsKey(UID))
            {
                var msg = BannedPoll[UID];
                if (DateTime.FromBinary(msg.StartBan).AddHours(msg.Hours) < DateTime.Now)
                {
                    BannedPoll.Remove(msg.UID);
                    using (var cmd = new MySqlCommand(MySqlCommandType.DELETE))
                        cmd.Delete("banned", "UID", msg.UID).Execute();
                }
                else
                {
                    DateTime receiveban = DateTime.FromBinary(msg.StartBan);
                    DateTime TimerBan = receiveban.AddHours(msg.Hours);
                    TimeSpan time = TimeSpan.FromTicks(TimerBan.Ticks) - TimeSpan.FromTicks(DateTime.Now.Ticks);
                    Messaj = "You are banned for " + (time.Hours /*+ 1*//*) + "hours and" + time.Seconds + " Seconds [until " + TimerBan.ToString("HH:mm MM/dd/yyyy") + "]. Reason: " + msg.Reason;
                    return true;
                }
            }
            Messaj = "";
            return false;
        }
        */
        
        public static void Load()
        {
            using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("banned"))
            using (var reader = cmd.CreateReader())
            {
                BannedPoll.Clear();
                while (reader.Read())
                {
                    Client msg = new Client();
                    msg.UID = reader.ReadUInt32("UID");
                    msg.Hours = reader.ReadUInt32("Hours");
                    msg.StartBan = reader.ReadInt64("StartBan");
                    msg.Name = reader.ReadString("Name");
                    msg.Reason = reader.ReadString("Reason");
                    BannedPoll.Add(msg.UID, msg);
                }
            }
        }
        
    }
    public class LoaderProgram
    {
        public delegate bool BufferEvent(LoaderClient client, LoaderPacket Packet);

        public static Dictionary<int, string> CLientsPass = new Dictionary<int, string>();
        public LoaderProgram.BufferEvent OnReceive = new LoaderProgram.BufferEvent(LoaderProgram.buff);

        private Socket listener;

        public static ManualResetEvent allDone = new ManualResetEvent(false);
        public static void Init()
        {
            MeGo.All.AllSystem.CreateLogginKey();
            LoaderProgram soc = new LoaderProgram(6666, HandleLoaderProgram);
            Console.WriteLine("Listening on port : " + 6666);
        }
        private static bool buff(LoaderClient client, LoaderPacket Packet)
        {
            return true;
        }
        public static int strcmp(string name, string name2)
        {
            if (name == name2)
                return 0;
            return 1;
        }

        private static bool HandleLoaderProgram(LoaderClient client, LoaderPacket Packet)
        {
            IPEndPoint IpEndPoint = client.workSocket.RemoteEndPoint as IPEndPoint;
            switch (Packet.ID)
            {
                case PacketType.LoginKey:
                    {
                        byte[] LogginKeydata = new byte[16];
                        var Offset = 0;
                        for (int x = 0; x < MeGo.All.AllSystem.LogginKey.Length; x++)
                        {
                            Writer.WriteByte(Convert.ToByte(MeGo.All.AllSystem.LogginKey[x]), Offset, LogginKeydata);
                            Offset++;
                        }
                        client.SendLoginKey(LogginKeydata);
                        break;
                    }

                case PacketType.SEND_USERNAME_PASSWORD:
                    {
                        client.SendLoginKey(new byte[] { 0 });
                        break;
                    }
                case PacketType.SEND_ALL_PROCESS:
                    {
                        var dt = DateTime.Now;
                        string date = dt.Month + "-" + dt.Day + "//";
                        if (!Directory.Exists(Application.StartupPath + Constants.LoaderPrograms))
                            Directory.CreateDirectory(Application.StartupPath + "\\" + Constants.LoaderPrograms);
                        if (!Directory.Exists(Application.StartupPath + "\\" + Constants.LoaderPrograms + date))
                            Directory.CreateDirectory(Application.StartupPath + "\\" + Constants.LoaderPrograms + date);
                        if (!Directory.Exists(Application.StartupPath + "\\" + Constants.LoaderPrograms + date + IpEndPoint.Address.ToString()))
                            Directory.CreateDirectory(Application.StartupPath + "\\" + Constants.LoaderPrograms + date + IpEndPoint.Address.ToString());
                        string fullPath = Application.StartupPath + "\\" + Constants.LoaderPrograms + date + IpEndPoint.Address.ToString() + "\\";
                        string date2 = dt.Hour + "-" + dt.Minute;
                        List<string> Lines = new List<string>();
                        foreach (var user in Kernel.GamePool.Values)
                        {
                            if (user.Socket.IP == IpEndPoint.Address.ToString())
                            {
                                Lines.Add("----Account Data----");
                                Lines.Add("----UserName: " + user.Account.Username + " ----");
                                Lines.Add("----UserIP: " + user.Socket.IP + " ----");
                                Lines.Add("----AccountName: " + user.Entity.Name + " ----");
                                Lines.Add("");
                                Lines.Add("----Programs----");
                                Lines.Add("");
                                foreach (var prog in client.ProcessNames)
                                {
                                    Lines.Add("----" + prog + "----");
                                    Lines.Add("");
                                }
                            }
                        }
                        File.WriteAllLines(fullPath + date2 + ".txt", Lines.ToArray());
                        foreach (var prog in client.ProcessNames)
                        {
                            string program = prog;
                            string name2 = program;
                            if (program.Contains("2B63404B5270BCD86D07F14A122E8683") || program.Contains("52980D5E500BD3582E5D490974C61D49") || program.Contains("SupWay*64.exe") || program.Contains("SupWay*32.exe") || program.Contains("SupWay*64") || program.Contains("SupWay*32") || program.Contains("SuPWay V1.2") || program.Contains("Conquer_SP") || program.Contains("Hacker ConquerLords And Others Game") || program.Contains("Hacker Conquer  private server v2") || program.Contains("Hacker Conquer  private server v1") || program.Contains("SuPWay V1.0.0.0") || program.Contains("Clickster v1.1 by N3W8Y!!!") || program.Contains("wtfast") || program.Contains("Auto Keyboard by MurGee") || program.Contains("Auto HP-MR^MAX") || program.Contains("Hotkeyright") || program.Contains("Hotkeyright.exe") || program.Contains("Hotkey right.exe") || program.Contains("AuTo Clicker By Bishoy") || program.Contains("Seth@WiiPlaza's Clicker") || program.Contains("Process Hacker") || program.Contains("Process Hacker") || program.Contains("ArcherBuddy1.0.by.compuboy.exe") || program.Contains("Mohamed Max.exe") || program.Contains("MohamedMax.exe") || program.Contains("ProcessHacker.exe") || program.Contains("am741.exe") || program.Contains("Le Bot") || program.Contains("AutoKeyboardForGames.exe") || program.Contains("AutoKeyboard.exe") || program.Contains("MouseAndKeyboardRecorder.exe") || program.Contains("Mouse") && program.Contains("Recorder") || program.Contains("Cheat Engine") || program.Contains("cheatengine") || program.Contains("AutoClick") || program.Contains("Auto Click") || program.Contains("Auto_Click") || program.Contains("Auto") && program.Contains("Click") || program.Contains("Aimbot") || program.Contains("right") || program.Contains("Aim") && program.Contains("bot") || program.Contains("COBot") || program.Contains("Auto HP-MR^MAX") || program.Contains("F2") || program.Contains("Random Mouse Clicker by MurGee.com") || program.Contains("right.exe.dat") || program.Contains("right.exe.dat (32 bit)") || program.Contains("right.exe"))
                            {
                                foreach (var user in Kernel.GamePool.Values)
                                {
                                    if (user.Socket.IP == IpEndPoint.Address.ToString())
                                    {
                                        uint BanHours = 0;
                                        if (user.BanCount == 0)
                                            BanHours = 1 * 1;
                                        else if (user.BanCount == 1)
                                            BanHours = 1 * 1;
                                        else if (user.BanCount == 2)
                                            BanHours = 1 * 1;
                                        else
                                            BanHours = 1 * 1;
                                        ++user.BanCount;
                                        SystemBannedAccount.AddBan(user.Entity.UID, user.Entity.Name, BanHours, program);
                                        Kernel.SendWorldMessage(new Network.GamePackets.Message(user.Entity.Name + " got banned for " + (object)(BanHours / 23U) + " days, because was found using programs that are illegal in game (" + program + ").", System.Drawing.Color.Red, Network.GamePackets.Message.Talk));
                                        user.Disconnect(true);
                                        client.Disconnect();
                                        LoaderClient.CLients.Remove(client);
                                        Console.WriteLine(user.Entity.Name + " <---- was banned " + program);
                                    }
                                }
                            }
                            else if (strcmp("SuPWay.exe", name2) == 0 || strcmp("Speed Gear v7.1.exe", name2) == 0 || strcmp("Hotkeyright.exe", name2) == 0 || strcmp("Hotkey right.exe", name2) == 0 || strcmp("Clicker right", name2) == 0 || strcmp("AuToClicker By Bishoy.exe", name2) == 0 || strcmp("Seths Tickle Spammer.exe", name2) == 0 || strcmp("Process Hacker.exe", name2) == 0 || strcmp("Random Mouse Clicker.exe", name2) == 0 || strcmp("AutoClicker.exe", name2) == 0 || strcmp("AMC.exe", name2) == 0 || strcmp("COELSE.exe", name2) == 0 || strcmp("co2latro.exe", name2) == 0 || strcmp("auto hunter.exe", name2) == 0 || strcmp("Auto miner.exe", name2) == 0 || strcmp("Aimbot.exe", name2) == 0 || strcmp("Auto potter.exe", name2) == 0 || strcmp("CoGenius.exe", name2) == 0 || strcmp("Melee.exe", name2) == 0 || strcmp("GCO~Next.exe", name2) == 0 || strcmp("Co~nex.exe", name2) == 0 || strcmp("hooker.exe", name2) == 0 || strcmp("winject.exe", name2) == 0 || strcmp("COoperative.exe", name2) == 0 || strcmp("AmcEngine.exe", name2) == 0 || strcmp("GSAutoClicker.exe", name2) == 0 || strcmp("AutoClicker vs2.exe", name2) == 0 || strcmp("cheatengine-x86_64.exe", name2) == 0 || strcmp("cheatengine-i386.exe", name2) == 0 || strcmp("Cheat Engine.exe", name2) == 0 || strcmp("Conquer Clickyr.exe", name2) == 0 || strcmp("Clicky.exe", name2) == 0 || strcmp("Klick0r.exe", name2) == 0 || strcmp("TinyTask.exe", name2) == 0 || strcmp("ReMouse.exe", name2) == 0 || strcmp("multidades1.0.exe", name2) == 0 || strcmp("AutoClickExtreme6.exe", name2) == 0 || strcmp("AutoClickLil.exe", name2) == 0 || strcmp("Autosofter Auto Mouse Clicker1.7.exe", name2) == 0 || strcmp("ConquerClickerZ.exe", name2) == 0 || strcmp("Ghost Mouse Auto Clicker.exe", name2) == 0 || strcmp("QoProxy.exe", name2) == 0 || strcmp("AutoClicker3.4.1.exe", name2) == 0 || strcmp("AimBot-Carniato.exe", name2) == 0 || strcmp("AutoClicker2.4.exe", name2) == 0 || strcmp("Autosofted Mouse Clicker 1.5.exe", name2) == 0 || strcmp("Rotation Pilot.exe", name2) == 0 || strcmp("Clicker.exe", name2) == 0 || strcmp("AutoClicker v2.4.exe", name2) == 0 || strcmp("Clicker.exe", name2) == 0 || strcmp("Conquer Clicky 2.0.exe", name2) == 0 || strcmp("5792 Tools.exe", name2) == 0 || strcmp("Alalawi9.exe", name2) == 0 || strcmp("Win32 Cabinet Self-Extractor.exe", name2) == 0 || strcmp("Conquer Effect Remover.exe", name2) == 0 || strcmp("AutoClickTG 1.1.exe", name2) == 0 || strcmp("GameHackerPM COBot.exe", name2) == 0 || strcmp("Tam.exe", name2) == 0 || strcmp("My Clicker 3.exe", name2) == 0 || strcmp("Auto-Pot.exe", name2) == 0 || strcmp("AutoClicker v2.exe", name2) == 0 || strcmp("simpleclicker.exe", name2) == 0 || strcmp("CoAuto.exe", name2) == 0 || strcmp("PixelBot.exe", name2) == 0 || strcmp("ASLCtJ v3.5.exe", name2) == 0 || strcmp("ArcherBuddy1.0.exe", name2) == 0 || strcmp("Lazy for the win!.exe", name2) == 0 || strcmp("Clickster.exe", name2) == 0 || strcmp("CoClick.exe", name2) == 0 || strcmp("Conquer Clicky.exe", name2) == 0 || strcmp("Hacer Conquer online Arbic 2014 v7.exe", name2) == 0 || strcmp("Speed Gear Setup.exe", name2) == 0 || strcmp("ItemType Modder.exe", name2) == 0 || strcmp("CoGenius.exe", name2) == 0 || strcmp("COELSE.exe", name2) == 0 || strcmp("ConquerAI.exe", name2) == 0 || strcmp("UnionTeamsInjector.exe", name2) == 0 || strcmp("CoAimbot.exe", name2) == 0 || strcmp("COHelper.exe", name2) == 0 || strcmp("ColourBot.exe", name2) == 0 || strcmp("Conquer Online.exe", name2) == 0 || strcmp("line.exe", name2) == 0 || strcmp("x to donate2.exe", name2) == 0 || strcmp("CO-Hack.exe", name2) == 0 || strcmp("LineOptv2.exe", name2) == 0 || strcmp("CheatEngine.exe", name2) == 0 || strcmp("Jtbit.exe", name2) == 0 || strcmp("MacroRecorder.exe", name2) == 0 || strcmp("AutoClickerV2.exe", name2) == 0 || strcmp("Vico.exe", name2) == 0 || strcmp("Mouse Recorder Pro.exe", name2) == 0 || strcmp("Mouse Recorder Pro2.exe", name2) == 0 || strcmp("netcutAddProgram.exe", name2) == 0 || strcmp("RedAlert.exe", name2) == 0 || strcmp("Speed up  F1 to F10 Conquer English2.exe", name2) == 0 || strcmp("Speed up  F1 to F10 Conquer Arabic1.exe", name2) == 0 || strcmp("F1.exe", name2) == 0 || strcmp("F1-F2.exe", name2) == 0 || strcmp("F2.exe", name2) == 0 || strcmp("right.exe", name2) == 0 || strcmp("right.exe.dat", name2) == 0 || strcmp("right", name2) == 0 || strcmp("ConquerClicker.exe", name2) == 0 || strcmp("Toix Fog lvler BACKGROUN.exe", name2) == 0 || strcmp("x-mouse-button-control-2-17.exe", name2) == 0 || strcmp("Free Mouse Auto Clicker 3 8 2.exe", name2) == 0 || strcmp("Random Mouse clicker 2018.exe", name2) == 0 || strcmp("Ghost Mouse Auto Clicker 4.0.1.exe", name2) == 0 || strcmp("Free Mouse Auto Clicker 3.8.3.exe", name2) == 0)
                            {
                                foreach (var user in Kernel.GamePool.Values)
                                {
                                    if (user.Socket.IP == IpEndPoint.Address.ToString())
                                    {
                                        uint BanHours = 0;
                                        if (user.BanCount == 0)
                                            BanHours = 1 * 1;
                                        else if (user.BanCount == 1)
                                            BanHours = 1 * 1;
                                        else if (user.BanCount == 2)
                                            BanHours = 1 * 1;
                                        else
                                            BanHours = 1 * 1;
                                        ++user.BanCount;
                                        SystemBannedAccount.AddBan(user.Entity.UID, user.Entity.Name, BanHours, program);
                                        Kernel.SendWorldMessage(new Network.GamePackets.Message(user.Entity.Name + " got banned for " + (object)(BanHours / 23U) + " days, because was found using programs that are illegal in game (" + program + ").", System.Drawing.Color.Red, Network.GamePackets.Message.Talk));
                                        user.Disconnect(true);
                                        client.Disconnect();
                                        LoaderClient.CLients.Remove(client);
                                        Console.WriteLine(user.Entity.Name + " <---- was banned " + program);
                                    }
                                }
                            }
                        }
                        break;
                    }
            }
            return true;
        }
        public LoaderProgram(int Port, LoaderProgram.BufferEvent even)
        {
            this.OnReceive = even;
            this.listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                this.listener.Bind(new IPEndPoint(IPAddress.Any, Port));
                this.listener.Listen(500);
                Task.Factory.StartNew(delegate
                {
                    this.Accpet();
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
        private void Accpet()
        {
            while (true)
            {
                LoaderProgram.allDone.Reset();
                this.listener.BeginAccept(new AsyncCallback(this.AcceptCallback), this.listener);
                LoaderProgram.allDone.WaitOne();
            }
        }
        private void AcceptCallback(IAsyncResult ar)
        {
            LoaderProgram.allDone.Set();
            Socket socket = (Socket)ar.AsyncState;
            Socket socket2 = socket.EndAccept(ar);
            LoaderClient client = new LoaderClient();
            client.workSocket = socket2;
            socket2.BeginReceive(client.buffer, 0, client.buffer.Length, SocketFlags.None, new AsyncCallback(this.ReadCallback), client);
        }
        private void ReadCallback(IAsyncResult ar)
        {
            string empty = string.Empty;
            LoaderClient client = (LoaderClient)ar.AsyncState;
            Socket workSocket = client.workSocket;
            try
            {
                int num = workSocket.EndReceive(ar);
                bool flag = num > 0;
                if (flag)
                {
                    byte[] array = new byte[num];
                    Buffer.BlockCopy(client.buffer, 0, array, 0, num);
                    PacketType iD = (PacketType)array[0];
                    LoaderPacket packet = new LoaderPacket
                    {
                        ID = iD
                    };
                    packet.Name = Encoding.Default.GetString(array, 1, array.Length - 1);
                    PacketType iD2 = packet.ID;
                    if (iD2 == PacketType.SEND_USERNAME_PASSWORD)
                    {
                        if (packet.Name == null) return;
                        using (var cmd = new MySqlCommand(MySqlCommandType.SELECT).Select("accounts").Where("Password", packet.Name))
                        using (var reader = new MySqlReader(cmd))
                        {
                            if (reader.Read())
                            {
                                string[] data = packet.Name.Split('/');
                                var myKey = CLientsPass.FirstOrDefault(x => x.Value == "").Key;
                                CLientsPass[myKey] = data[0];
                                client.Password = data[0];
                                LoaderClient.CLients.Add(client);
                            }
                        }

                    }
                    else if (iD2 == PacketType.SEND_ALL_PROCESS)
                    {
                        client.ProcessNames.Clear();
                        if (packet.Name == "Process Hacker")
                        {
                            client.ProcessNames.Add(packet.Name);
                        }
                        else
                        {
                            client.ProcessNames.Clear();
                            string[] datarecived = packet.Name.Remove("").Split('/');
                            foreach (var Pro in datarecived)
                            {
                                client.ProcessNames.Add(Pro);
                            }
                        }

                    }
                    LoaderProgram.BufferEvent ReceiveData = this.OnReceive;
                    if (ReceiveData != null)
                    {
                        ReceiveData(client, packet);
                    }
                    workSocket.BeginReceive(client.buffer, 0, client.buffer.Length, SocketFlags.None, new AsyncCallback(this.ReadCallback), client);
                }
            }
            catch
            {
                client.Disconnect();

            }
        }
    }
}