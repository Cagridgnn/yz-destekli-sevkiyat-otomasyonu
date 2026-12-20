using Lojistik.Interface;
using System;
using System.Reflection;

namespace Lojistik.WPF.Services
{
    public static class ServiceFactory
    {
        // Reflection metodlarını kaldırdım


        public static IAracService CreateAracService() => new Lojistik.Service.SArac();
        public static IMusteriService CreateMusteriService() => new Lojistik.Service.SMusteri();
        public static ISoforService CreateSoforService() => new Lojistik.Service.SSofor();
        public static ISevkiyatService CreateSevkiyatService() => new Lojistik.Service.SSevkiyat();
        public static IAuthService CreateAuthService() => new Lojistik.Service.SAuth();
        public static IGeminiService CreateGeminiService() => new Lojistik.Service.SGemini();
        public static IGoogleMapsService CreateGoogleMapsService() => new Lojistik.Service.SGoogleMaps();
        public static ITrafficService CreateTrafficService() => new Lojistik.Service.STraffic();
        public static IWeatherService CreateWeatherService() => new Lojistik.Service.SWeather();
        public static ILogService CreateLogService() => new Lojistik.Service.SLog();
    }
}
