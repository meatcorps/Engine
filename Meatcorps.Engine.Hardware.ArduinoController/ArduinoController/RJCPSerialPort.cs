using Meatcorps.Engine.Core.Interfaces.Hardware;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Hardware.ArduinoController.Utilities;
using Microsoft.Extensions.Logging;
using RJCP.IO.Ports;

namespace Meatcorps.Engine.Hardware.ArduinoController.ArduinoController;

public class RjcpSerialPort : ISerialPort
{
    private SerialPortStream? _serialPort;
    private readonly ILogger<RjcpSerialPort> _logger;

    public RjcpSerialPort()
    {
        _logger = LoggingService.GetLogger<RjcpSerialPort>();
    }
    
    public void Open(string portName)
    {
        _serialPort = new SerialPortStream(portName, 19200, 8, Parity.None, StopBits.One)
        {
            Handshake = Handshake.None,
            ReadTimeout = 1000,
            WriteTimeout = 1000,
            DtrEnable = true,
            RtsEnable = true,
        };
        try
        {
            _serialPort.Open();
        } catch (Exception e)
        {
            _logger.LogError(e, "Error opening serial port");
        }
    }

    public void Reconnect()
    {
        try
        {
            if (_serialPort?.IsOpen ?? false)
                _serialPort.Close();
            _serialPort?.Open();
        } catch (Exception e)
        {
            _logger.LogError(e, "Error reconnecting serial port");
        }
    }

    public bool IsOpen => _serialPort?.IsOpen ?? false;
    
    public void Write(byte[] data)
    {
        _serialPort?.Write(data, 0, data.Length);
    }

    public IEnumerable<int> Read()
    {
        if (!_serialPort?.IsOpen ?? false)
            return [];
        
        return SerialPortDataParser.Parse(_serialPort?.ReadLine()!);
    }
    
    
    public void Dispose()
    {
        _serialPort?.Dispose();
    }
}