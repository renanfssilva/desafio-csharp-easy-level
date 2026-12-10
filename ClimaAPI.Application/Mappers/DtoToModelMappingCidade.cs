using Mapster;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Domain.Entities;

namespace ClimaAPI.Application.Mappers
{
    public class DtoToModelMappingCidade : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            CidadeMap(config);
        }

        private static void CidadeMap(TypeAdapterConfig config)
        {
            config.NewConfig<CidadeDto, Cidade>()
                .Ignore(dest => dest.CidadeId)
                .Map(dest => dest.Nome, src => src.Nome)
                .Map(dest => dest.Latitude, src => src.Latitude)
                .Map(dest => dest.Longitude, src => src.Longitude);
        }
    }
}
