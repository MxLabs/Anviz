using Anviz.SDK.Commands;
using Anviz.SDK.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Anviz.SDK.Commands
{
    class GetTemperatureRecordsCommand : Command
    {
        private const byte GET_TEMPERATURE_RECORDS = 0x6C;
        private const byte RECORD_PREFIX = 0xC0;
        private const byte RECORD_SUBCMD_IRT = 0xF1;
        public const byte MAX_TEMPERATURE_RECORDS = 25; // 0x19

        public GetTemperatureRecordsCommand(ulong deviceId, bool isFirst, ulong amount) : base(deviceId)
        {
            byte kind = isFirst ? (byte)0x01 : (byte)0x00;
            BuildPayload(GET_TEMPERATURE_RECORDS, new byte[]
            {
                RECORD_PREFIX,
                RECORD_SUBCMD_IRT,
                kind,
                (byte)Math.Min(amount, MAX_TEMPERATURE_RECORDS)
            });
        }
    }
}

namespace Anviz.SDK
{
    public partial class AnvizDevice
    {
        public async Task<List<Record>> DownloadTemperatureRecords(bool onlyNew = false)
        {
            ulong recordAmount = ulong.MaxValue;
            try
            {
                var statistics = await GetDownloadInformation();
                recordAmount = onlyNew ? statistics.NewRecordAmount : statistics.AllRecordAmount;
            }
            catch (AnvizDeviceException)
            {
                // if the device does not support temperature records, GetDownloadInformation will throw an exception
            }

            var records = recordAmount == ulong.MaxValue
                ? new List<Record>()
                : new List<Record>((int)recordAmount);
            var isFirst = true;

            while (recordAmount > 0)
            {
                var response = await DeviceStream.SendCommand(
                    new GetTemperatureRecordsCommand(DeviceId, isFirst, recordAmount));


                var counter = response.DATA[2];
                if (counter == 0)
                {
                    break;
                }

                var toRead = (ulong)Math.Min(counter, recordAmount);
                recordAmount -= toRead;

                for (ulong i = 0; i < toRead; i++)
                {
                    records.Add(Record.FromTemperatureRecord(
                        response.DATA,
                        3 + (int)i * Record.TEMPERATURE_RECORD_LENGTH));
                }

                if (counter < GetTemperatureRecordsCommand.MAX_TEMPERATURE_RECORDS)
                {
                    break;
                }

                isFirst = false;
            }

            return records;
        }
    }
}
