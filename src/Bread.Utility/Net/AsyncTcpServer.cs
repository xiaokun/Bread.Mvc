using System.Net;
using System.Net.Sockets;
using System.Text;
using Bread.Utility.IO;

namespace Bread.Utility.Net;

public class TcpClientState
{
    public byte[] Buffer { get; private set; }

    public TcpClient Client { get; private set; }

    public NetworkStream Stream => Client.GetStream();

    public DateTime LastReceivedTime { get; internal set; } = DateTime.MinValue;

    public bool IsConnected => (DateTime.Now - LastReceivedTime).TotalMilliseconds < _timeout;

    private int _timeout = 3000;
    public TcpClientState(TcpClient tcpClient, byte[] buffer, int timeout)
    {
        this.Client = tcpClient;
        this.Buffer = buffer;
        _timeout = timeout;
    }

    public void Close()
    {
        if (Client == null) return;

        try {
            Client.Client.Disconnect(false);
            Client.Client.Close();
            Stream.Close();
            Client.Close();
        }
        catch (System.ObjectDisposedException) {
            return;
        }
        catch (System.InvalidOperationException) {
            return;
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }
}


public class TcpDatagramReceivedEventArgs<T> : EventArgs
{
    public TcpClient TcpClient { set; get; }

    public T Datagram { set; get; }

    public TcpDatagramReceivedEventArgs(TcpClient tcpClient, T datagram)
    {
        this.TcpClient = tcpClient;
        this.Datagram = datagram;
    }
}


public class TcpClientConnectedEventArgs : EventArgs
{
    public TcpClient TcpClient { get; set; }

    public TcpClientConnectedEventArgs(TcpClient tcp)
    {
        TcpClient = tcp;
    }
}

public class TcpClientDisconnectedEventArgs : EventArgs
{
    public TcpClient TcpClient { get; set; }

    public TcpClientDisconnectedEventArgs(TcpClient tcp)
    {
        TcpClient = tcp;
    }
}

/// <summary>
/// 异步TCP服务器
/// </summary>
public class AsyncTcpServer : IDisposable
{
    #region Fields

    private TcpListener? listener;
    private List<TcpClientState> clients;
    private bool disposed = false;

    #endregion

    #region Ctors

    /// <summary>
    /// 异步TCP服务器
    /// </summary>
    /// <param name="listenPort">监听的端口</param>
    public AsyncTcpServer(int listenPort) : this(IPAddress.Any, listenPort)
    {
    }

    /// <summary>
    /// 异步TCP服务器
    /// </summary>
    /// <param name="localEP">监听的终结点</param>
    public AsyncTcpServer(IPEndPoint localEP) : this(localEP.Address, localEP.Port)
    {
    }

    /// <summary>
    /// 异步TCP服务器
    /// </summary>
    /// <param name="localIPAddress">监听的IP地址</param>
    /// <param name="listenPort">监听的端口</param>
    public AsyncTcpServer(IPAddress localIPAddress, int listenPort)
    {
        Address = localIPAddress;
        Port = listenPort;
        this.Encoding = Encoding.Default;

        clients = new List<TcpClientState>();

        listener = new TcpListener(Address, Port);

#pragma warning disable CA1416 // Validate platform compatibility
        listener.AllowNatTraversal(true);
#pragma warning restore CA1416 // Validate platform compatibility
    }

    #endregion

    #region Properties

    /// <summary>
    /// 服务器是否正在运行
    /// </summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// 监听的IP地址
    /// </summary>
    public IPAddress Address { get; private set; }

    /// <summary>
    /// 监听的端口
    /// </summary>
    public int Port { get; private set; }

    /// <summary>
    /// 通信使用的编码
    /// </summary>
    public Encoding Encoding { get; set; }


    public int Timeout { get; set; } = 3000;

    #endregion

    #region Server

    /// <summary>
    /// 启动服务器
    /// </summary>
    /// <returns>异步TCP服务器</returns>
    public AsyncTcpServer Start()
    {
        if (!IsRunning) {
            IsRunning = true;
            listener?.Start();
            listener?.BeginAcceptTcpClient(new AsyncCallback(HandleTcpClientAccepted), listener);
        }
        return this;
    }

    /// <summary>
    /// 启动服务器
    /// </summary>
    /// <param name="backlog">
    /// 服务器所允许的挂起连接序列的最大长度
    /// </param>
    /// <returns>异步TCP服务器</returns>
    public AsyncTcpServer Start(int backlog)
    {
        if (!IsRunning) {
            IsRunning = true;
            listener?.Start(backlog);
            listener?.BeginAcceptTcpClient(new AsyncCallback(HandleTcpClientAccepted), listener);
        }
        return this;
    }

    /// <summary>
    /// 停止服务器
    /// </summary>
    /// <returns>异步TCP服务器</returns>
    public AsyncTcpServer Stop()
    {
        if (IsRunning) {
            IsRunning = false;

            lock (this.clients) {
                for (int i = 0; i < this.clients.Count; i++) {
                    this.clients[i].Close();
                }
                this.clients.Clear();
            }

            listener?.Stop();
        }
        return this;
    }

    #endregion

    #region Receive

