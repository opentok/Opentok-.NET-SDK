#region

using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using OpenTokSDK;
using OpenTokSDK.Exception;
using Xunit;

#endregion

namespace OpenTokSDKTest;

public class AudioConnectorStartRequestTests
{
    [Fact]
    public void AudioConnectorStartRequest_ShouldBidirectionalAudioDisabled_GivenDefault()
    {
        Assert.False(AudioConnectorStartRequestDataBuilder.Build().Create()
            .Socket.HasBidirectionalAudio);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldEnableBidirectionalAudioDisabled()
    {
        Assert.True(AudioConnectorStartRequestDataBuilder.Build().WithBidirectionalAudio().Create()
            .Socket.HasBidirectionalAudio);
    }

    [Theory]
    [InlineData(AudioConnectorStartRequest.WebSocket.SubscriptionModeType.Selected)]
    [InlineData(AudioConnectorStartRequest.WebSocket.SubscriptionModeType.All)]
    [InlineData(AudioConnectorStartRequest.WebSocket.SubscriptionModeType.None)]
    public void AudioConnectorStartRequest_ShouldSetSubscriptionMode(
        AudioConnectorStartRequest.WebSocket.SubscriptionModeType subscriptionMode)
    {
        Assert.Equal(subscriptionMode, AudioConnectorStartRequestDataBuilder.Build()
            .WithSubscriptionMode(subscriptionMode)
            .Create()
            .Socket.SubscriptionMode);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldOmitSubscriptionMode_GivenDefault()
    {
        var json = JsonConvert.SerializeObject(
            AudioConnectorStartRequestDataBuilder.Build().Create().ToDataDictionary());

        Assert.DoesNotContain("subscriptionMode", json);
    }

    [Theory]
    [InlineData(AudioConnectorStartRequest.WebSocket.SubscriptionModeType.Selected, "selected")]
    [InlineData(AudioConnectorStartRequest.WebSocket.SubscriptionModeType.All, "all")]
    [InlineData(AudioConnectorStartRequest.WebSocket.SubscriptionModeType.None, "none")]
    public void AudioConnectorStartRequest_ShouldSerializeSubscriptionMode(
        AudioConnectorStartRequest.WebSocket.SubscriptionModeType subscriptionMode, string serializedValue)
    {
        var request = AudioConnectorStartRequestDataBuilder.Build()
            .WithSubscriptionMode(subscriptionMode)
            .Create();
        var json = JsonConvert.SerializeObject(request.ToDataDictionary());

        Assert.Contains($"\"subscriptionMode\":\"{serializedValue}\"", json);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldHaveEmptyHeaders_GivenHeadersAreNotProvided()
    {
        Assert.Empty(AudioConnectorStartRequestDataBuilder.Build().Create()
            .Socket.Headers);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldHaveEmptyStreams_GivenStreamsAreNotProvided()
    {
        Assert.Empty(AudioConnectorStartRequestDataBuilder.Build().Create()
            .Socket.Streams);
    }

    [Theory]
    [InlineData("sessionId", "token", "https://www.example.com/", new[] { "test" }, "key", "value")]
    [InlineData("sessionId", "token", "https://www.example.com/", new[] { "test1", "test2", "test3" }, "key",
        "value")]
    public void AudioConnectorStartRequest_ShouldReturnInstance(string sessionId, string token, string url,
        string[] streams,
        string key, string value)
    {
        var builder = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId(sessionId)
            .WithToken(token)
            .WithUri(new Uri(url))
            .WithHeader(key, value);
        streams.Aggregate(builder, (dataBuilder, stream) => dataBuilder.WithStream(stream));
        var request = builder.Create();
        Assert.Equal(sessionId, request.SessionId);
        Assert.Equal(token, request.Token);
        Assert.Equal(url, request.Socket.Uri.AbsoluteUri);
        Assert.Equal(streams, request.Socket.Streams);
        Assert.Equal(1, request.Socket.Headers.Count);
        Assert.Equal(key, request.Socket.Headers.Keys.First());
        Assert.Equal(value, request.Socket.Headers.Values.First());
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldReturnInstance_GivenUrlHasMaximumLength()
    {
        var filler = string.Join(string.Empty, Enumerable.Range(0, 2020).Select(_ => 'a').ToArray());
        var uri = new Uri($"https://www.example.com?p={filler}/");
        var request = AudioConnectorStartRequestDataBuilder.Build().WithUri(uri).Create();
        Assert.Equal(uri, request.Socket.Uri);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldReturnInstance_GivenUrlHasMinimumLength()
    {
        var uri = new Uri("https://localh/");
        var request = AudioConnectorStartRequestDataBuilder.Build().WithUri(uri).Create();
        Assert.Equal(uri, request.Socket.Uri);
    }

    [Theory]
    [InlineData("sessionId", "token", "https://www.example.com/", new[] { "test1", "test2", "test3" })]
    public void AudioConnectorStartRequest_ShouldReturnInstance_WhenHeadersAreNull(string sessionId, string token,
        string url,
        string[] streams)
    {
        var builder = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId(sessionId)
            .WithToken(token)
            .WithUri(new Uri(url));
        streams.Aggregate(builder, (dataBuilder, stream) => dataBuilder.WithStream(stream));
        var request = builder.Create();
        Assert.Equal(sessionId, request.SessionId);
        Assert.Equal(token, request.Token);
        Assert.Equal(url, request.Socket.Uri.AbsoluteUri);
        Assert.Equal(streams, request.Socket.Streams);
        Assert.Empty(request.Socket.Headers);
    }

    [Theory]
    [InlineData("sessionId", "token", "https://www.example.com/", "key", "value")]
    public void AudioConnectorStartRequest_ShouldReturnInstance_WhenStreamAreNull(string sessionId, string token,
        string url,
        string key, string value)
    {
        var builder = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId(sessionId)
            .WithToken(token)
            .WithUri(new Uri(url))
            .WithHeader(key, value);
        var request = builder.Create();
        Assert.Equal(sessionId, request.SessionId);
        Assert.Equal(token, request.Token);
        Assert.Equal(url, request.Socket.Uri.AbsoluteUri);
        Assert.Empty(request.Socket.Streams);
        Assert.Equal(1, request.Socket.Headers.Count);
        Assert.Equal(key, request.Socket.Headers.Keys.First());
        Assert.Equal(value, request.Socket.Headers.Values.First());
    }


    [Fact]
    public void AudioConnectorStartRequest_ShouldSetAudioRate()
    {
        Assert.Equal(AudioConnectorStartRequest.WebSocket.SupportedAudioRates.AUDIO_RATE_16000Hz,
            AudioConnectorStartRequestDataBuilder.Build()
                .WithAudioRate(AudioConnectorStartRequest.WebSocket.SupportedAudioRates.AUDIO_RATE_16000Hz).Create()
                .Socket.AudioRate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AudioConnectorStartRequest_ShouldThrowOpenTokException_GivenSessionIdIsNotProvided(string sessionId)
    {
        void Act()
        {
            AudioConnectorStartRequestDataBuilder.Build().WithSessionId(sessionId).Create();
        }

        var exception = Assert.Throws<OpenTokException>(Act);
        Assert.Equal(AudioConnectorStartRequest.MissingSessionId, exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AudioConnectorStartRequest_ShouldThrowOpenTokException_GivenTokenIsNotProvided(string streamName)
    {
        void Act()
        {
            AudioConnectorStartRequestDataBuilder.Build().WithToken(streamName).Create();
        }

        var exception = Assert.Throws<OpenTokException>(Act);
        Assert.Equal(AudioConnectorStartRequest.MissingToken, exception.Message);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldThrowOpenTokException_GivenUrlLengthIsHigherThan2048()
    {
        var filler = string.Join(string.Empty, Enumerable.Range(0, 2021).Select(_ => 'a').ToArray());
        var uri = new Uri($"https://www.example.com?p={filler}/");

        void Act()
        {
            AudioConnectorStartRequestDataBuilder.Build().WithUri(uri).Create();
        }

        var exception = Assert.Throws<OpenTokException>(Act);
        Assert.Equal(2049, uri.AbsoluteUri.Length);
        Assert.Equal(AudioConnectorStartRequest.InvalidUrl, exception.Message);
    }

    [Theory]
    [InlineData("http://localh/")]
    [InlineData("https://local/")]
    public void AudioConnectorStartRequest_ShouldThrowOpenTokException_GivenUrlLengthIsLowerThan15(string url)
    {
        void Act()
        {
            AudioConnectorStartRequestDataBuilder.Build().WithUri(new Uri(url)).Create();
        }

        var exception = Assert.Throws<OpenTokException>(Act);
        Assert.Equal(AudioConnectorStartRequest.InvalidUrl, exception.Message);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldHaveNullAudioTransport_GivenDefault()
    {
        Assert.Null(AudioConnectorStartRequestDataBuilder.Build().Create().Socket.AudioTransport);
    }

    [Fact]
    public void AudioConnectorStartRequest_ShouldSetAudioTransport()
    {
        var transport = new AudioConnectorStartRequest.AudioTransport { Transport = AudioConnectorStartRequest.AudioTransportType.Binary };
        var request = AudioConnectorStartRequestDataBuilder.Build().WithAudioTransport(transport).Create();
        Assert.Same(transport, request.Socket.AudioTransport);
    }

    [Fact]
    public void DataDictionarySerialization_WithBinaryAudioTransport()
    {
        var expected =
            "{\"sessionId\":\"sessionId\",\"token\":\"token\",\"websocket\":{\"uri\":\"https://www.example.com/\",\"streams\":[],\"headers\":{},\"audioRate\":0,\"bidirectional\":false,\"audioTransport\":{\"transport\":\"binary\"}}}";
        var dataDictionary = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId("sessionId")
            .WithToken("token")
            .WithUri(new Uri("https://www.example.com/"))
            .WithAudioTransport(new AudioConnectorStartRequest.AudioTransport
            {
                Transport = AudioConnectorStartRequest.AudioTransportType.Binary,
            })
            .Create()
            .ToDataDictionary();
        Assert.Equal(expected, JsonConvert.SerializeObject(dataDictionary));
    }

    [Fact]
    public void DataDictionarySerialization_WithJsonAudioTransport()
    {
        var expected =
            "{\"sessionId\":\"sessionId\",\"token\":\"token\",\"websocket\":{\"uri\":\"https://www.example.com/\",\"streams\":[],\"headers\":{},\"audioRate\":0,\"bidirectional\":false,\"audioTransport\":{\"transport\":\"json\",\"encoding\":\"base64\"}}}";
        var dataDictionary = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId("sessionId")
            .WithToken("token")
            .WithUri(new Uri("https://www.example.com/"))
            .WithAudioTransport(new AudioConnectorStartRequest.AudioTransport
            {
                Transport = AudioConnectorStartRequest.AudioTransportType.Json,
                Encoding = "base64",
            })
            .Create()
            .ToDataDictionary();
        Assert.Equal(expected, JsonConvert.SerializeObject(dataDictionary));
    }

    [Fact]
    public void DataDictionarySerialization_WithAudioTransport_AllOptionalFields()
    {
        var expected =
            "{\"sessionId\":\"sessionId\",\"token\":\"token\",\"websocket\":{\"uri\":\"https://www.example.com/\",\"streams\":[],\"headers\":{},\"audioRate\":0,\"bidirectional\":false,\"audioTransport\":{\"transport\":\"json\",\"encoding\":\"base64\",\"audio_field\":\"audio\",\"receive_audio_field\":\"receive_audio\",\"static_fields\":{\"key\":\"value\"}}}}";
        var dataDictionary = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId("sessionId")
            .WithToken("token")
            .WithUri(new Uri("https://www.example.com/"))
            .WithAudioTransport(new AudioConnectorStartRequest.AudioTransport
            {
                Transport = AudioConnectorStartRequest.AudioTransportType.Json,
                Encoding = "base64",
                AudioField = "audio",
                ReceiveAudioField = "receive_audio",
                StaticFields = new Dictionary<string, string> { { "key", "value" } },
            })
            .Create()
            .ToDataDictionary();
        Assert.Equal(expected, JsonConvert.SerializeObject(dataDictionary));
    }

    [Fact]
    public void DataDictionarySerialization_ShouldOmitAudioTransport_WhenNull()
    {
        var json = JsonConvert.SerializeObject(
            AudioConnectorStartRequestDataBuilder
                .Build()
                .WithSessionId("sessionId")
                .WithToken("token")
                .WithUri(new Uri("https://www.example.com/"))
                .Create()
                .ToDataDictionary());
        Assert.DoesNotContain("audioTransport", json);
    }

    [Fact]
    public void DataDictionarySerialization()
    {
        var expected =
            "{\"sessionId\":\"sessionId\",\"token\":\"token\",\"websocket\":{\"uri\":\"https://www.example.com/\",\"streams\":[\"stream1\",\"stream2\"],\"headers\":{\"key\":\"value\"},\"audioRate\":8000,\"bidirectional\":false}}";
        var dataDictionary = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId("sessionId")
            .WithToken("token")
            .WithUri(new Uri("https://www.example.com/"))
            .WithHeader("key", "value")
            .WithStream("stream1")
            .WithStream("stream2")
            .WithAudioRate(AudioConnectorStartRequest.WebSocket.SupportedAudioRates.AUDIO_RATE_8000Hz)
            .Create()
            .ToDataDictionary();
        Assert.Equal(expected, JsonConvert.SerializeObject(dataDictionary));
    }

    [Fact]
    public void ToDataDictionary_ShouldReturnValuesAsDictionary()
    {
        var headers = new Dictionary<string, string> { { "key", "value" } };
        var expectedSerialized = JsonConvert.SerializeObject(new Dictionary<string, object>
        {
            { "sessionId", "sessionId" },
            { "token", "token" },
            { "websocket", new AudioConnectorStartRequest.WebSocket(new Uri("https://www.example.com/"), new[] { "test" }, headers, AudioConnectorStartRequest.WebSocket.SupportedAudioRates.AUDIO_RATE_16000Hz, true) },
        });
        var builder = AudioConnectorStartRequestDataBuilder
            .Build()
            .WithSessionId("sessionId")
            .WithToken("token")
            .WithUri(new Uri("https://www.example.com/"))
            .WithHeader("key", "value")
            .WithStream("test")
            .WithAudioRate(AudioConnectorStartRequest.WebSocket.SupportedAudioRates.AUDIO_RATE_16000Hz)
            .WithBidirectionalAudio();
        var result = builder.Create().ToDataDictionary();
        Assert.Equal(expectedSerialized, JsonConvert.SerializeObject(result));
    }
}