using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Landscape.DB.DML;

namespace Landscape.PML
{
    using System;
    using System.Net.Sockets;
    using System.Reflection;
    using Newtonsoft.Json;

    public class EdgeNotifierClient
    {
        int ServerPort;
        string ServerHost;
        TcpClient Client;
        char Delimiter = '\n';

        public EdgeNotifierClient(string serverHost, int serverPort)
        {
            ServerHost = serverHost;
            ServerPort = serverPort;
        }

        public int SendStatus(EdgeStatusUpd statusParams)
        {
            try
            {
                byte[] data;
                int bytesRead;
                int BufferSize = 1;
                string responseData;
                NetworkStream stream;
                
                string jsonString = JsonConvert.SerializeObject(statusParams);

                using (TcpClient client = new TcpClient(ServerHost, ServerPort))
                {
                    stream = client.GetStream();
                    data = System.Text.Encoding.ASCII.GetBytes(jsonString + "\n");

                    // invio i dati al server
                    stream.Write(data, 0, data.Length);

                    // ricevo la risposta dal server
                    data = new byte[BufferSize];
                    responseData = string.Empty;

                    while ((bytesRead = stream.Read(data, 0, data.Length)) > 0)
                    {
                        responseData += System.Text.Encoding.ASCII.GetString(data, 0, bytesRead);

                        if (responseData.IndexOf(Delimiter) > -1)
                            break;
                    }

                    // chiudo la connessione
                    stream.Close();
                    client.Close();

                    if (responseData.Length > 0)
                        return int.Parse(responseData);
                }
            }
            catch (Exception ex)
            {
                Log.WriteError($"EdgeNotifier ERROR: {ex.Message}");
            }

            return -1;
        }

    }
}
