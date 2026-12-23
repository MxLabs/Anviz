using Anviz.SDK.Commands;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Anviz.SDK.Commands
{
    class ConnectionAuthenticationCommand : Command
    {
        private const byte CONNECTION_AUTH = 0x04;

        public ConnectionAuthenticationCommand(ulong deviceId, string username, string password) : base(deviceId)
        {
            // In official SDK V2 (CCHEX_CONNECTION_AUTHENTICATION_STRU): 12 bytes username + 12 bytes password (ASCII)
            var payload = new byte[24];
            var userBytes = Encoding.ASCII.GetBytes(username ?? string.Empty);
            var passBytes = Encoding.ASCII.GetBytes(password ?? string.Empty);

            Array.Copy(userBytes, payload, Math.Min(userBytes.Length, 12));
            Array.Copy(passBytes, 0, payload, 12, Math.Min(passBytes.Length, 12));

            BuildPayload(CONNECTION_AUTH, payload);
        }
    }
}

namespace Anviz.SDK
{
    public partial class AnvizDevice
    {
        public async Task Authenticate(string password, string username = "admin")
        {
            await DeviceStream.SendCommand(new ConnectionAuthenticationCommand(DeviceId, username, password));
        }
    }
}
