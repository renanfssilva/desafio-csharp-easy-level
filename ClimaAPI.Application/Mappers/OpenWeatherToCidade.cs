using Mapster;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Domain.Entities;

namespace ClimaAPI.Application.Mappers
{
    public class OpenWeatherToCidade : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            CidadeMap(config);
        }

        private static void CidadeMap(TypeAdapterConfig config)
        {
            config.NewConfig<OpenWeatherResposta, Cidade>()
                .Map(dest => dest.CidadeId, src => src.Id)
                .Map(dest => dest.Nome, src => src.Name)
                .Map(dest => dest.Latitude, src => src.Coord.Lat)
                .Map(dest => dest.Longitude, src => src.Coord.Lon);
        }
    }
}