    private void HandleTcpClientAccepted(IAsyncResult ar)
    {
        if (!IsRunning) return;

        try {
            var tcpListener = (TcpListener?)ar.AsyncState;
            if (tcpListener == null) return;

            var tcpClient = tcpListener.EndAcceptTcpClient(ar);

            byte[] buffer = new byte[tcpClient.ReceiveBufferSize];
            var internalClient = new TcpClientState(tcpClient, buffer, Timeout);
            lock (this.clients) {
                this.clients.Add(internalClient);
                RaiseClientConnected(tcpClient);
            }

            var networkStream = internalClient.Stream;
            networkStream.BeginRead(internalClient.Buffer, 0, internalClient.Buffer.Length, HandleDatagramReceived, internalClient);

            tcpListener.BeginAcceptTcpClient(new AsyncCallback(HandleTcpClientAccepted), ar.AsyncState);
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    private void HandleDatagramReceived(IAsyncResult ar)
    {
        if (!IsRunning) return;

        var internalClient = (TcpClientState?)ar.AsyncState;
        if (internalClient == null) return;

        NetworkStream? networkStream = null;
        try {
            networkStream = internalClient.Stream;
        }
        catch (Exception) {
            return;
        }
        if (networkStream == null) return;

        int numberOfReadBytes = 0;
        try {
            numberOfReadBytes = networkStream.EndRead(ar);
        }
        catch {
            numberOfReadBytes = 0;
        }

        try {
            if (numberOfReadBytes == 0) {
                // connection has been closed
                lock (this.clients) {
                    this.clients.Remove(internalClient);
                    RaiseClientDisconnected(internalClient.Client);
                    return;
                }
            }

            // received byte and trigger event notification
            byte[] receivedBytes = new byte[numberOfReadBytes];
            Buffer.BlockCopy(internalClient.Buffer, 0, receivedBytes, 0, numberOfReadBytes);
            internalClient.LastReceivedTime = DateTime.Now;
            RaiseDatagramReceived(internalClient.Client, receivedBytes);
            RaisePlaintextReceived(internalClient.Client, receivedBytes);

            // continue listening for tcp datagram packets
            networkStream.BeginRead(internalClient.Buffer, 0, internalClient.Buffer.Length, HandleDatagramReceived, internalClient);
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    #endregion

    #region Events

    /// <summary>
    /// 接收到数据报文事件
    /// </summary>
    public event EventHandler<TcpDatagramReceivedEventArgs<byte[]>>? DatagramReceived;
    /// <summary>
    /// 接收到数据报文明文事件
    /// </summary>
    public event EventHandler<TcpDatagramReceivedEventArgs<string>>? PlaintextReceived;

    private void RaiseDatagramReceived(TcpClient sender, byte[] datagram)
    {
        DatagramReceived?.Invoke(this, new TcpDatagramReceivedEventArgs<byte[]>(sender, datagram));
    }

    private void RaisePlaintextReceived(TcpClient sender, byte[] datagram)
    {
        PlaintextReceived?.Invoke(this, new TcpDatagramReceivedEventArgs<string>(sender, this.Encoding.GetString(datagram, 0, datagram.Length)));
    }

    /// <summary>
    /// 与客户端的连接已建立事件
    /// </summary>
    public event EventHandler<TcpClientConnectedEventArgs>? ClientConnected;
    /// <summary>
    /// 与客户端的连接已断开事件
    /// </summary>
    public event EventHandler<TcpClientDisconnectedEventArgs>? ClientDisconnected;

    private void RaiseClientConnected(TcpClient tcpClient)
    {
        if (ClientConnected != null) {
            ClientConnected(this, new TcpClientConnectedEventArgs(tcpClient));
        }
    }

    private void RaiseClientDisconnected(TcpClient tcpClient)
    {
        ClientDisconnected?.Invoke(this, new TcpClientDisconnectedEventArgs(tcpClient));
    }

    #endregion

    #region Send

    /// <summary>
    /// 发送报文至指定的客户端
    /// </summary>
    /// <param name="tcpClient">客户端</param>
    /// <param name="datagram">报文</param>
    public void Send(TcpClient tcpClient, byte[] datagram)
    {
        if (!IsRunning)
            throw new InvalidProgramException("This TCP server has not been started.");

        if (tcpClient == null)
            throw new ArgumentNullException("tcpClient");

        if (datagram == null)
            throw new ArgumentNullException("datagram");

        try {
            tcpClient.GetStream().BeginWrite(
                datagram, 0, datagram.Length, HandleDatagramWritten, tcpClient);
        }
        catch (Exception) {
        }
    }

    private void HandleDatagramWritten(IAsyncResult ar)
    {
        var client = (TcpClient?)ar.AsyncState;
        if (client == null) return;
        try {
            client.GetStream().EndWrite(ar);
        }
        catch (Exception) {

        }
    }

    /// <summary>
    /// 发送报文至指定的客户端
    /// </summary>
    /// <param name="tcpClient">客户端</param>
    /// <param name="datagram">报文</param>
    public void Send(TcpClient tcpClient, string datagram)
    {
        Send(tcpClient, this.Encoding.GetBytes(datagram));
    }

    /// <summary>
    /// 发送报文至所有客户端
    /// </summary>
    /// <param name="datagram">报文</param>
    public void SendAll(byte[] datagram)
    {
        if (!IsRunning)
            return;

        for (int i = 0; i < this.clients.Count; i++) {
            if (clients[i].IsConnected == false) continue;
            Send(this.clients[i].Client, datagram);
        }
    }

    /// <summary>
    /// 发送报文至所有客户端
    /// </summary>
    /// <param name="datagram">报文</param>
    public void SendAll(string datagram)
    {
        if (!IsRunning)
            return;

        SendAll(this.Encoding.GetBytes(datagram));
    }

    #endregion

    #region IDisposable Members

    /// <summary>
    /// Performs application-defined tasks associated with freeing, 
    /// releasing, or resetting unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources
    /// </summary>
    /// <param name="disposing"><c>true</c> to release 
    /// both managed and unmanaged resources; <c>false</c> 
    /// to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed) {
            if (disposing) {
                try {
                    Stop();

                    if (listener != null) {
                        listener = null;
                    }
                }
                catch (SocketException) {
                }
            }

            disposed = true;
        }
    }

    #endregion
}
