using System;
using Mapster;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Domain.Entities;

namespace ClimaAPI.Application.Mappers
{
    public class OpenWeatherToRegistro : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            RegistroMap(config);
        }

        private static void RegistroMap(TypeAdapterConfig config)
        {
            config.NewConfig<OpenWeatherResposta, Registro>()
                .Ignore(dest => dest.RegistroId)
                .Map(dest => dest.Data, src => DateTime.Now)
                .Map(dest => dest.Temperatura, src => src.Main.Temp)
                .Map(dest => dest.CidadeId, src => src.Id);
        }
    }
}
