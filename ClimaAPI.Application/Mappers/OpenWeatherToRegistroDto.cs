using System;
using Mapster;
using ClimaAPI.Application.Dtos;

namespace ClimaAPI.Application.Mappers
{
    public class OpenWeatherToRegistroDto : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            RegistroDtoMap(config);
        }

        private static void RegistroDtoMap(TypeAdapterConfig config)
        {
            config.NewConfig<OpenWeatherResposta, RegistroDto>()
                .Map(dest => dest.Data, src => DateTime.Now)
                .Map(dest => dest.Temperatura, src => src.Main.Temp)
                .Map(dest => dest.CidadeNome, src => src.Name);
        }
    }
}
