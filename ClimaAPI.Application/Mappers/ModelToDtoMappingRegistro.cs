using Mapster;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Domain.Entities;

namespace ClimaAPI.Application.Mappers
{
    public class ModelToDtoMappingRegistro : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            RegistroDtoMap(config);
        }
        private static void RegistroDtoMap(TypeAdapterConfig config)
        {
            config.NewConfig<Registro, RegistroDto>()
                .Map(dest => dest.Temperatura, src => src.Temperatura)
                .Map(dest => dest.Data, src => src.Data)
                .Map(dest => dest.CidadeNome, src => new Cidade
                {
                    CidadeId = src.CidadeId
                });
        }
    }
}
