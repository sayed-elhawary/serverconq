namespace KhaledMohamed.Network.Sockets
{
    using System;
    using System.Collections.Generic;
    using System.Net.Sockets;
    using System.Runtime.InteropServices;
    using System.Threading;
    using KhaledMohamed;
    using System.Net;

    public class ClientWrapper
    {
        public Socket Socket { get; private set; }
        public ServerSocket Server { get; private set; }
        public IPEndPoint RemoteEndPoint { get; private set; }
        private readonly byte[] _buffer;
        public object Owner;
        public Boolean IsAlive { get { return Socket.Connected; } }

        public String IP
        {
            get
            {
                if (Socket != null)
                    return (Socket.RemoteEndPoint as IPEndPoint).Address.ToString();
                else
                    return null;
            }
        }

        public ClientWrapper(ServerSocket server, Socket socket, Int32 bufferLength)
        {
            //IsAlive = true;
            Server = server;
            Socket = socket;
            _buffer = new byte[bufferLength];
            RemoteEndPoint = (IPEndPoint)Socket.RemoteEndPoint;
            Socket.NoDelay = true;
        }

        public void BeginReceive()
        {
            try
            {
                Socket.BeginReceive(_buffer, 0, _buffer.Length, SocketFlags.None, new AsyncCallback(Receive), null);
            }
            catch (SocketException)
            {
                Server.InvokeOnDisconnect(this);
            }
        }

        private void Receive(IAsyncResult result)
        {
            if (Socket != null)
            {
                try
                {
                    SocketError error;
                    Int32 length = Socket.EndReceive(result, out error);
                    if (IsAlive && error == SocketError.Success)
                    {
                        if (length > 0)
                        {
                            try
                            {
                                Server.InvokeOnReceive(_buffer, length, this);
                            }
                            catch (Exception e)
                            {
                                System.Console.WriteLine(e.ToString());
                            }
                            finally
                            {
                                BeginReceive();
                            }
                        }
                        else
                        {
                            Server.InvokeOnDisconnect(this);
                        }
                    }
                }
                catch (SocketException)
                {
                    Server.InvokeOnDisconnect(this);
                }
            }
        }
        public void Send(byte[] packet)
        {
            if (IsAlive)
            {
                try
                {
                    Socket.BeginSend(packet, 0, packet.Length, SocketFlags.None, new AsyncCallback(EndSend), null);
                }
                catch (SocketException)
                {
                    Server.InvokeOnDisconnect(this);
                }
            }
        }

        private void EndSend(IAsyncResult result)
        {
            try
            {
                Socket.EndSend(result);
            }
            catch (SocketException)
            {
                Server.InvokeOnDisconnect(this);
            }
        }

        public void Disconnect()
        {
            try
            {
                Socket.Disconnect(false);
            }
            catch (SocketException)
            {
            }
            Server.InvokeOnDisconnect(this);
        }

        public override string ToString()
        {
            return RemoteEndPoint.ToString();
        }
    }
}