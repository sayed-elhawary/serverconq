namespace KhaledMohamed.Network.Sockets
{
    using System;
    using System.Collections.Concurrent;
    using System.Net;
    using System.Net.Sockets;
    using System.Runtime.InteropServices;
    using System.Threading;
    using KhaledMohamed;

    public delegate void NetworkClientConnection(ClientWrapper client);
    public delegate void NetworkClientReceive(Byte[] buffer, Int32 length, ClientWrapper client);

    public class ServerSocket
    {
        public Socket Socket { get; private set; }
        public IPEndPoint LocalEndPoint { get; private set; }
        public String Name { get; private set; }

        public NetworkClientConnection OnConnect;
        public NetworkClientReceive OnReceive;
        public NetworkClientConnection OnDisconnect;
        public BruteForceAttackProtection AttackProtector;

        public Int32 ClientBufferSize;

        public ServerSocket(String name, UInt32 maximum, UInt32 banTime)
        {
            Name = name;
            AttackProtector = new BruteForceAttackProtection(maximum, banTime);
        }

        /*
         The Set IP Protection Level method enables restricting an a IPv6 or IP socket to listen on a specified scope, such as addresses with the same link local or site local prefix. This socket option enables applications to place access restrictions on IPv6 or IP sockets. Such restrictions enable an application running on a private LAN to simply and robustly harden itself against external attacks. This socket option can also be used to remove access restrictions if the level parameter is set to Unrestricted. This socket option widens or narrows the scope of a listening socket, enabling unrestricted access from public and private users when appropriate, or restricting access only to the same site, as required.

        This socket option has defined protection levels specified in the IPProtectionLevel enumeration.

        The SetIPProtectionLevel method is used to enable or disable Network Address Traversal (NAT) for a Socket instance. NAT traversal may be provided using Teredo, 6to4, or an ISATAP tunnel.

        When the level parameter is set to EdgeRestricted, or Restricted, this explicitly disables NAT traversal for a Socket instance.

        When the level parameter is set to EdgeRestricted, this may allow NAT traversal for a Socket depending on firewall rules in place on the system. 
        */
        public void Prepare(int port, IPProtectionLevel protectionLevel)
        {
            LocalEndPoint = new IPEndPoint(IPAddress.Any, port);
            Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            Socket.Bind(LocalEndPoint);
            Socket.SetIPProtectionLevel(protectionLevel);
            Socket.NoDelay = true;
            Socket.Listen((int)SocketOptionName.MaxConnections);
        }

        public void BeginAccept()
        {
            Socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, false);
            Socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, true);
            Socket.BeginAccept(Accept, null);
        }

        private void Accept(IAsyncResult result)
        {
            Socket clientSocket;

            try
            {
                clientSocket = Socket.EndAccept(result);
            }
            catch (SocketException)
            {
                BeginAccept();
                return;
            }

            if (AttackProtector.Authenticate(clientSocket))
            {
                clientSocket.ReceiveBufferSize = ClientBufferSize;
                var client = new ClientWrapper(this, clientSocket, ClientBufferSize);
                InvokeOnConnect(client);
                client.BeginReceive();
            }
            else
                clientSocket.Disconnect(false);
            BeginAccept();
        }

        public void InvokeOnConnect(ClientWrapper client)
        {
            if (OnConnect != null) OnConnect(client);
        }

        public void InvokeOnReceive(Byte[] buffer, Int32 length, ClientWrapper client)
        {
            if (OnReceive != null) OnReceive(buffer, length, client);
        }

        public void InvokeOnDisconnect(ClientWrapper client)
        {
            if (!client.IsAlive) return;

            //   client.IsAlive = false;

            if (OnDisconnect != null) OnDisconnect(client);
        }
    }
}