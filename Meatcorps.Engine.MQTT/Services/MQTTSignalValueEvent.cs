using System.Collections.Concurrent;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Text.Json;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.MQTT.Enums;
using Meatcorps.Engine.MQTT.Interfaces;
using Meatcorps.Engine.Signals.Abstractions;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.MQTT.Services;

public class MQTTSignalValueEvent: BaseSignalValueEvent<MQTTGroup>
{
    private readonly MQTTClient _client;
    private readonly Dictionary<string, (Func<string, object?>, Func<object, string>)> _converterActions = new ();
    private CancellationDisposable _connectionAliveToken = new CancellationDisposable();
    private readonly ConcurrentQueue<Action> _publishTasks = new ();
    private readonly Dictionary<string, bool> _onlyRead = new();
    private readonly Dictionary<string, bool> _onlyWrite = new();
    private readonly List<string> _handledMessages = new();
    private readonly ILogger<MQTTSignalValueEvent> _logger;

    public MQTTSignalValueEvent(MQTTClient client)
    {
        _client = client;
        _client.Connected.Subscribe(SubscribeToTopics, AliveToken);
        _logger = LoggingService.GetLogger<MQTTSignalValueEvent>();
        _ = RunPublishLoopAsync();
    }

    private async Task RunPublishLoopAsync()
    {
        while (!AliveToken.IsCancellationRequested)
        {
            if (_client.IsConnected)
                while (_publishTasks.Count > 0)
                {
                    try
                    {
                        if (_publishTasks.TryDequeue(out var task))
                            task();
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, "Something went wrong when running publish tasks");
                    }
                }

            try
            {
                await Task.Delay(10, AliveToken);
            } catch (Exception)
            {
                // ignored
            }
        }
    }

    private void SubscribeToTopics(Unit _)
    {
        if (!_connectionAliveToken.IsDisposed)
            _connectionAliveToken.Dispose();
        
        _connectionAliveToken = new CancellationDisposable();
        
        Task.Run(async () =>
        {
            foreach (var toRegister in _converterActions)
            {
                if (_onlyWrite.ContainsKey(toRegister.Key) && !_onlyWrite[toRegister.Key])
                    continue;
                
                var receiving = await _client.SubscribeToTopic(toRegister.Key);
                receiving
                    .Subscribe(x =>
                        {
                            try
                            {
                                var data = toRegister.Value.Item1(x);

                                if (data is MessageIdentifierBase)
                                {
                                    if (_handledMessages.Contains(x))
                                        return;
                                    _handledMessages.Add(x);
                                    if (_handledMessages.Count > 50)
                                        _handledMessages.RemoveAt(0);
                                }
                                
                                SetValue(toRegister.Key, data);
                            } catch (Exception e)
                            {
                                _logger.LogError(e, "Something went wrong when setting the value");
                            }
                        }, _connectionAliveToken.Token);
            }
        });
        
    }

    public MQTTSignalValueEvent Register<TValueType>(string topic, Func<object, string> getConverter,
        Func<string, object?> setAction, bool onlyRead = false, bool onlyWrite = false)
    {
        _onlyRead.Add(topic, onlyRead);
        _onlyWrite.Add(topic, onlyRead);
        
        _converterActions.Add(topic, (setAction, getConverter));

        if (!onlyRead)
            GetSubject<TValueType>(topic)
                .Where(payload => payload is not null)
                .Subscribe(payload =>
            {
                _publishTasks.Enqueue(() =>
                {
                    try
                    {
                        _client.Publish(topic, getConverter(payload!)).Wait();
                    }
                    catch (Exception e)
                    {
                        _logger.LogError(e, "Something went wrong when publishing the value");
                    }
                });
            }, AliveToken);
        return this;
    }

    public MQTTSignalValueEvent ForcePublish<TValueType>(string topic)
    {
        if (!_onlyRead.ContainsKey(topic) || _onlyRead[topic])
            return this;
        _publishTasks.Enqueue(() =>
        {
            try
            {
                if (TryGetValue<TValueType>(topic, out var payload))
                    _client.Publish(topic, _converterActions[topic].Item2(payload!)).Wait();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Something went wrong when force publishing the value");
            }
        });
        return this;
    }

    public MQTTSignalValueEvent RegisterComplexObject<TValueType>(string topic, bool onlyRead, bool onlyWrite)
    {
        Register<TValueType>(topic, x => JsonSerializer.Serialize(x), x =>
        {
            var data = JsonSerializer.Deserialize<TValueType>(x);
            return data;
        }, onlyRead, onlyWrite);

        return this;
    }
    
    public override MQTTGroup GetGroup()
    {
        return MQTTGroup.Exchange;
    }

    protected override void OnDispose(bool disposing)
    {
        _publishTasks.Clear();
        _connectionAliveToken.Dispose();
    }
    
    
}