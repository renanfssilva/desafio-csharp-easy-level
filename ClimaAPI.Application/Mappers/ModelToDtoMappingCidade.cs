using Mapster;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Domain.Entities;

namespace ClimaAPI.Application.Mappers
{
    public class ModelToDtoMappingCidade : IRegister
    {

        public void Register(TypeAdapterConfig config)
        {
            CidadeDtoMap(config);
        }

        private static void CidadeDtoMap(TypeAdapterConfig config)
        {
            config.NewConfig<Cidade, CidadeDto>()
                .Ignore(dest => dest.CidadeId)
                .Map(dest => dest.Nome, src => src.Nome)
                .Map(dest => dest.Latitude, src => src.Latitude)
                .Map(dest => dest.Longitude, src => src.Longitude);
        }
    }
}
