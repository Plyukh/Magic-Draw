mergeInto(LibraryManager.library, {
  Yandex_Init: function () {
    function boot() {
      if (typeof YaGames === "undefined" || window.__yandexBooted) {
        return;
      }
      window.__yandexBooted = true;

      YaGames.init().then(function (sdk) {
        window.__yandexSdk = sdk;
        sdk.on("game_api_pause", function () {
          SendMessage("YandexAds", "OnPlatformPause", "1");
        });
        sdk.on("game_api_resume", function () {
          SendMessage("YandexAds", "OnPlatformPause", "0");
        });
        if (window.__yandexWantReady && sdk.features && sdk.features.LoadingAPI) {
          sdk.features.LoadingAPI.ready();
          window.__yandexWantReady = false;
        }
      }).catch(function (error) {
        console.error(error);
      });
    }

    if (typeof YaGames !== "undefined") {
      boot();
      return;
    }

    var existing = document.querySelector("script[src='/sdk.js']");
    if (!existing) {
      existing = document.createElement("script");
      existing.src = "/sdk.js";
      existing.async = true;
      document.head.appendChild(existing);
    }

    existing.addEventListener("load", boot);
    var waits = 0;
    var timer = setInterval(function () {
      if (typeof YaGames !== "undefined") {
        clearInterval(timer);
        boot();
      } else if (++waits > 200) {
        clearInterval(timer);
      }
    }, 50);
  },

  Yandex_Gameplay: function (active) {
    var sdk = window.__yandexSdk;
    if (!sdk || !sdk.features || !sdk.features.GameplayAPI) {
      return;
    }

    if (active) {
      sdk.features.GameplayAPI.start();
    } else {
      sdk.features.GameplayAPI.stop();
    }
  },

  Yandex_GameReady: function () {
    var sdk = window.__yandexSdk;
    if (sdk && sdk.features && sdk.features.LoadingAPI) {
      sdk.features.LoadingAPI.ready();
    } else {
      window.__yandexWantReady = true;
    }
  },

  Yandex_ShowFullscreen: function (idPtr) {
    var id = UTF8ToString(idPtr);
    var done = false;
    function finish() {
      if (done) {
        return;
      }
      done = true;
      SendMessage("YandexAds", "OnFullscreenClosed", id);
    }

    var sdk = window.__yandexSdk;
    if (!sdk || !sdk.adv) {
      finish();
      return;
    }

    try {
      sdk.adv.showFullscreenAdv({
        callbacks: {
          onClose: function () { finish(); },
          onError: function () { finish(); }
        }
      });
    } catch (error) {
      finish();
    }
  },

  Yandex_ShowRewarded: function (idPtr) {
    var id = UTF8ToString(idPtr);
    var done = false;
    var granted = false;
    function finish() {
      if (done) {
        return;
      }
      done = true;
      SendMessage("YandexAds", "OnRewardedClosed", id + "|" + (granted ? "1" : "0"));
    }

    var sdk = window.__yandexSdk;
    if (!sdk || !sdk.adv) {
      finish();
      return;
    }

    try {
      sdk.adv.showRewardedVideo({
        callbacks: {
          onRewarded: function () { granted = true; },
          onClose: function () { finish(); },
          onError: function () { finish(); }
        }
      });
    } catch (error) {
      finish();
    }
  },

  Yandex_SetSticky: function (show) {
    var sdk = window.__yandexSdk;
    if (!sdk || !sdk.adv) {
      return;
    }

    if (show) {
      sdk.adv.showBannerAdv();
    } else {
      sdk.adv.hideBannerAdv();
    }
  }
});
