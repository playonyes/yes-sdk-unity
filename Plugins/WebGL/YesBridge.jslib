// YES SDK — WebGL bridge.
// Mirrors the postMessage protocol of the JS SDK's Messenger so the host app
// (React Native WebView or web iframe parent) can handle Unity-WebGL games
// identically to JS games.

var YesBridgeLib = {

  $YesBridge: {
    listenerInstalled: false,
    targetGameObject: 'YesSDK',
    debug: false,

    isReactNative: function () {
      return typeof window !== 'undefined' &&
             typeof window.ReactNativeWebView !== 'undefined';
    },

    postToHost: function (messageStr) {
      if (YesBridge.isReactNative()) {
        window.ReactNativeWebView.postMessage(messageStr);
      } else if (typeof window !== 'undefined' && window.parent && window.parent !== window) {
        window.parent.postMessage(messageStr, '*');
      } else if (YesBridge.debug) {
        console.warn('[YES SDK] No host app detected. Message dropped:', messageStr);
      }
    },

    dispatchToUnity: function (rawJson) {
      // SendMessage is global in Unity's WebGL runtime.
      if (typeof SendMessage === 'function') {
        try {
          SendMessage(YesBridge.targetGameObject, 'OnHostResponse', rawJson);
        } catch (e) {
          if (YesBridge.debug) console.error('[YES SDK] SendMessage failed:', e);
        }
      } else if (typeof unityInstance !== 'undefined' && unityInstance && unityInstance.SendMessage) {
        try {
          unityInstance.SendMessage(YesBridge.targetGameObject, 'OnHostResponse', rawJson);
        } catch (e) {
          if (YesBridge.debug) console.error('[YES SDK] unityInstance.SendMessage failed:', e);
        }
      }
    },

    handleMessage: function (event) {
      var data = event && event.data;
      var raw;
      if (typeof data === 'string') {
        raw = data;
      } else if (data && typeof data === 'object') {
        try { raw = JSON.stringify(data); } catch (_) { return; }
      } else {
        return;
      }
      // Cheap filter: only forward strings that look like YES SDK responses.
      if (raw.indexOf('"yes:') < 0 || raw.indexOf('"requestId"') < 0) return;
      YesBridge.dispatchToUnity(raw);
    }
  },

  Yes_InstallListener: function (gameObjectNamePtr) {
    var name = UTF8ToString(gameObjectNamePtr);
    if (name) YesBridge.targetGameObject = name;
    if (YesBridge.listenerInstalled) return;
    YesBridge.listenerInstalled = true;
    if (typeof window !== 'undefined') {
      window.addEventListener('message', YesBridge.handleMessage);
    }
    if (typeof document !== 'undefined') {
      // Android react-native-webview dispatches postMessage events on document.
      document.addEventListener('message', YesBridge.handleMessage);
    }
  },

  Yes_Send: function (requestIdPtr, typePtr, payloadJsonPtr) {
    var requestId = UTF8ToString(requestIdPtr);
    var type = UTF8ToString(typePtr);
    var payloadJson = UTF8ToString(payloadJsonPtr);
    var payloadFragment = (payloadJson && payloadJson !== 'null') ? payloadJson : 'null';
    var message = '{"type":"' + type + '","requestId":"' + requestId + '","payload":' + payloadFragment + '}';
    YesBridge.postToHost(message);
  },

  Yes_FireAndForget: function (typePtr, payloadJsonPtr) {
    var type = UTF8ToString(typePtr);
    var payloadJson = UTF8ToString(payloadJsonPtr);
    var payloadFragment = (payloadJson && payloadJson !== 'null') ? payloadJson : 'null';
    // Generate a throwaway requestId so the envelope is uniform with Yes_Send.
    var rid = Date.now().toString() + '-' + Math.random().toString(36).slice(2, 11);
    var message = '{"type":"' + type + '","requestId":"' + rid + '","payload":' + payloadFragment + '}';
    YesBridge.postToHost(message);
  },

  Yes_GetLanguage: function () {
    var lang = 'en';
    try {
      if (typeof window !== 'undefined' && window.gameConfig && window.gameConfig.language) {
        lang = window.gameConfig.language;
      }
    } catch (_) {}
    var bufferSize = lengthBytesUTF8(lang) + 1;
    var buffer = _malloc(bufferSize);
    stringToUTF8(lang, buffer, bufferSize);
    return buffer;
  },

  Yes_NotifyGameReady: function () {
    // Match the JS SDK: 3× requestAnimationFrame so the message coincides with first paint.
    var send = function () {
      var gameId = 0;
      try {
        if (typeof window !== 'undefined' && window.gameConfig && window.gameConfig.gameId) {
          gameId = window.gameConfig.gameId;
        }
      } catch (_) {}
      var message = '{"type":"gameReady","gameId":' + gameId + ',"timestamp":' + Date.now() + '}';
      YesBridge.postToHost(message);
    };
    if (typeof requestAnimationFrame === 'function') {
      requestAnimationFrame(function () {
        requestAnimationFrame(function () {
          requestAnimationFrame(send);
        });
      });
    } else {
      send();
    }
  }
};

autoAddDeps(YesBridgeLib, '$YesBridge');
mergeInto(LibraryManager.library, YesBridgeLib);
